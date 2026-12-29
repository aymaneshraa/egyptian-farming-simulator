using UnityEngine;

public class FarmingHUD : MonoBehaviour
{
    private GUIStyle style;
    private void OnGUI()
    {
        if (FarmingWorld.Instance == null) return;
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.box);
            style.fontSize = 18;
            style.alignment = TextAnchor.MiddleRight;
            style.normal.textColor = Color.white;
        }
        GUI.Box(new Rect(10, 10, 260, 42),
            "الرصيد: " + FarmingWorld.Instance.Money + " جنيه", style);
        GUI.Box(new Rect(10, 58, 260, 42),
            "E تفاعل | V تبديل الكاميرا", style);
        if (GUI.Button(new Rect(10, 108, 60, 38), "قمح")) FarmingWorld.Instance.SelectCrop(0);
        if (GUI.Button(new Rect(74, 108, 60, 38), "ذرة")) FarmingWorld.Instance.SelectCrop(1);
        if (GUI.Button(new Rect(138, 108, 60, 38), "أرز")) FarmingWorld.Instance.SelectCrop(2);
        if (GUI.Button(new Rect(202, 108, 60, 38), "قطن")) FarmingWorld.Instance.SelectCrop(3);
    }
}
