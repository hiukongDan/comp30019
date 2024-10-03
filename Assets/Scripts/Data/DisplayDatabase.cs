using ExtremeExperiments;
using System.Collections.Generic;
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

    private static Dictionary<IngredientType, string> _ingredientDescriptionDisplay = new Dictionary<IngredientType, string>
    {
        { IngredientType.LADYBUG_SPORE, "Spore generated from normal ladybug mushroom." },
        { IngredientType.FEIGN_DEATH, "Spore generated from Hypnosis-affected ladybug mushroom." },
        { IngredientType.STRONGER, "Spore generated from Nourishment-affected ladybug mushroom." },
        { IngredientType.HERBICIDE, "Spore generated from Inverse-affected ladybug mushroom." },

        { IngredientType.CEREBRAL_SPORE, "Spore generated from normal cerebral research fungus." },
        { IngredientType.FRAUDSTERS_NEGLIGENCE, "Spore generated from Hypnosis-affected cerebral research fungus." },
        { IngredientType.HUNTER, "Spore generated from Nourishment-affected cerebral research fungus." },
        { IngredientType.HEAVY_METAL, "Spore generated from Inverse-affected cerebral research fungus." },

        { IngredientType.WARRIOR_SPORE, "Spore generated from normal warrior mushroom." },
        { IngredientType.TARDINESS, "Spore generated from Hypnosis-affected warrior mushroom." },
        { IngredientType.ANGER, "Spore generated from Nourishment-affected warrior mushroom." },
        { IngredientType.DESERTER, "Spore generated from Inverse-affected warrior mushroom." },

        { IngredientType.HORNSHROOM_SPORE, "Spore generated from normal Hornshroom." },
        { IngredientType.PEACEFUL_SLEEP, "Spore generated from Hypnosis-affected Hornshroom." },
        { IngredientType.WISDOM, "Spore generated from Nourishment-affected Hornshroom." },
        { IngredientType.DEBRIS, "Spore generated from Inverse-affected Hornshroom." },

        { IngredientType.INVERSHROOM_SPORE, "Spore generated from normal Invershroom." },
        { IngredientType.NO_SIGNAL, "Spore generated from Hypnosis-affected Invershroom." },
        { IngredientType.SATELLITE, "Spore generated from Nourishment-affected Invershroom." },
        { IngredientType.ROUTER, "Spore generated from Inverse-affected Invershroom." },
    };

    private static Dictionary<PotionType, string> _potionTypeDisplay = new Dictionary<PotionType, string>
    {
        { PotionType.HEALING_POTION, "Healing Potion" },
        { PotionType.POISON_POTION, "Poison Potion" },
        { PotionType.ST_QUENTINS_ELIXIR, "St Quentins Elixir" },
        { PotionType.BAYLOCKS_ELIXIR, "Baylock's Elixir" },
        { PotionType.FREEZING_POTION, "Freezing Potion" },
        { PotionType.FEAR_POTION, "Fear Potion" },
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

    public static string GetIngredientNameDisplay(IngredientType type)
    {
        if (_ingredientTypeDisplay.ContainsKey(type))
        {
            return _ingredientTypeDisplay[type];
        }
        return "Unknown Ingredient";
    }

    public static string GetIngredientDescriptionDisplay(IngredientType type)
    {
        if (_ingredientDescriptionDisplay.ContainsKey(type))
        {
            return _ingredientDescriptionDisplay[type];
        }
        return "Unknown Ingredient";
    }

    public static string GetPotionNameDisplay(PotionType type)
    {
        if (_potionTypeDisplay.ContainsKey(type))
        {
            return _potionTypeDisplay[type];
        }
        return "Unknown Potion";
    }

    public static string GetPotionDescriptionDisplay(PotionType type)
    {
        if (_potionDescriptionDisplay.ContainsKey(type))
        {
            return _potionDescriptionDisplay[type];
        }
        return "Unknown Potion";
    }

    public static string GetMushroomStatusDisplay(MushroomStatus status)
    {
        if (_mushroomStatusDisplay.ContainsKey(status))
        {
            return _mushroomStatusDisplay[status];
        }
        return "Unknown Status";
    }

    public static string GetMushroomNameDisplay(MushroomType type)
    {
        if (_mushroomTypeDisplay.ContainsKey(type))
        {
            return _mushroomTypeDisplay[type];
        }
        return "Unknown mushroom";
    }

}
