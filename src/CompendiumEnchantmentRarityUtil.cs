using System;
using System.Reflection;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;

namespace EnchantmentCompendium;

/// <summary>图鉴内按稀有度排序；不编译期依赖各模组品质接口。</summary>
internal enum CompendiumRarity
{
	Common,
	Uncommon,
	Curse,
	Rare,
	Special,
	Hidden,
}

internal static class CompendiumEnchantmentRarityUtil
{
	internal static CompendiumRarity GetForTemplate(EnchantmentModel template)
	{
		if (template is Clone or TezcatarasEmber or Goopy or Glam or Imbued or Instinct)
			return CompendiumRarity.Special;

		if (TryGetModRarity(template, out var modRarity))
			return modRarity;

		return CompendiumRarity.Common;
	}

	private static bool TryGetModRarity(EnchantmentModel template, out CompendiumRarity rarity)
	{
		rarity = CompendiumRarity.Common;
		var type = template.GetType();
		var prop = type.GetProperty("RewardRarity", BindingFlags.Public | BindingFlags.Instance);
		if (prop == null)
			return false;

		var value = prop.GetValue(template);
		if (value == null)
			return false;

		if (value is CompendiumRarity direct)
		{
			rarity = direct;
			return true;
		}

		if (value is Enum enumValue && Enum.TryParse(typeof(CompendiumRarity), enumValue.ToString(), out var parsed)
		    && parsed is CompendiumRarity parsedRarity)
		{
			rarity = parsedRarity;
			return true;
		}

		return false;
	}
}
