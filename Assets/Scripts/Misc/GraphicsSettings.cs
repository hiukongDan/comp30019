using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName ="newGraphicsSettings", menuName ="ConfigData/GraphicsSettings")]
public class GraphicsSettings : ScriptableObject
{
    public int antiAliasingLevel = 2;
    public bool isVSyncOn = false;
    public int targetFrameRate = 60;
    public ShadowQuality shadows = ShadowQuality.HardOnly;
    public GraphicsTier tier = GraphicsTier.Tier2;
    public float brightness = 0.31f;
    public Material brightnessMat;

    public void OnSetVSync(bool isOn)
    {
        isVSyncOn = isOn;
        QualitySettings.vSyncCount = isOn ? 1 : 0;
    }

    public void OnSetBrightness(float brightness)
    {
        this.brightness = brightness;
        Color color = brightnessMat.GetColor("_Tint");
        color.a = Mathf.Clamp(brightness, 0.1f, 0.9f);
        brightnessMat.SetColor("_Tint", color);
    }

    public void OnSetFramerate(int framerate)
    {
        targetFrameRate = framerate;
        Application.targetFrameRate = targetFrameRate;
    }

    public void OnSetGraphicsTier(GraphicsTier newTier)
    {
        tier = newTier;
        Graphics.activeTier = tier;
    }
}
