using UnityEngine;
public class FarmingPlot : MonoBehaviour {
 public enum Crop { Wheat, Corn, Rice, Cotton }
 public enum Stage { Unprepared, Prepared, Planted, Watered, Ready }
 [SerializeField] private Stage stage; [SerializeField] private Crop crop; [SerializeField] private float growthSeconds=30f;
 private float growth; private Renderer plotRenderer; private Transform cropVisual;
 public Stage CurrentStage=>stage; public Crop CurrentCrop=>crop; public float GrowthProgress=>growthSeconds<=0?0:Mathf.Clamp01(growth/growthSeconds);
 private void Awake(){plotRenderer=GetComponent<Renderer>();Refresh();}
 public bool Plow(){if(stage!=Stage.Unprepared)return false;stage=Stage.Prepared;Refresh();return true;}
 public bool Interact(ref int money,ref int water){
  if(stage==Stage.Prepared){int cost=FarmMarketSystem.GetSeedPrice(crop);if(money<cost)return false;money-=cost;growthSeconds=crop==Crop.Rice?40f:crop==Crop.Cotton?35f:crop==Crop.Corn?30f:25f;stage=Stage.Planted;CreateCropVisual();Refresh();return true;}
  if(stage==Stage.Planted){if(water<20)return false;water-=20;stage=Stage.Watered;growth=0;Refresh();return true;}
  if(stage==Stage.Ready){money+=FarmMarketSystem.GetSellPrice(crop);stage=Stage.Unprepared;growth=0;if(cropVisual)Destroy(cropVisual.gameObject);cropVisual=null;Refresh();return true;} return false;
 }
 public bool MachinePlant(ref int money,Crop selected)
 {
  if(stage!=Stage.Prepared)return false;
  crop=selected;
  int cost=FarmMarketSystem.GetSeedPrice(crop);
  if(money<cost)return false;
  money-=cost;
  growthSeconds=crop==Crop.Rice?40f:crop==Crop.Cotton?35f:crop==Crop.Corn?30f:25f;
  stage=Stage.Planted;
  CreateCropVisual();
  Refresh();
  return true;
 }
 public bool MachineWater(ref int water)
 {
  if(stage!=Stage.Planted||water<20)return false;
  water-=20;
  stage=Stage.Watered;
  growth=0;
  Refresh();
  return true;
 }
 public bool MachineHarvest(ref int money)
 {
  if(stage!=Stage.Ready)return false;
  money+=FarmMarketSystem.GetSellPrice(crop);
  stage=Stage.Unprepared;
  growth=0;
  if(cropVisual)Destroy(cropVisual.gameObject);
  cropVisual=null;
  Refresh();
  return true;
 }
 public bool Interact(ref int money){int water=20;return Interact(ref money,ref water);}
 private void Update(){if(stage!=Stage.Watered)return;growth+=Time.deltaTime;if(cropVisual){float p=GrowthProgress;cropVisual.localScale=new Vector3(.8f,Mathf.Lerp(.2f,1.7f,p),.8f);cropVisual.localPosition=new Vector3(0,.15f+cropVisual.localScale.y*.5f,0);}if(growth>=growthSeconds){stage=Stage.Ready;Refresh();}}
 public void SetCrop(Crop selected){if(stage==Stage.Unprepared||stage==Stage.Prepared)crop=selected;}
 public void Restore(Stage savedStage,Crop savedCrop,float savedProgress){stage=savedStage;crop=savedCrop;growthSeconds=crop==Crop.Rice?40f:crop==Crop.Cotton?35f:crop==Crop.Corn?30f:25f;growth=Mathf.Clamp01(savedProgress)*growthSeconds;if(stage==Stage.Planted||stage==Stage.Watered||stage==Stage.Ready)CreateCropVisual();Refresh();}
 private void CreateCropVisual(){if(cropVisual)return;GameObject v=GameObject.CreatePrimitive(PrimitiveType.Cube);v.name=crop+" Crop";v.transform.SetParent(transform);v.transform.localPosition=new Vector3(0,.3f,0);v.transform.localScale=new Vector3(.8f,.3f,.8f);Collider c=v.GetComponent<Collider>();if(c)Destroy(c);cropVisual=v.transform;v.GetComponent<Renderer>().material.color=crop==Crop.Wheat?new Color(.55f,.62f,.15f):new Color(.18f,.48f,.16f);}
 private void Refresh(){if(!plotRenderer)return;plotRenderer.material.color=stage==Stage.Ready?new Color(.85f,.72f,.18f):stage==Stage.Watered?new Color(.18f,.48f,.2f):stage==Stage.Planted?new Color(.35f,.25f,.12f):stage==Stage.Prepared?new Color(.48f,.32f,.18f):new Color(.28f,.22f,.14f);}
}