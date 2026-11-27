using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Layouts;
using WebXR;
using WebXR.XRITBridge;

public class InteractiveObject : MonoBehaviour {
 XRGrabInteractable grab; Material material; Camera view; Plane plane; Vector3 offset;
 bool dragging; float pinch; Vector3 startScale; int finger=-1;
 void Start(){
  view=Camera.main; if(view) ResetPose();
  grab=GetComponent<XRGrabInteractable>(); material=GetComponent<Renderer>().material;
  grab.hoverEntered.AddListener(_=>Tint(true)); grab.hoverExited.AddListener(_=>Tint(grab.isSelected));
  grab.selectEntered.AddListener(_=>Tint(true)); grab.selectExited.AddListener(_=>Tint(grab.isHovered));
  WebXRManager.OnXRChange+=SessionChanged;
 }
 void OnDestroy(){WebXRManager.OnXRChange-=SessionChanged; if(material)Destroy(material);}
 void SessionChanged(WebXRState state,int count,Rect left,Rect right){if(state==WebXRState.AR)Invoke(nameof(ResetPose),.3f);}
 public void ResetPose(){view=Camera.main;if(!view)return;transform.position=view.transform.position+view.transform.forward*1.2f;transform.rotation=Quaternion.Euler(15,30,0);transform.localScale=Vector3.one*.25f;}
 void Tint(bool active){material.color=active?new Color(1,.65f,.15f):new Color(.15f,.7f,.9f);}
 public void Scale(float factor){float size=Mathf.Clamp(transform.localScale.x*factor,.08f,.75f);transform.localScale=Vector3.one*size;}
 public void Begin(float x,float y){
  view=Camera.main;if(!view||grab.isSelected)return;
  Ray ray=view.ScreenPointToRay(new Vector3(x,y));
  if(!Physics.Raycast(ray,out var hit,10)||hit.transform!=transform)return;
  plane=new Plane(-view.transform.forward,transform.position);
  if(plane.Raycast(ray,out float d)){offset=transform.position-ray.GetPoint(d);dragging=true;Tint(true);}
 }
 public void Move(float x,float y){if(!dragging||!view)return;var ray=view.ScreenPointToRay(new Vector3(x,y));if(plane.Raycast(ray,out float d))transform.position=ray.GetPoint(d)+offset;}
 public void End(){dragging=false;pinch=0;Tint(grab.isHovered||grab.isSelected);}
 // Called by the browser overlay in immersive AR; input coordinates are normalized.
 public void TouchBegin(string s){var p=s.Split(',');Begin(float.Parse(p[0],System.Globalization.CultureInfo.InvariantCulture)*Screen.width,(1-float.Parse(p[1],System.Globalization.CultureInfo.InvariantCulture))*Screen.height);}
 public void TouchMove(string s){var p=s.Split(',');Move(float.Parse(p[0],System.Globalization.CultureInfo.InvariantCulture)*Screen.width,(1-float.Parse(p[1],System.Globalization.CultureInfo.InvariantCulture))*Screen.height);}
 public void TouchEnd(string s){End();}
 public void TouchScale(string s){Scale(float.Parse(s,System.Globalization.CultureInfo.InvariantCulture));}
 public void Recenter(string s){ResetPose();}
 void Update(){
#if !UNITY_WEBGL || UNITY_EDITOR
  if(Input.touchCount>0){
   var t=Input.GetTouch(0);if(t.phase==UnityEngine.TouchPhase.Began){finger=t.fingerId;Begin(t.position.x,t.position.y);}
   if(Input.touchCount==2&&(dragging||pinch>0)){float d=Vector2.Distance(t.position,Input.GetTouch(1).position);if(pinch>0)Scale(d/pinch);pinch=d;}
   else {pinch=0;Move(t.position.x,t.position.y);}
   if(t.phase==UnityEngine.TouchPhase.Ended||t.phase==UnityEngine.TouchPhase.Canceled)End();
  } else {if(Input.GetMouseButtonDown(0))Begin(Input.mousePosition.x,Input.mousePosition.y);if(Input.GetMouseButton(0))Move(Input.mousePosition.x,Input.mousePosition.y);if(Input.GetMouseButtonUp(0))End();if(Input.mouseScrollDelta.y!=0)Scale(Mathf.Exp(Input.mouseScrollDelta.y*.1f));}
#endif
 }
}

