using UnityEngine;
public class TractorVehicle : MonoBehaviour
{
    public float speed = 7f;
    public float turnSpeed = 75f;
    public bool IsDriven { get; private set; }
    private Transform driver;
    public void ToggleDriver(Transform farmer)
    {
        if (!IsDriven) { driver = farmer; IsDriven = true; farmer.gameObject.SetActive(false); }
        else ExitVehicle();
    }
    private void ExitVehicle()
    {
        IsDriven = false;
        if (driver) { driver.position = transform.position + transform.right * 2f + Vector3.up; driver.gameObject.SetActive(true); }
        driver = null;
    }
    private void Update()
    {
        if (!IsDriven) return;
        if (Input.GetKeyDown(KeyCode.Return)) { ExitVehicle(); return; }
        float v = Input.GetAxis("Vertical"), h = Input.GetAxis("Horizontal");
        transform.Rotate(0f, h * turnSpeed * Time.deltaTime, 0f);
        transform.position += transform.forward * (v * speed * Time.deltaTime);
    }
}