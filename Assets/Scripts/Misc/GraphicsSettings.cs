using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName ="newGraphicsSettings", menuName ="ConfigData/GraphicsSettings")]
public class GraphicsSettings : ScriptableObject
{
    public int antiAliasingLevel = 2;
    public int vSyncCount = 1;
    public float targetFrameRate = 60;
    public ShadowQuality shadows = ShadowQuality.HardOnly;
    public GraphicsTier tier = GraphicsTier.Tier2;
}
