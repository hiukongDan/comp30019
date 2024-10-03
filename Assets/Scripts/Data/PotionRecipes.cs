using System.Collections.Generic;
using UnityEngine;

namespace ExtremeExperiments {
	public static class PotionRecipes
	{
		private static string HEALING_POTION = @"
		{
			""potionType"": ""HEALING_POTION"",
			""ingredients"": [
				{
					""name"": ""INVERSHROOM_SPORE"",
					""count"": 3
				},
				{
					""name"": ""HORNSHROOM_SPORE"",
					""count"": 1
				}
			]
		}
		";

		private static string POISON_POTION = @"
		{
			""potionType"": ""POISON_POTION"",
			""ingredients"": [
				{
					""name"": ""HUNTER"",
					""count"": 2
				}
			]
		}
		";

		private static string ST_QUENTINS_ELIXIR = @"
		{
			""potionType"": ""ST_QUENTINS_ELIXIR"",
			""ingredients"": [
				{
					""name"": ""FRAUDSTERS_NEGLIGENCE"",
					""count"": 1
				},
				{
					""name"": ""WARRIOR_SPORE"",
					""count"": 3
				},
				{
					""name"": ""ROUTER"",
					""count"": 2
				}
			]
		}
		";

		private static string BAYLOCKS_ELIXIR = @"
		{
			""potionType"": ""BAYLOCKS_ELIXIR"",
			""ingredients"": [
				{
					""name"": ""FRAUDSTERS_NEGLIGENCE"",
					""count"": 1
				},
				{
					""name"": ""ANGER"",
					""count"": 2
				},
				{
					""name"": ""INVERSHROOM_SPORE"",
					""count"": 4
				}
			]
		}
		";

		private static string FREEZING_POTION = @"
		{
			""potionType"": ""FREEZING_POTION"",
			""ingredients"": [
				{
					""name"": ""HERBICIDE"",
					""count"": 1
				}
			]
		}
		";

		private static string FEAR_POTION = @"
		{
			""potionType"": ""FEAR_POTION"",
			""ingredients"": [
				{
					""name"": ""WARRIOR_SPORE"",
					""count"": 2
				}
			]
		}
		";

		private static string TAUNT_POTION = @"
		{
			""potionType"": ""TAUNT_POTION"",
			""ingredients"": [
				{
					""name"": ""WARRIOR_SPORE"",
					""count"": 1
				},
				{
					""name"": ""HEAVY_METAL"",
					""count"": 1
				}
			]
		}
		";

		private static string HUNTER_POTION = @"
		{
			""potionType"": ""HUNTER_POTION"",
			""ingredients"": [
				{
					""name"": ""HUNTER"",
					""count"": 1
				},
				{
					""name"": ""WISDOM"",
					""count"": 1
				},
				{
					""name"": ""ROUTER"",
					""count"": 1
				}
			]
		}
		";

		private static string FEAR_POTION_2 = @"
		{
			""potionType"": ""FEAR_POTION_2"",
			""ingredients"": [
				{
					""name"": ""DESERTER"",
					""count"": 1
				},
				{
					""name"": ""DEBRIS"",
					""count"": 1
				}
			]
		}
		";

		private static Dictionary<PotionType, string> _recipes = new Dictionary<PotionType, string>{
			{ PotionType.HEALING_POTION,		HEALING_POTION },
			{ PotionType.POISON_POTION,			POISON_POTION },
			{ PotionType.ST_QUENTINS_ELIXIR,	ST_QUENTINS_ELIXIR },
			{ PotionType.BAYLOCKS_ELIXIR,		BAYLOCKS_ELIXIR },
			{ PotionType.FREEZING_POTION,		FREEZING_POTION },
			{ PotionType.FEAR_POTION,			FEAR_POTION },
			{ PotionType.TAUNT_POTION,			TAUNT_POTION },
			{ PotionType.HUNTER_POTION,			HUNTER_POTION },
			{ PotionType.FEAR_POTION_2,			FEAR_POTION_2 }
		};

		public static string GetRecipe(PotionType type)
		{
			return _recipes[type];
		}

		public static void Test()
		{
			foreach (PotionType type in _recipes.Keys)
			{
				PotionData data = JsonUtility.FromJson<PotionData>(GetRecipe(type));
				Debug.Log(data.ToString());
			}
		}
	
	}

};
