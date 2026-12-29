using UnityEngine;

public class FarmingWorld : MonoBehaviour
{
    public static FarmingWorld Instance { get; private set; }
    public int Money = 1000;
    public FarmingPlot.Crop SelectedCrop = FarmingPlot.Crop.Wheat;
    public Transform Farmer;
    public TractorVehicle Tractor;

    private void Awake() { Instance = this; }

    public void SelectCrop(int index)
    {
        SelectedCrop = (FarmingPlot.Crop)Mathf.Clamp(index, 0, 3);
        foreach (var plot in FindObjectsOfType<FarmingPlot>())
            plot.SetCrop(SelectedCrop);
    }

    public bool InteractNearest(float distance = 3f)
    {
        FarmingPlot nearest = null;
        float best = distance;
        foreach (var plot in FindObjectsOfType<FarmingPlot>())
        {
            float d = Vector3.Distance(Farmer.position, plot.transform.position);
            if (d < best) { best = d; nearest = plot; }
        }
        if (!nearest) return false;
        bool ok = nearest.Interact(ref Money);
        return ok;
    }
}
