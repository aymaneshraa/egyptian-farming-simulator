using UnityEngine;

public class TractorVehicle : MonoBehaviour
{
    [Header("Driving")]
    public float maxForwardSpeed = 8f;
    public float maxReverseSpeed = 3f;
    public float acceleration = 5f;
    public float braking = 9f;
    public float turnSpeed = 65f;

    public bool IsDriven { get; private set; }
    public bool CultivatorEnabled { get; private set; }
    public enum ImplementMode { Plow, Seeder, Irrigator, Harvester }
    public ImplementMode CurrentImplement { get; private set; }

    private Transform driver;
    private Transform[] wheels;
    private Transform cultivatorVisual;
    private Camera drivingCamera;
    private float currentSpeed;
    private float plowTimer;

    private void Awake()
    {
        BuildTractorDetails();
    }

    private void BuildTractorDetails()
    {
        wheels = new Transform[4];
        Vector3[] positions = {
            new Vector3(-1.05f,-.48f,.95f), new Vector3(1.05f,-.48f,.95f),
            new Vector3(-1.05f,-.48f,-1.05f), new Vector3(1.05f,-.48f,-1.05f)
        };
        for (int i=0;i<4;i++)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = i<2 ? "Front Wheel "+i : "Rear Wheel "+i;
            wheel.transform.SetParent(transform,false);
            wheel.transform.localPosition = positions[i];
            wheel.transform.localRotation = Quaternion.Euler(0,0,90);
            wheel.transform.localScale = new Vector3(.72f,.28f,.72f);
            Renderer renderer = wheel.GetComponent<Renderer>();
            if (renderer) renderer.material.color = new Color(.08f,.08f,.07f);
            Collider collider = wheel.GetComponent<Collider>();
            if (collider) Destroy(collider);
            wheels[i] = wheel.transform;
        }

        GameObject seat = GameObject.CreatePrimitive(PrimitiveType.Cube);
        seat.name = "Tractor Seat";
        seat.transform.SetParent(transform,false);
        seat.transform.localPosition = new Vector3(0,.92f,-.1f);
        seat.transform.localScale = new Vector3(.7f,.18f,.65f);
        seat.GetComponent<Renderer>().material.color = new Color(.12f,.12f,.12f);
        Destroy(seat.GetComponent<Collider>());

        GameObject steering = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        steering.name = "Steering Column";
        steering.transform.SetParent(transform,false);
        steering.transform.localPosition = new Vector3(0,.85f,.55f);
        steering.transform.localRotation = Quaternion.Euler(25,0,0);
        steering.transform.localScale = new Vector3(.06f,.42f,.06f);
        Destroy(steering.GetComponent<Collider>());

        GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bar.name = "Rear Cultivator Bar";
        bar.transform.SetParent(transform,false);
        bar.transform.localPosition = new Vector3(0,-.45f,-2.05f);
        bar.transform.localScale = new Vector3(2.4f,.12f,.15f);
        bar.GetComponent<Renderer>().material.color = new Color(.18f,.18f,.18f);
        Destroy(bar.GetComponent<Collider>());
        cultivatorVisual = bar.transform;

        for(int i=0;i<5;i++)
        {
            GameObject tine = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tine.name = "Cultivator Tine "+i;
            tine.transform.SetParent(bar.transform,false);
            tine.transform.localPosition = new Vector3(-.95f+i*.475f,-.28f,0);
            tine.transform.localRotation = Quaternion.Euler(12,0,0);
            tine.transform.localScale = new Vector3(.08f,.55f,.1f);
            tine.GetComponent<Renderer>().material.color = new Color(.22f,.2f,.17f);
            Destroy(tine.GetComponent<Collider>());
        }
        cultivatorVisual.gameObject.SetActive(false);

        GameObject cameraObject = new GameObject("Tractor Driving Camera");
        cameraObject.transform.SetParent(transform,false);
        cameraObject.transform.localPosition = new Vector3(0f,3.2f,-6.5f);
        cameraObject.transform.localRotation = Quaternion.Euler(18f,0f,0f);
        drivingCamera = cameraObject.AddComponent<Camera>();
        drivingCamera.fieldOfView = 65f;
        drivingCamera.enabled = false;
    }

    public void ToggleDriver(Transform farmer)
    {
        if (!IsDriven)
        {
            if (!farmer || Vector3.Distance(farmer.position,transform.position)>4.5f) return;
            driver=farmer;
            IsDriven=true;
            currentSpeed=0;
            if(drivingCamera)drivingCamera.enabled=true;
            farmer.gameObject.SetActive(false);
            FarmingHUD.SetMessage("أنت الآن تقود الجرار. استخدم WASD و F للمحراث.");
        }
        else ExitVehicle();
    }

    public void ToggleCultivator()
    {
        if (!IsDriven) return;
        CultivatorEnabled=!CultivatorEnabled;
        if(cultivatorVisual) cultivatorVisual.gameObject.SetActive(CultivatorEnabled);
        FarmingHUD.SetMessage(CultivatorEnabled?"تم تشغيل المعدة: "+GetImplementName():"تم رفع المعدة.");
    }

    public void CycleImplement()
    {
        CurrentImplement=(ImplementMode)(((int)CurrentImplement+1)%4);
        FarmingHUD.SetMessage("المعدة المختارة: "+GetImplementName());
    }

    private string GetImplementName()
    {
        switch(CurrentImplement)
        {
            case ImplementMode.Seeder:return "ماكينة زراعة البذور";
            case ImplementMode.Irrigator:return "ماكينة الري";
            case ImplementMode.Harvester:return "ماكينة الحصاد";
            default:return "المحراث";
        }
    }

    private void ExitVehicle()
    {
        IsDriven=false;
        if(drivingCamera)drivingCamera.enabled=false;
        CultivatorEnabled=false;
        currentSpeed=0;
        if(cultivatorVisual)cultivatorVisual.gameObject.SetActive(false);
        if(driver)
        {
            driver.position=transform.position+transform.right*2.5f+Vector3.up;
            driver.gameObject.SetActive(true);
        }
        driver=null;
        if(FarmingWorld.Instance)FarmingWorld.Instance.SaveGame();
    }

    private void Update()
    {
        if(!IsDriven)return;
        if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.E)||FarmingHUD.MobileEnterVehicle){FarmingHUD.MobileEnterVehicle=false;ExitVehicle();return;}
        if(Input.GetKeyDown(KeyCode.G)||FarmingHUD.MobileCycleImplement){FarmingHUD.MobileCycleImplement=false;CycleImplement();}
        if(Input.GetKeyDown(KeyCode.F)||FarmingHUD.MobileCultivator){FarmingHUD.MobileCultivator=false;ToggleCultivator();}

        float input=Mathf.Abs(Input.GetAxisRaw("Vertical"))>.01f?Input.GetAxisRaw("Vertical"):FarmingHUD.MobileVertical;
        float steering=Mathf.Abs(Input.GetAxisRaw("Horizontal"))>.01f?Input.GetAxisRaw("Horizontal"):FarmingHUD.MobileHorizontal;
        float targetSpeed=input>=0?input*maxForwardSpeed:input*maxReverseSpeed;
        float rate=Mathf.Abs(targetSpeed)<Mathf.Abs(currentSpeed)?braking:acceleration;
        currentSpeed=Mathf.MoveTowards(currentSpeed,targetSpeed,rate*Time.deltaTime);

        float steeringFactor=Mathf.Clamp01(Mathf.Abs(currentSpeed)/2f);
        transform.Rotate(0,steering*turnSpeed*steeringFactor*Time.deltaTime*Mathf.Sign(currentSpeed==0?1:currentSpeed),0);
        transform.position+=transform.forward*currentSpeed*Time.deltaTime;

        if(wheels!=null)
            foreach(Transform wheel in wheels)
                if(wheel)wheel.Rotate(Vector3.right,currentSpeed*85f*Time.deltaTime,Space.Self);

        if(CultivatorEnabled&&Mathf.Abs(currentSpeed)>.5f)
        {
            plowTimer-=Time.deltaTime;
            if(plowTimer<=0)
            {
                plowTimer=.2f;
                Vector3 center=transform.position-transform.forward*2.3f;
                foreach(Collider hit in Physics.OverlapSphere(center,2.2f))
                {
                    FarmingPlot plot=hit.GetComponent<FarmingPlot>();
                    if(!plot||FarmingWorld.Instance==null)continue;
                    bool changed=false;
                    if(CurrentImplement==ImplementMode.Plow)
                        changed=plot.Plow();
                    else if(CurrentImplement==ImplementMode.Seeder)
                        changed=plot.MachinePlant(ref FarmingWorld.Instance.Money,FarmingWorld.Instance.SelectedCrop);
                    else if(CurrentImplement==ImplementMode.Irrigator)
                        changed=plot.MachineWater(ref FarmingWorld.Instance.WaterLiters);
                    else if(CurrentImplement==ImplementMode.Harvester)
                        changed=plot.MachineHarvest(ref FarmingWorld.Instance.Money);
                    if(changed)
                    {
                        FarmingHUD.SetMessage(CurrentImplement==ImplementMode.Plow?"تم حرث الأرض.":CurrentImplement==ImplementMode.Seeder?"تمت زراعة البذور آلياً.":CurrentImplement==ImplementMode.Irrigator?"تم ري الأرض آلياً (20 لتر).":"تم حصاد المحصول آلياً.");
                        FarmingWorld.Instance.SaveGame();
                    }
                }
            }
        }
    }

    private void OnDisable()
    {
        if(IsDriven)ExitVehicle();
    }
}