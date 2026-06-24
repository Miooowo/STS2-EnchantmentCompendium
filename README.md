# EnchantmentCompendium

杀戮尖塔 2 附魔图鉴独立模组：在主菜单「图鉴」页增加「附魔图鉴」入口，浏览游戏中与各模组注册的附魔。

## 安装

从 [Releases](https://github.com/Miooowo/STS2-EnchantmentCompendium/releases) 下载 `EnchantmentCompendium-0.0.1.zip`，解压后将 `EnchantmentCompendium.dll`、`EnchantmentCompendium.json`、`EnchantmentCompendium.pck` 放入游戏 `mods/EnchantmentCompendium/` 目录。

## 与 MoreEnchant 的关系

- 本模组可单独安装，不依赖 MoreEnchant。
- 若同时安装 [MoreEnchantStandalone](https://github.com/Miooowo/STS2-MoreEnchantStandalone)，MoreEnchant 附魔会通过其 `ModelDb.DebugEnchantments` 补丁自动出现在图鉴中，无需额外集成代码。

## 第三方模组集成

见 [`docs/mod-integration/compendium-api.md`](docs/mod-integration/compendium-api.md)。
