using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="newPotionGameplayData", menuName ="ItemData/PotionGameplayData")]
public class PotionGameplayData : ScriptableObject
{
    public float hpRecoverAmount = 1.0f;

    public float poisonAmount = 0.1f;
    public float poisonDuration = 1.0f;
    public float poisonTick = 0.2f;
}
