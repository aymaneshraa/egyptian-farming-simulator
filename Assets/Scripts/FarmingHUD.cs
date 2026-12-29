using UnityEngine;

public class FarmingHUD : MonoBehaviour
{
    private GUIStyle style;
    private static string message="مرحباً بك في مزرعتك المصرية";
    private static float timer;
    private bool marketOpen;
    public static float MobileHorizontal { get; private set; }
    public static float MobileVertical { get; private set; }
    public static bool MobileInteract;
    public static bool MobileEnterVehicle;
    public static bool MobileCultivator;
    public static bool MobileCamera;
    public static bool MobileCycleImplement;

    public static void SetMessage(string value){message=value;timer=4f;}
    private void Update(){if(timer>0)timer-=Time.deltaTime;}

    private string GetClock()
    {
        FarmDayNightCycle cycle=FindObjectOfType<FarmDayNightCycle>();
        return cycle?cycle.GetClockText():"08:00";
    }

    private void OnGUI()
    {
        if(FarmingWorld.Instance==null)return;
        float s=Mathf.Max(1f,Screen.width/1000f);
        MobileHorizontal=0f; MobileVertical=0f;
        if(style==null){style=new GUIStyle(GUI.skin.box);style.fontSize=Mathf.RoundToInt(17*s);style.alignment=TextAnchor.MiddleRight;style.normal.textColor=Color.white;}
        GUI.Box(new Rect(10,10,270*s,45*s),"الرصيد: "+FarmingWorld.Instance.Money+" جنيه",style);
        GUI.Box(new Rect(10,58,270*s,45*s),"المياه: "+FarmingWorld.Instance.WaterLiters+"/"+FarmingWorld.WaterCapacity+" لتر",style);
        GUI.Box(new Rect(10,106,290*s,42*s),"الوقت: "+GetClock()+" | E تفاعل | V كاميرا",style);
        GUI.Box(new Rect(10,150,290*s,38*s),"Enter جرار | F تشغيل المعدة | G تغيير المعدة",style);
        float y=194*s,w=62*s,h=38*s;
        if(GUI.Button(new Rect(10,y,w,h),"قمح"))FarmingWorld.Instance.SelectCrop(0);
        if(GUI.Button(new Rect(76*s,y,w,h),"ذرة"))FarmingWorld.Instance.SelectCrop(1);
        if(GUI.Button(new Rect(142*s,y,w,h),"أرز"))FarmingWorld.Instance.SelectCrop(2);
        if(GUI.Button(new Rect(208*s,y,w,h),"قطن"))FarmingWorld.Instance.SelectCrop(3);
        if(timer>0)GUI.Box(new Rect(Screen.width*.25f,12*s,Screen.width*.5f,42*s),message,style);
        if(GUI.Button(new Rect(Screen.width-245*s,Screen.height-60*s,110*s,45*s),"السوق"))marketOpen=!marketOpen;
        if(GUI.Button(new Rect(Screen.width-125*s,Screen.height-60*s,110*s,45*s),"حفظ")){FarmingWorld.Instance.SaveGame();SetMessage("تم حفظ تقدم المزرعة.");}
        if(marketOpen)
        {
            float panelW=300*s,panelH=250*s;
            Rect panel=new Rect(Screen.width-panelW-12*s,12*s,panelW,panelH);
            GUI.Box(panel,"سوق المحاصيل - الأسعار بالجنيه");
            string[] names={"القمح","الذرة","الأرز","القطن"};
            for(int i=0;i<4;i++)
            {
                FarmingPlot.Crop crop=(FarmingPlot.Crop)i;
                float rowY=panel.y+42*s+i*43*s;
                GUI.Label(new Rect(panel.x+12*s,rowY,100*s,35*s),names[i],style);
                GUI.Label(new Rect(panel.x+112*s,rowY,85*s,35*s),"بذور: "+FarmMarketSystem.GetSeedPrice(crop),style);
                GUI.Label(new Rect(panel.x+200*s,rowY,90*s,35*s),"بيع: "+FarmMarketSystem.GetSellPrice(crop),style);

            }
        }

        if(Application.isMobilePlatform)
        {
            float size=62*s, left=18*s, bottom=Screen.height-190*s;
            if(GUI.RepeatButton(new Rect(left+size,bottom,size,size),"▲"))MobileVertical=1f;
            if(GUI.RepeatButton(new Rect(left+size,bottom+size,size,size),"▼"))MobileVertical=-1f;
            if(GUI.RepeatButton(new Rect(left,bottom+size,size,size),"◀"))MobileHorizontal=-1f;
            if(GUI.RepeatButton(new Rect(left+size*2,bottom+size,size,size),"▶"))MobileHorizontal=1f;

            float right=Screen.width-92*s, actionY=Screen.height-255*s;
            if(GUI.Button(new Rect(right,actionY,78*s,54*s),"تفاعل"))MobileInteract=true;
            if(GUI.Button(new Rect(right,actionY+60*s,78*s,54*s),"جرار"))MobileEnterVehicle=true;
            if(GUI.Button(new Rect(right,actionY+120*s,78*s,54*s),"تشغيل"))MobileCultivator=true;
            if(GUI.Button(new Rect(right-88*s,actionY+120*s,78*s,54*s),"كاميرا"))MobileCamera=true;
            if(GUI.Button(new Rect(right-88*s,actionY+60*s,78*s,54*s),"المعدة"))MobileCycleImplement=true;
        }
    }
}