using UnityEngine;
public class FarmingHUD : MonoBehaviour {
 private GUIStyle style;private static string message="مرحباً بك في مزرعتك المصرية";private static float timer;
 public static void SetMessage(string value){message=value;timer=4f;} private void Update(){if(timer>0)timer-=Time.deltaTime;}
 private void OnGUI(){if(FarmingWorld.Instance==null)return;float s=Mathf.Max(1f,Screen.width/1000f);if(style==null){style=new GUIStyle(GUI.skin.box);style.fontSize=Mathf.RoundToInt(17*s);style.alignment=TextAnchor.MiddleRight;style.normal.textColor=Color.white;}
 GUI.Box(new Rect(10,10,270*s,45*s),"الرصيد: "+FarmingWorld.Instance.Money+" جنيه",style);
 GUI.Box(new Rect(10,58,270*s,45*s),"المياه: "+FarmingWorld.Instance.WaterLiters+"/"+FarmingWorld.WaterCapacity+" لتر",style);
 GUI.Box(new Rect(10,106,290*s,42*s),"الوقت: "+GetClock()+" | E تفاعل | V كاميرا",style);
 GUI.Box(new Rect(10,150,290*s,38*s),"Enter جرار | F محراث",style);
 float y=194*s,w=62*s,h=38*s;
 if(GUI.Button(new Rect(10,y,w,h),"قمح"))FarmingWorld.Instance.SelectCrop(0);
 if(GUI.Button(new Rect(76*s,y,w,h),"ذرة"))FarmingWorld.Instance.SelectCrop(1);
 if(GUI.Button(new Rect(142*s,y,w,h),"أرز"))FarmingWorld.Instance.SelectCrop(2);
 if(GUI.Button(new Rect(208*s,y,w,h),"قطن"))FarmingWorld.Instance.SelectCrop(3);
 if(timer>0)GUI.Box(new Rect(Screen.width*.25f,12*s,Screen.width*.5f,42*s),message,style);
 if(GUI.Button(new Rect(Screen.width-125*s,Screen.height-60*s,110*s,45*s),"حفظ")){FarmingWorld.Instance.SaveGame();SetMessage("تم حفظ تقدم المزرعة.");}}
}