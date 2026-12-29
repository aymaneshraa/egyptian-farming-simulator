using UnityEngine;

public class FarmingPlot : MonoBehaviour
{
    public enum Crop { Wheat, Corn, Rice, Cotton }
    public enum Stage { Unprepared, Prepared, Planted, Watered, Ready }

    [SerializeField] private Stage stage;
    [SerializeField] private Crop crop;
    [SerializeField] private float growthSeconds = 30f;
    private float growth;
    private Renderer plotRenderer;

    public Stage CurrentStage => stage;
    public Crop CurrentCrop => crop;

    private void Awake()
    {
        plotRenderer = GetComponent<Renderer>();
        Refresh();
    }

    public bool Interact(ref int money)
    {
        switch (stage)
        {
            case Stage.Unprepared:
                stage = Stage.Prepared;
                Refresh();
                return true;
            case Stage.Prepared:
                int seedCost = crop == Crop.Cotton ? 35 : 25;
                if (money < seedCost) return false;
                money -= seedCost;
                growthSeconds = crop == Crop.Rice ? 40f : crop == Crop.Cotton ? 35f : 30f;
                stage = Stage.Planted;
                Refresh();
                return true;
            case Stage.Planted:
                if (money < 10) return false;
                money -= 10;
                stage = Stage.Watered;
                growth = 0f;
                Refresh();
                return true;
            case Stage.Ready:
                money += crop == Crop.Wheat ? 120 : crop == Crop.Corn ? 155 : crop == Crop.Rice ? 190 : 230;
                stage = Stage.Unprepared;
                growth = 0f;
                Refresh();
                return true;
            default:
                return false;
        }
    }

    private void Update()
    {
        if (stage != Stage.Watered) return;
        growth += Time.deltaTime;
        if (growth >= growthSeconds)
        {
            stage = Stage.Ready;
            Refresh();
        }
    }

    public void SetCrop(Crop selected)
    {
        // Do not change the crop after seeds have been planted.
        if (stage == Stage.Unprepared || stage == Stage.Prepared)
            crop = selected;
    }

    private void Refresh()
    {
        if (!plotRenderer) return;
        Color c = stage == Stage.Ready ? new Color(.85f,.72f,.18f) :
                  stage == Stage.Watered ? new Color(.18f,.48f,.2f) :
                  stage == Stage.Planted ? new Color(.35f,.25f,.12f) :
                  stage == Stage.Prepared ? new Color(.48f,.32f,.18f) :
                  new Color(.28f,.22f,.14f);
        plotRenderer.material.color = c;
    }
}