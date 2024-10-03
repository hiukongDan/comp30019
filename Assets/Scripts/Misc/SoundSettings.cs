using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="newSoundSettings", menuName ="ConfigData/SoundSettings")]
public class SoundSettings : ScriptableObject
{
    [Range(0, 100)]
    public float masterVolumn;
    [Range(0, 100)]
    public float vfxVolumn;
    [Range(0, 100)]
    public float bgmVolumn;
    [Range(0, 100)]
    public float dialogueVolumn;
}
