using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WebXR;

[InitializeOnLoad]
public class DemoWindow : EditorWindow {
    const string ScenePath="Assets/Scenes/ViewerSpace.unity";
    const string SessionKey="ViewerSpace.DemoOpened.v3";
    Vector2 scroll;
    static DemoWindow() {
        EditorApplication.delayCall += AutoOpen;
    }
    static void AutoOpen() {
        if(Application.isBatchMode)return;
        if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=AutoOpen;return;}
        if(SessionState.GetBool(SessionKey,false)||EditorApplication.isPlayingOrWillChangePlaymode)return;
        SessionState.SetBool(SessionKey,true);
        var scene=SceneManager.GetActiveScene();
        if(scene.path==ScenePath || (string.IsNullOrEmpty(scene.path)&&!scene.isDirty))Prepare();
        else ShowPanel();
    }
    [MenuItem("WebAR/1. Открыть демонстрацию")]
    public static void Prepare() {
        if(EditorApplication.isPlaying){ShowPanel();return;}
        if(SceneManager.GetActiveScene().path!=ScenePath) {
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            EditorSceneManager.OpenScene(ScenePath);
        }
        var cube=GameObject.Find("Viewer-space Cube");
        var rig=UnityEngine.Object.FindFirstObjectByType<WebXRCamera>();
        bool changed=false;
        if(rig!=null&&rig.GetComponent<EditorDemoControls>()==null){rig.gameObject.AddComponent<EditorDemoControls>();changed=true;}
        if(cube!=null) {
            var camera=Camera.main;
            if(camera!=null){cube.transform.position=camera.transform.position+camera.transform.forward*1.2f;cube.transform.rotation=camera.transform.rotation*Quaternion.Euler(15,30,0);changed=true;}
            Selection.activeGameObject=cube;
            if(SceneView.lastActiveSceneView!=null)SceneView.lastActiveSceneView.LookAtDirect(cube.transform.position,Quaternion.Euler(12,200,0),2f);
        }
        if(changed){EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());}
        AssetDatabase.SaveAssets();
        ShowPanel();
        File.WriteAllText("EDITOR_DEMO_STATUS.txt","Scene="+SceneManager.GetActiveScene().path+"\nCube="+(cube!=null)+"\nCameras="+UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length+"\nControllers="+UnityEngine.Object.FindObjectsByType<WebXRController>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length+"\nEditorPreview="+(rig!=null&&rig.GetComponent<EditorDemoControls>()!=null));
        Debug.Log("WEBAR_EDITOR_DEMO_READY: "+ScenePath);
    }
    [MenuItem("WebAR/2. Панель проекта")]
    public static void ShowPanel(){ if(Application.isBatchMode)return;
        var inspector=typeof(Editor).Assembly.GetType("UnityEditor.InspectorWindow");
        var w=GetWindow<DemoWindow>("WebAR · Демонстрация",false,inspector);
        w.minSize=new Vector2(300,300);w.Show();
    }
    void Pick(string path){Selection.activeObject=AssetDatabase.LoadMainAssetAtPath(path);EditorGUIUtility.PingObject(Selection.activeObject);}
    void OnGUI(){
        scroll=EditorGUILayout.BeginScrollView(scroll);
        GUILayout.Label("Задание 6 · Unity WebXR",EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Проект: Task6_Unity_WebXR\nСцена: ViewerSpace\nDe-Panther WebXR Export 0.25.0",MessageType.Info);
        if(GUILayout.Button("Открыть сцену и подготовить показ",GUILayout.Height(32)))Prepare();
        EditorGUILayout.Space();
        GUILayout.Label("1. Показать результат",EditorStyles.boldLabel);
        if(GUILayout.Button(EditorApplication.isPlaying?"Остановить Play":"Запустить Play")) {if(!EditorApplication.isPlaying)Prepare();EditorApplication.isPlaying=!EditorApplication.isPlaying;}
        if(GUILayout.Button("Открыть Game View")){var t=typeof(Editor).Assembly.GetType("UnityEditor.GameView");GetWindow(t).Show();}
        EditorGUILayout.HelpBox("В Play: нажмите внутри Game. Стрелки перемещают камеру, A/D поворачивают, R сбрасывает. Куб остаётся в центре взгляда на расстоянии 1.2 м.",MessageType.None);
        GUILayout.Label("2. Показать устройство сцены",EditorStyles.boldLabel);
        if(GUILayout.Button("Выделить куб → Inspector")){var go=GameObject.Find("Viewer-space Cube");Selection.activeGameObject=go;EditorGUIUtility.PingObject(go);GetWindow(typeof(Editor).Assembly.GetType("UnityEditor.InspectorWindow")).Show();}
        if(GUILayout.Button("Выделить WebXR-камеры и контроллеры")){var rig=UnityEngine.Object.FindFirstObjectByType<WebXRCamera>();if(rig!=null){Selection.activeGameObject=rig.gameObject;EditorGUIUtility.PingObject(rig.gameObject);}}
        if(GUILayout.Button("Показать ViewerObject.cs"))Pick("Assets/Scripts/ViewerObject.cs");
        if(GUILayout.Button("Показать BuildProject.cs"))Pick("Assets/Editor/BuildProject.cs");
        if(GUILayout.Button("Показать PBR-материал куба"))Pick("Assets/CubeMaterial.mat");
        GUILayout.Label("3. Показать настройки",EditorStyles.boldLabel);
        if(GUILayout.Button("Открыть WebXR Settings"))Pick("Assets/XR/WebXRSettings.asset");
        if(GUILayout.Button("Открыть Player Settings"))SettingsService.OpenProjectSettings("Project/Player");
        EditorGUILayout.LabelField("WebGL template",PlayerSettings.WebGL.template);
        EditorGUILayout.LabelField("Compression",PlayerSettings.WebGL.compressionFormat.ToString());
        EditorGUILayout.LabelField("Decompression fallback",PlayerSettings.WebGL.decompressionFallback.ToString());
        EditorGUILayout.LabelField("Multithread",PlayerSettings.WebGL.threadsSupport.ToString());
        var settings=WebXRSettings.GetSettings();
        EditorGUILayout.LabelField("BiRP / Display disabled",settings!=null?settings.DisableXRDisplaySubsystem.ToString():"not configured");
        EditorGUILayout.HelpBox("Редактор показывает сцену и поведение viewer-space. Настоящий AR с камерой телефона проверяется в браузере по HTTPS. Сообщение об отсутствии WebXRSubsystem в настольном редакторе не означает, что WebGL-сборка сломана.",MessageType.Info);
        if(GUILayout.Button("Открыть опубликованную WebGL-сборку"))Application.OpenURL("https://treustkey.github.io/webar-task6-unity/");
        if(GUILayout.Button("Открыть папку проекта"))EditorUtility.RevealInFinder(Application.dataPath);
        EditorGUILayout.EndScrollView();
    }
}



