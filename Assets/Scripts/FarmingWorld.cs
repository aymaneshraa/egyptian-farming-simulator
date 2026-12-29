using UnityEngine;
public class FarmingWorld : MonoBehaviour {
 public static FarmingWorld Instance {get;private set;} public int Money=1000; public FarmingPlot.Crop SelectedCrop=FarmingPlot.Crop.Wheat; public Transform Farmer; public TractorVehicle Tractor; private FarmingPlot nearestPlot;
 private void Awake(){Instance=this;FarmingSaveSystem.Load(this);}
 public void SelectCrop(int index){SelectedCrop=(FarmingPlot.Crop)Mathf.Clamp(index,0,3);if(nearestPlot)nearestPlot.SetCrop(SelectedCrop);}
 public bool InteractNearest(float distance=3.5f){if(!Farmer)return false;FarmingPlot nearest=null;float best=distance;foreach(var p in FindObjectsOfType<FarmingPlot>()){float d=Vector3.Distance(Farmer.position,p.transform.position);if(d<best){best=d;nearest=p;}}if(!nearest)return false;nearestPlot=nearest;nearest.SetCrop(SelectedCrop);bool ok=nearest.Interact(ref Money);if(ok)FarmingSaveSystem.Save(this);return ok;}
 public void SaveGame(){FarmingSaveSystem.Save(this);}
}