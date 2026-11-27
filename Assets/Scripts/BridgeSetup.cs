using UnityEngine; using UnityEngine.InputSystem; using WebXR.XRITBridge;
public class BridgeSetup : MonoBehaviour {
 void Awake(){InputSystem.RegisterLayout<WebXRInteractionController>();gameObject.AddComponent<WebXRControllerAdapter>();}
}

