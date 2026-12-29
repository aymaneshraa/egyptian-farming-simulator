using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FarmerController : MonoBehaviour
{
    public Transform firstPersonCamera;
    public Transform thirdPersonCamera;
    public float moveSpeed = 5f;
    public float lookSpeed = 2f;
    private CharacterController controller;
    private bool firstPerson = true;
    private float pitch;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        SetCamera();
    }

    private void Update()
    {
        if (FarmingWorld.Instance == null || !gameObject.activeInHierarchy) return;
        if (Input.GetKeyDown(KeyCode.V)) { firstPerson = !firstPerson; SetCamera(); }
        if (Input.GetKeyDown(KeyCode.E)) FarmingWorld.Instance.InteractNearest();
        if (Input.GetKeyDown(KeyCode.Return) && FarmingWorld.Instance.Tractor != null &&
            Vector3.Distance(transform.position, FarmingWorld.Instance.Tractor.transform.position) < 4f)
            FarmingWorld.Instance.Tractor.ToggleDriver(transform);

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;
        controller.SimpleMove(move.normalized * moveSpeed);

        if (firstPerson)
        {
            float mx = Input.GetAxis("Mouse X") * lookSpeed;
            float my = Input.GetAxis("Mouse Y") * lookSpeed;
            transform.Rotate(0f, mx, 0f);
            pitch = Mathf.Clamp(pitch - my, -75f, 75f);
            firstPersonCamera.localEulerAngles = new Vector3(pitch, 0f, 0f);
        }
    }

    private void SetCamera()
    {
        if (firstPersonCamera) firstPersonCamera.gameObject.SetActive(firstPerson);
        if (thirdPersonCamera) thirdPersonCamera.gameObject.SetActive(!firstPerson);
    }
}
