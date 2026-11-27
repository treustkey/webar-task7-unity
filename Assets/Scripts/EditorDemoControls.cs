using UnityEngine;

// Desktop rehearsal only. The WebGL build continues to use real WebXR tracking.
public class EditorDemoControls : MonoBehaviour {
#if UNITY_EDITOR
    Vector3 initialPosition;
    Quaternion initialRotation;
    void Awake() { initialPosition=transform.position; initialRotation=transform.rotation; }
    void Update() {
        float move=Time.deltaTime*.65f;
        transform.position += transform.right * ((Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.LeftArrow)?1:0))*move;
        transform.position += transform.forward * ((Input.GetKey(KeyCode.UpArrow)?1:0)-(Input.GetKey(KeyCode.DownArrow)?1:0))*move;
        float yaw=((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0))*45f*Time.deltaTime;
        transform.Rotate(0,yaw,0,Space.World);
        if(Input.GetKeyDown(KeyCode.R)){transform.position=initialPosition;transform.rotation=initialRotation;}
    }
    void OnGUI() {
        GUI.Box(new Rect(12,12,390,106), "Unity WebXR | Viewer-space demo");
        GUI.Label(new Rect(26,39,365,66), "Cube: 1.2 m in front of the active camera\nArrow keys: move camera rig | A / D: turn | R: reset\nEditor preview. Real AR starts in a WebXR browser.");
    }
#endif
}
