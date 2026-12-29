using UnityEngine;

public static class FarmMarketSystem
{
    private static readonly int[] SeedBase = {25,25,30,35};
    private static readonly int[] SellBase = {120,155,190,230};

    private static float DailyFactor
    {
        get
        {
            FarmDayNightCycle clock=Object.FindObjectOfType<FarmDayNightCycle>();
            if(!clock)return 1f;
            float wave=Mathf.Sin(clock.timeOfDay/24f*Mathf.PI*2f);
            return Mathf.Clamp(1f+wave*.12f,.85f,1.15f);
        }
    }

    public static int GetSeedPrice(FarmingPlot.Crop crop)
    {
        int index=Mathf.Clamp((int)crop,0,3);
        return Mathf.Max(1,Mathf.RoundToInt(SeedBase[index]*DailyFactor));
    }

    public static int GetSellPrice(FarmingPlot.Crop crop)
    {
        int index=Mathf.Clamp((int)crop,0,3);
        return Mathf.Max(1,Mathf.RoundToInt(SellBase[index]*DailyFactor));
    }

    public static string GetArabicName(FarmingPlot.Crop crop)
    {
        switch(crop)
        {
            case FarmingPlot.Crop.Wheat:return "القمح";
            case FarmingPlot.Crop.Corn:return "الذرة";
            case FarmingPlot.Crop.Rice:return "الأرز";
            case FarmingPlot.Crop.Cotton:return "القطن";
            default:return "محصول";
        }
    }
}