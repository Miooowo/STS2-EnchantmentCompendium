# 0.0.1 — 2026-06-24

## Added
- Standalone enchantment compendium: browse enchantments from the base game and registered mods from the main menu Compendium screen, grouped by source.
- Public integration API (`EnchantmentCompendiumApi`) for other mods to register enchantment types via hard reference or soft reflection.
- Developer docs under `docs/mod-integration/`.

## Fixed
- Source grouping only treats **MoreEnchantStandalone** (assembly or `MoreEnchant.*` namespace) as **MoreEnchant**, so mods like **MoreEnchantments** appear in their own section.

## Note
- MoreEnchant enchantments appear automatically when both this mod and **MoreEnchantStandalone** are installed (no extra API calls required).
