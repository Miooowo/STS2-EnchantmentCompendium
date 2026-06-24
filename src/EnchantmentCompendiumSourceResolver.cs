using System;
using System.Linq;
using System.Text;
using MegaCrit.Sts2.Core.Models;

namespace EnchantmentCompendium;

/// <summary>为附魔图鉴解析“来源模组”名称，优先识别 Compat 命名空间，再回退到程序集。</summary>
internal static class EnchantmentCompendiumSourceResolver
{
	/// <summary>MoreEnchantStandalone 在图鉴中的分组标题（勿与程序集前缀模糊匹配混用）。</summary>
	internal const string MoreEnchantDisplayName = "MoreEnchant";

	internal static string ResolveDisplayName(EnchantmentModel model)
	{
		var type = model.GetType();
		if (TryResolveCompatDisplayName(type, out var compatName))
			return compatName;

		if (IsMoreEnchantStandaloneSource(type))
			return MoreEnchantDisplayName;

		if (IsBaseGameType(type))
			return "Base Game";

		var assemblyName = type.Assembly.GetName().Name;
		return NormalizeLabel(assemblyName);
	}

	private static bool TryResolveCompatDisplayName(Type type, out string displayName)
	{
		displayName = string.Empty;
		var ns = type.Namespace;
		if (string.IsNullOrWhiteSpace(ns))
			return false;

		const string marker = ".Compat.";
		var idx = ns.IndexOf(marker, StringComparison.Ordinal);
		if (idx < 0)
			return false;

		var tail = ns[(idx + marker.Length)..];
		if (string.IsNullOrWhiteSpace(tail))
			return false;

		var raw = tail.Split('.').FirstOrDefault();
		if (string.IsNullOrWhiteSpace(raw))
			return false;

		displayName = NormalizeLabel(raw);
		return true;
	}

	/// <summary>
	/// 仅识别本仓库的 MoreEnchantStandalone，避免与 <c>MoreEnchantments</c> 等同前缀模组混为一组。
	/// </summary>
	private static bool IsMoreEnchantStandaloneSource(Type type)
	{
		var assemblyName = type.Assembly.GetName().Name ?? string.Empty;
		if (string.Equals(assemblyName, "MoreEnchantStandalone", StringComparison.OrdinalIgnoreCase))
			return true;

		var ns = type.Namespace ?? string.Empty;
		return ns.StartsWith("MoreEnchant.", StringComparison.Ordinal);
	}

	private static bool IsBaseGameType(Type type)
	{
		var ns = type.Namespace ?? string.Empty;
		return ns.StartsWith("MegaCrit.Sts2.", StringComparison.Ordinal);
	}

	private static string NormalizeLabel(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
			return "Unknown";

		var name = raw.Trim();

		if (name.StartsWith("STS2_", StringComparison.OrdinalIgnoreCase))
			name = name["STS2_".Length..];

		if (name.StartsWith("Sts2.", StringComparison.OrdinalIgnoreCase))
			name = name["Sts2.".Length..];

		if (name.EndsWith("Mod", StringComparison.OrdinalIgnoreCase) && name.Length > 3)
			name = name[..^3];

		var sb = new StringBuilder(name.Length);
		var lastWasSpace = false;
		foreach (var ch in name)
		{
			if (ch is '_' or '-' or '.')
			{
				if (!lastWasSpace)
				{
					sb.Append(' ');
					lastWasSpace = true;
				}
				continue;
			}

			sb.Append(ch);
			lastWasSpace = ch == ' ';
		}

		var normalized = sb.ToString().Trim();
		return string.IsNullOrWhiteSpace(normalized) ? "Unknown" : normalized;
	}
}
