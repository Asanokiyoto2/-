
using UnityEngine;

public class GuardUI : MonoBehaviour
{
    public EnergyShield energyShield;

    [Header("ï\é¶à íu")]
    public Vector2 position = new Vector2(20f, 190f);
    public float boxSize = 150f;

    private GUIStyle titleStyle;
    private GUIStyle statusStyle;
    private GUIStyle keyStyle;
    private GUIStyle timeStyle;

    void Start()
    {
        if (energyShield == null)
        {
            energyShield =
                FindFirstObjectByType<EnergyShield>();
        }
    }

    void OnGUI()
    {
        if (energyShield == null)
            return;

        SetupStyles();

        float x = position.x;
        float y = Screen.height - position.y - 82f;

        // ÉpÉlÉãîwåi
        GUI.Box(
            new Rect(x, y, boxSize, 82f),
            GUIContent.none
        );

        bool ready = energyShield.IsReady;
        bool active = energyShield.IsActive;
        float progress = energyShield.CooldownProgress;

        Color readyColor = new Color(0.2f, 0.85f, 1f);
        Color activeColor = new Color(0.2f, 1f, 0.55f);
        Color cooldownColor = new Color(0.55f, 0.55f, 0.65f);

        Color stateColor = active
            ? activeColor
            : ready ? readyColor : cooldownColor;

        // SPACEÉLÅ[ï\é¶
        GUI.color = stateColor;

        GUI.Box(
            new Rect(x + 8f, y + 14f, 48f, 42f),
            "SP",
            keyStyle
        );

        GUI.color = Color.white;

        GUI.Label(
            new Rect(x + 61f, y + 8f, boxSize - 67f, 24f),
            "ÉKÅ[Éh",
            titleStyle
        );

        string status = active
            ? "GUARDING"
            : ready ? "READY" : "COOLDOWN";

        statusStyle.normal.textColor = stateColor;

        GUI.Label(
            new Rect(x + 61f, y + 30f, boxSize - 67f, 20f),
            status,
            statusStyle
        );

        if (active)
        {
            GUI.Label(
                new Rect(x + 61f, y + 48f, boxSize - 67f, 18f),
                energyShield.IsActive
                    ? "î≠ìÆíÜ"
                    : "",
                timeStyle
            );
        }
        else if (!ready)
        {
            GUI.Label(
                new Rect(x + 61f, y + 48f, boxSize - 67f, 18f),
                energyShield.CooldownRemaining.ToString("F1")
                    + " ïb",
                timeStyle
            );
        }

        // ÉQÅ[ÉWîwåi
        Rect bar = new Rect(
            x + 8f, y + 62f, boxSize - 16f, 10f
        );

        GUI.color = new Color(0.15f, 0.18f, 0.23f);
        GUI.DrawTexture(bar, Texture2D.whiteTexture);

        // ÉKÅ[ÉhèÛë‘ÉQÅ[ÉW
        GUI.color = stateColor;

        GUI.DrawTexture(
            new Rect(
                bar.x,
                bar.y,
                bar.width * progress,
                bar.height
            ),
            Texture2D.whiteTexture
        );

        GUI.color = Color.white;
    }

    void SetupStyles()
    {
        if (titleStyle != null)
            return;

        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 15;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.normal.textColor = Color.white;

        statusStyle = new GUIStyle(GUI.skin.label);
        statusStyle.fontSize = 12;
        statusStyle.fontStyle = FontStyle.Bold;

        keyStyle = new GUIStyle(GUI.skin.box);
        keyStyle.fontSize = 20;
        keyStyle.fontStyle = FontStyle.Bold;
        keyStyle.alignment = TextAnchor.MiddleCenter;
        keyStyle.normal.textColor = Color.white;

        timeStyle = new GUIStyle(GUI.skin.label);
        timeStyle.fontSize = 11;
        timeStyle.normal.textColor = Color.white;
    }
}
