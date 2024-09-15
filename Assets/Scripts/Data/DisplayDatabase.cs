using ExtremeExperiments;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager.UI;
using UnityEngine;

public class DisplayDatabase : MonoBehaviour
{
    private static Dictionary<IngredientType, string> _ingredientTypeDisplay = new Dictionary<IngredientType, string>
    {
        { IngredientType.LADYBUG_SPORE, "Ladybug Spore" },
        { IngredientType.FEIGN_DEATH, "Feign Death" },
        { IngredientType.STRONGER, "Stronger" },
        { IngredientType.HERBICIDE, "Herbicide" },

        { IngredientType.CEREBRAL_SPORE, "Cerebral Spore" },
        { IngredientType.FRAUDSTERS_NEGLIGENCE, "The Fraudster's Negligence" },
        { IngredientType.HUNTER, "Hunter" },
        { IngredientType.HEAVY_METAL, "Heavy Metal" },

        { IngredientType.WARRIOR_SPORE, "Warrior Spore" },
        { IngredientType.TARDINESS, "Tardiness" },
        { IngredientType.ANGER, "Anger" },
        { IngredientType.DESERTER, "Deserter" },

        { IngredientType.HORNSHROOM_SPORE, "Hornshroom Spore" },
        { IngredientType.PEACEFUL_SLEEP, "Peaceful Sleep" },
        { IngredientType.WISDOM, "Wisdom" },
        { IngredientType.DEBRIS, "Debris" },

        { IngredientType.INVERSHROOM_SPORE, "Invershroom Spore" },
        { IngredientType.NO_SIGNAL, "No Signal" },
        { IngredientType.SATELLITE, "Satellite" },
        { IngredientType.ROUTER, "Router" },
    };

    private static Dictionary<PotionType, string> _potionTypeDisply = new Dictionary<PotionType, string>
    {
        { PotionType.HEALING_POTION, "Healing Potion" },
        { PotionType.POISON_POTION, "Poison Potion" },
        { PotionType.ST_QUENTINS_ELIXIR, "St Quentins Elixir" },
        { PotionType.BAYLOCKS_ELIXIR, "Baylock's Elixir" },
        { PotionType.FREEZING_POTION, "Freezing Potion" },
        { PotionType.FEAR_POTION, "Fear Potion (1)" },
        { PotionType.TAUNT_POTION, "Taunt Potion" },
        { PotionType.HUNTER_POTION, "Hunter Potion" },
        { PotionType.FEAR_POTION_2, "Fear Potion (2)" }
    };

    private static Dictionary<PotionType, string> _potionDescriptionDisplay = new Dictionary<PotionType, string>
    {
        { PotionType.HEALING_POTION, "Heal 1 HP." },
        { PotionType.POISON_POTION, "Decrease the attack damage by half (for warrior, decrease 1), Duration : 5 mins." },
        { PotionType.ST_QUENTINS_ELIXIR, "Grants the strength to face human’s deepest fears." },
        { PotionType.BAYLOCKS_ELIXIR, "Lull humans into unconsciousness and sap human’s intellect." },
        { PotionType.FREEZING_POTION, "Mushroom would not move and attack during the duration, Duration : 3 mins." },
        { PotionType.FEAR_POTION, "Make mushroom move away from you." },
        { PotionType.TAUNT_POTION, "Make mushrooms come to you." },
        { PotionType.HUNTER_POTION, "Your bullets can track enemy." },
        { PotionType.FEAR_POTION_2, "Cannot move when there is mushroom around." }
    };

    private static Dictionary<MushroomStatus, string> _mushroomStatusDisplay = new Dictionary<MushroomStatus, string> 
    {
        { MushroomStatus.INITIAL, "Normal State" },
        { MushroomStatus.HYPNOSIS, "Hypnotised State" },
        { MushroomStatus.NOURISHMENT, "Nourished State" },
        { MushroomStatus.INVERSE, "Inversed State" }
    };

    private static Dictionary<MushroomType, string> _mushroomTypeDisplay = new Dictionary<MushroomType, string> 
    {
        { MushroomType.LADYBUG_MUSHROOM, "Ladybug Mushroom" },
        { MushroomType.CEREBRAL_RESEARCH_FUNGUS, "Cerebral Research Fungus" },
        { MushroomType.WARRIOR_MUSHROOM, "Warrior Mushroom" },
        { MushroomType.HORNSHROOM, "Hornshroom" },
        { MushroomType.INVERSHROOM, "Invershroom" }
    };


}
