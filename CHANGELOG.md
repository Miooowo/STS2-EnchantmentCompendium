# 更新日志

---
## 0.0.1

发布日期：2026-06-24

### 新增
- 独立附魔图鉴模组：主菜单图鉴页增加「附魔图鉴」入口，按来源分组浏览游戏中与各模组注册的附魔。
- 对外注册 API：`EnchantmentCompendiumApi`（`RegisterEnchantmentType` / `TryRegisterEnchantmentType`），支持硬依赖与软依赖反射集成。
- 集成文档：`docs/mod-integration/`（API 说明、硬/软依赖示例、验证清单）。

### 修复
- 来源分组仅识别 `MoreEnchantStandalone` 程序集或 `MoreEnchant.*` 命名空间，避免与 `MoreEnchantments` 等其他「更多附魔」类模组混在同一分组。
