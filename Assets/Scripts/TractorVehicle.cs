using UnityEngine;

public class TractorVehicle : MonoBehaviour
{
    public Transform seat;
    public float speed = 7f;
    public float turnSpeed = 75f;
    public bool IsDriven { get; private set; }
    private Transform driver;

    public void ToggleDriver(Transform farmer)
    {
        if (!IsDriven)
        {
            driver = farmer;
            IsDriven = true;
            farmer.gameObject.SetActive(false);
        }
        else
        {
            IsDriven = false;
            if (driver)
            {
                driver.position = transform.position + transform.right * 2f + Vector3.up;
                driver.gameObject.SetActive(true);
            }
            driver = null;
        }
    }

    private void Update()
    {
        if (!IsDriven) return;
        float v = Input.GetAxis("Vertical");
        float h = Input.GetAxis("Horizontal");
        transform.Rotate(0f, h * turnSpeed * Time.deltaTime, 0f);
        transform.position += transform.forward * (v * speed * Time.deltaTime);
    }
}
