using UnityEngine;
public class FarmingWorld : MonoBehaviour {
 public static FarmingWorld Instance {get;private set;}
 public int Money=1000;
 public int WaterLiters=100;
 public const int WaterCapacity=100;
 public FarmingPlot.Crop SelectedCrop=FarmingPlot.Crop.Wheat;
 public Transform Farmer;
 public TractorVehicle Tractor;
 private FarmingPlot nearestPlot;
 private static readonly Vector3 CanalPoint=new Vector3(-8f,0f,0f);
 private void Awake(){Instance=this;FarmingSaveSystem.Load(this);}
 public void SelectCrop(int index){SelectedCrop=(FarmingPlot.Crop)Mathf.Clamp(index,0,3);if(nearestPlot)nearestPlot.SetCrop(SelectedCrop);}
 public bool InteractNearest(float distance=3.5f){
  if(!Farmer)return false;
  if(Vector3.Distance(Farmer.position,new Vector3(CanalPoint.x,Farmer.position.y,CanalPoint.z))<4.5f){
   if(WaterLiters>=WaterCapacity){FarmingHUD.SetMessage("خزان المياه ممتلئ بالفعل.");return true;}
   WaterLiters=WaterCapacity;FarmingHUD.SetMessage("تم ملء خزان المياه من الترعة: 100 لتر.");FarmingSaveSystem.Save(this);return true;
  }
  FarmingPlot nearest=null;float best=distance;
  foreach(var p in FindObjectsOfType<FarmingPlot>()){float d=Vector3.Distance(Farmer.position,p.transform.position);if(d<best){best=d;nearest=p;}}
  if(!nearest)return false;
  nearestPlot=nearest;nearest.SetCrop(SelectedCrop);
  bool ok=nearest.Interact(ref Money,ref WaterLiters);
  if(ok){FarmingSaveSystem.Save(this);FarmingHUD.SetMessage("تم تنفيذ العمل في الأرض.");}
  else if(nearest.CurrentStage==FarmingPlot.Stage.Planted&&WaterLiters<20)FarmingHUD.SetMessage("المياه غير كافية. املأ الخزان من الترعة.");
  else FarmingHUD.SetMessage("لا يمكن تنفيذ هذه الخطوة الآن أو الرصيد غير كافٍ.");
  return true;
 }
 public void SaveGame(){FarmingSaveSystem.Save(this);}
 private void OnApplicationPause(bool paused){if(paused)SaveGame();}
 private void OnApplicationQuit(){SaveGame();}
}