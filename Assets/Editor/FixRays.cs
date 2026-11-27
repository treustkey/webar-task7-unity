using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
public static class FixRays {
 public static void Build(){
 BuildProject.Configure();
 var bridge=Object.FindFirstObjectByType<BridgeSetup>();
 if(!bridge)throw new System.Exception("Missing bridge");
 var shader=Shader.Find("Sprites/Default");if(!shader)throw new System.Exception("Missing ray shader");
 const string path="Assets/ControllerRay.mat";
 var material=AssetDatabase.LoadAssetAtPath<Material>(path);
 if(!material){material=new Material(shader);AssetDatabase.CreateAsset(material,path);}
 foreach(string hand in new[]{"LeftHand","RightHand"}){
 var go=GameObject.Find(hand+" Ray");if(!go)throw new System.Exception("Missing ray: "+hand);
 var line=go.GetComponent<LineRenderer>();line.sharedMaterial=material;line.startWidth=.003f;line.endWidth=.003f;
 var visual=new SerializedObject(go.GetComponent<XRInteractorLineVisual>());var width=visual.FindProperty("m_LineWidth");if(width!=null)width.floatValue=.003f;visual.ApplyModifiedPropertiesWithoutUndo();
 if(hand=="LeftHand")bridge.leftRay=go;else bridge.rightRay=go;
 go.SetActive(false);
 }
 EditorUtility.SetDirty(bridge);AssetDatabase.SaveAssets();
 EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
 BuildProject.Build();
 }
}
