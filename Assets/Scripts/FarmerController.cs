using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FarmerController : MonoBehaviour
{
    public Transform firstPersonCamera;
    public Transform thirdPersonCamera;
    public float moveSpeed = 5f;
    public float lookSpeed = 2f;
    public float thirdPersonDistance = 5f;
    public float thirdPersonHeight = 2.5f;

    private CharacterController controller;
    private bool firstPerson = true;
    private float pitch;
    private float yaw;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        yaw = transform.eulerAngles.y;
        SetCamera();
    }

    private void Update()
    {
        if (FarmingWorld.Instance == null || !gameObject.activeInHierarchy) return;

        if (Input.GetKeyDown(KeyCode.V) || FarmingHUD.MobileCamera)
        {
            firstPerson = !firstPerson;
            SetCamera();
            FarmingHUD.MobileCamera = false;
        }

        if (Input.GetKeyDown(KeyCode.E) || FarmingHUD.MobileInteract)
        {
            FarmingWorld.Instance.InteractNearest();
            FarmingHUD.MobileInteract = false;
        }

        if ((Input.GetKeyDown(KeyCode.Return) || FarmingHUD.MobileEnterVehicle) && FarmingWorld.Instance.Tractor != null &&
            Vector3.Distance(transform.position, FarmingWorld.Instance.Tractor.transform.position) < 4f)
        {
            FarmingWorld.Instance.Tractor.ToggleDriver(transform);
            FarmingHUD.MobileEnterVehicle = false;
        }

        float mx = Input.GetAxis("Mouse X") * lookSpeed;
        float my = Input.GetAxis("Mouse Y") * lookSpeed;
        yaw += mx;
        pitch = Mathf.Clamp(pitch - my, -70f, 70f);

        if (firstPerson || Mathf.Abs(mx) > 0.001f)
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        float horizontal = Mathf.Abs(Input.GetAxisRaw("Horizontal")) > .01f ? Input.GetAxisRaw("Horizontal") : FarmingHUD.MobileHorizontal;
        float vertical = Mathf.Abs(Input.GetAxisRaw("Vertical")) > .01f ? Input.GetAxisRaw("Vertical") : FarmingHUD.MobileVertical;
        Vector3 move = transform.right * horizontal + transform.forward * vertical;
        controller.SimpleMove(move.normalized * moveSpeed);

        if (firstPerson && firstPersonCamera)
            firstPersonCamera.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void LateUpdate()
    {
        if (firstPerson || !thirdPersonCamera || !gameObject.activeInHierarchy) return;

        Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 target = transform.position + Vector3.up * thirdPersonHeight;
        Vector3 desired = target + orbit * new Vector3(0f, 0f, -thirdPersonDistance);
        thirdPersonCamera.position = desired;
        thirdPersonCamera.LookAt(target);
    }

    private void SetCamera()
    {
        if (firstPersonCamera) firstPersonCamera.gameObject.SetActive(firstPerson);
        if (thirdPersonCamera) thirdPersonCamera.gameObject.SetActive(!firstPerson);
        if (!firstPerson && thirdPersonCamera)
        {
            Vector3 target = transform.position + Vector3.up * thirdPersonHeight;
            thirdPersonCamera.position = target - transform.forward * thirdPersonDistance + Vector3.up;
            thirdPersonCamera.LookAt(target);
        }
    }
}