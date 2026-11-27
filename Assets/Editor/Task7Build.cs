using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;
public static class Task7Build {
 public static void Build(){
 BuildProject.Configure();
 var old=Object.FindFirstObjectByType<ViewerObject>();var cube=old.gameObject;Object.DestroyImmediate(old);
 cube.name="Interactive Cube";
 var rb=cube.AddComponent<Rigidbody>();rb.useGravity=false;rb.isKinematic=true;
 var grab=cube.AddComponent<XRGrabInteractable>();grab.movementType=XRBaseInteractable.MovementType.Instantaneous;grab.throwOnDetach=false;
 cube.AddComponent<InteractiveObject>();
 new GameObject("XR Interaction Manager").AddComponent<XRInteractionManager>();
 new GameObject("WebXR XRIT Bridge (controllers)").AddComponent<BridgeSetup>();
 foreach(string hand in new[]{"LeftHand","RightHand"}){
 var go=new GameObject(hand+" Ray");
 var c=go.AddComponent<ActionBasedController>();
 string path="<WebXRInteractionController>{"+hand+"}";
 c.positionAction=new InputActionProperty(new InputAction("position",InputActionType.Value,path+"/devicePosition"));
 c.rotationAction=new InputActionProperty(new InputAction("rotation",InputActionType.Value,path+"/deviceRotation"));
 c.selectAction=new InputActionProperty(new InputAction("select",InputActionType.Button,path+"/triggerPressed"));
 c.selectActionValue=new InputActionProperty(new InputAction("select value",InputActionType.Value,path+"/trigger"));
 go.AddComponent<XRRayInteractor>();go.AddComponent<LineRenderer>();go.AddComponent<XRInteractorLineVisual>();
 }
 var so=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);var prop=so.FindProperty("activeInputHandler");if(prop!=null){prop.intValue=2;so.ApplyModifiedProperties();}
 EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
 PlayerSettings.productName="Task 7 - Interactive WebAR";
 BuildProject.Build();
 }
}

