using System;
using Godot;
using MegaCrit.Sts2.Core.Models;

namespace EnchantmentCompendium;

/// <summary>
/// 提供给外部模组的附魔图鉴注册 API。
/// 注册成功后，附魔将参与图鉴条目收集（前提：ModelDb 可解析且具备有效本地化标题）。
/// </summary>
public static class EnchantmentCompendiumApi
{
	/// <summary>按泛型注册附魔类型（硬依赖场景）。</summary>
	public static void RegisterEnchantmentType<TEnchantment>() where TEnchantment : EnchantmentModel
	{
		if (!TryRegisterEnchantmentType(typeof(TEnchantment), out var reason))
			throw new InvalidOperationException(reason);
	}

	/// <summary>按 <see cref="Type" /> 注册附魔类型（硬依赖/软依赖均可用）。</summary>
	public static void RegisterEnchantmentType(Type enchantmentType)
	{
		if (!TryRegisterEnchantmentType(enchantmentType, out var reason))
			throw new InvalidOperationException(reason);
	}

	/// <summary>
	/// 按 <see cref="Type"/> 注册附魔类型（软依赖反射场景推荐）。
	/// 重复注册不会报错，直接返回 <c>true</c>。
	/// </summary>
	public static bool TryRegisterEnchantmentType(Type enchantmentType, out string? reason)
	{
		if (CompendiumEnchantmentRegistry.TryRegister(enchantmentType, out reason))
			return true;

		if (reason != null && reason.Contains("already registered.", StringComparison.Ordinal))
		{
			GD.PushWarning($"[EnchantmentCompendium.Api] Duplicate registration ignored: {enchantmentType.FullName}");
			reason = null;
			return true;
		}

		GD.PushWarning($"[EnchantmentCompendium.Api] Registration failed: {reason}");
		return false;
	}

	/// <summary>
	/// 按程序集限定名注册附魔类型（软依赖反射场景推荐）。
	/// 例如：<c>MyMod.Enchantments.MyEnchant, MyModAssembly</c>
	/// </summary>
	public static bool TryRegisterEnchantmentType(string assemblyQualifiedTypeName, out string? reason)
	{
		reason = null;
		if (string.IsNullOrWhiteSpace(assemblyQualifiedTypeName))
		{
			reason = "Type name cannot be null or empty.";
			GD.PushWarning($"[EnchantmentCompendium.Api] Registration failed: {reason}");
			return false;
		}

		var type = Type.GetType(assemblyQualifiedTypeName, throwOnError: false);
		if (type == null)
		{
			reason = $"Type '{assemblyQualifiedTypeName}' not found.";
			GD.PushWarning($"[EnchantmentCompendium.Api] Registration failed: {reason}");
			return false;
		}

		return TryRegisterEnchantmentType(type, out reason);
	}
}
