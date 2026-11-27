using UnityEngine;
using UnityEngine.InputSystem;
using WebXR;
using WebXR.XRITBridge;

public class BridgeSetup : MonoBehaviour {
 public GameObject leftRay;
 public GameObject rightRay;
 bool sessionActive;
 void Awake(){
  SetRays(false);
  InputSystem.RegisterLayout<WebXRInteractionController>();
  gameObject.AddComponent<WebXRControllerAdapter>();
 }
 void OnEnable(){WebXRManager.OnXRChange+=SessionChanged;WebXRManager.OnControllerUpdate+=ControllerChanged;}
 void OnDisable(){WebXRManager.OnXRChange-=SessionChanged;WebXRManager.OnControllerUpdate-=ControllerChanged;SetRays(false);}
 void SessionChanged(WebXRState state,int count,Rect left,Rect right){
  sessionActive=state==WebXRState.AR||state==WebXRState.VR;
  SetRays(false); // A new session must report a real controller before a ray appears.
 }
 void ControllerChanged(WebXRControllerData data){
  var ray=data.hand==(int)WebXRControllerHand.LEFT?leftRay:data.hand==(int)WebXRControllerHand.RIGHT?rightRay:null;
  if(!ray)return;
  bool touchscreen=false;
  if(data.profiles!=null)foreach(var profile in data.profiles)if(profile!=null&&profile.Contains("touchscreen"))touchscreen=true;
  ray.SetActive(sessionActive&&data.enabled&&!touchscreen);
 }
 void SetRays(bool active){if(leftRay)leftRay.SetActive(active);if(rightRay)rightRay.SetActive(active);}
}
