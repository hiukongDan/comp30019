using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GraphicsSettingsTab : MonoBehaviour
{
    public GraphicsSettings graphicsSettings;

    private void OnEnable()
    {
        Toggle vsync = transform.Find("VSync/Toggle").GetComponent<Toggle>();
        Slider brightness = transform.Find("Brightness/Slider").GetComponent<Slider>();
        Slider framerate = transform.Find("Framerate/Slider").GetComponent<Slider>();
        TMP_Text fr_text = transform.Find("Framerate/Value").GetComponent<TMP_Text>();

        if (graphicsSettings != null)
        {
            vsync.isOn = graphicsSettings.isVSyncOn;
            brightness.value = graphicsSettings.brightness;
            framerate.value = graphicsSettings.targetFrameRate;
            framerate.minValue = 24;
            framerate.maxValue = (int)Screen.mainWindowDisplayInfo.refreshRate.value;
            fr_text.text = $"@{framerate.value.ToString()}";
        }

        StartCoroutine(doLateEnable());
    }

    public void OnChangeVsync(Toggle toggle)
    {
        if (graphicsSettings != null)
        {
            graphicsSettings.OnSetVSync(toggle.isOn);
        }
    }

    public void OnChangeBrightness(Slider slider)
    {
        if (graphicsSettings != null)
        {
            graphicsSettings.OnSetBrightness(slider.value);
        }
    }

    public void OnChangeFramerate(Slider slider)
    {
        if (graphicsSettings != null)
        {
            graphicsSettings.OnSetFramerate((int)slider.value);
            transform.Find("Framerate/Value").GetComponent<TMP_Text>().text = $"@{graphicsSettings.targetFrameRate.ToString()}";
        }
    }

    public void OnChangeGraphicsTier(ToggleGroup toggleGroup)
    {
        if (graphicsSettings != null)
        {
            Toggle toggle = toggleGroup.GetFirstActiveToggle();
            if (toggle.name.Equals("ToggleLow"))
            {
                graphicsSettings.OnSetGraphicsTier(UnityEngine.Rendering.GraphicsTier.Tier1);
            } else if(toggle.name.Equals("ToggleMiddle"))
            {
                graphicsSettings.OnSetGraphicsTier(UnityEngine.Rendering.GraphicsTier.Tier2);
            } else if(toggle.name.Equals("ToggleHigh"))
            {
                graphicsSettings.OnSetGraphicsTier(UnityEngine.Rendering.GraphicsTier.Tier3);
            }
        }
    }

    IEnumerator doLateEnable()
    {
        yield return null;

        ToggleGroup tier = transform.Find("Quality/ToggleGroup").GetComponent<ToggleGroup>();

        if (graphicsSettings != null)
        {
            switch (graphicsSettings.tier)
            {
                case UnityEngine.Rendering.GraphicsTier.Tier1:
                    tier.transform.Find("ToggleLow").GetComponent<Toggle>().isOn = true;
                    break;
                case UnityEngine.Rendering.GraphicsTier.Tier2:
                    tier.transform.Find("ToggleMiddle").GetComponent<Toggle>().isOn = true;
                    break;
                case UnityEngine.Rendering.GraphicsTier.Tier3:
                    tier.transform.Find("ToggleHigh").GetComponent<Toggle>().isOn = true;
                    break;
                default:
                    break;
            }
        }
    }

}
