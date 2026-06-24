using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace EnchantmentCompendium.scripts;

[ModInitializer("Init")]
public static class Entry
{
	public const string ModId = "EnchantmentCompendium";

	public static void Init()
	{
		var harmony = new Harmony(ModId);
		harmony.PatchAll(Assembly.GetExecutingAssembly());
	}
}
