using ExtremeExperiments;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "newGameHudDisplayData", menuName = "UIData/GameHudDisplayData")]
public class GameHudDisplayData : ScriptableObject
{
    public SporeElement[] spores;
    public PotionElement[] potions;
    public Sprite[] hearts;

    private Dictionary<MushroomStatus, Sprite> sporeSpriteDict;
    private Dictionary<PotionType, Sprite> potionSpriteDict;

    public void BuildDictionary()
    {
        if (sporeSpriteDict == null)
        {
            sporeSpriteDict = new Dictionary<MushroomStatus, Sprite>();
            for (int i = 0; i < spores.Length; i++)
            {
                sporeSpriteDict.Add(spores[i].type, spores[i].sprite);
            }
        }

        if (potionSpriteDict == null)
        {
            potionSpriteDict = new Dictionary<PotionType, Sprite>();
            for (int i = 0; i < potions.Length; i++)
            {
                potionSpriteDict.Add(potions[i].type, potions[i].sprite);
            }
        }
    }

    public Sprite GetSporeSprite(MushroomStatus type)
    {
        if (sporeSpriteDict == null)
        {
            BuildDictionary();
        }

        if (sporeSpriteDict.ContainsKey(type))
        {
            return sporeSpriteDict[type];
        }
        return null;
    }

    public Sprite GetPotionSprite(PotionType type)
    {
        if (potionSpriteDict == null)
        {
            BuildDictionary();
        }

        if (potionSpriteDict.ContainsKey(type))
        {
            return potionSpriteDict[type];
        }
        return null;
    }

    [Serializable]
    public struct SporeElement
    {
        public MushroomStatus type;
        public Sprite sprite;
    }

    [Serializable]
    public struct PotionElement
    {
        public PotionType type;
        public Sprite sprite;
    }
}
