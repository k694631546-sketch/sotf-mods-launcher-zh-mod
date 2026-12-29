# SotF Mods 启动器汉化（SotF Mods Launcher Chinese Localization）

《森林之子》（Sons Of The Forest）第三方启动器 **SotF Mods Launcher** 的简体中文汉化，以标准 **RedLoader Mod** 形式发布。安装后可在游戏内模组管理器中勾选、启用或关闭，无需修改 `RedLoader.dll`，也无需替换启动器文件。

Chinese localization for the **SotF Mods Launcher**, packaged as a standard **RedLoader mod** so it can be managed from the in-game mod manager. It does not modify `RedLoader.dll` or any game files.

> 非官方社区汉化 / Unofficial community localization

## 特性 / Features

- **全界面简体中文**：标题菜单、存档、模组管理、配置方案、设置、更新、整合包、服务器等界面共 **716 条**文案。
- **官方术语校准**：参考《森林之子》官方简体中文词表，统一 `Log → 原木`、`Inventory → 物品栏`、`Backpack → 背包`、`Save → 存档`、`Load → 载入`、`Crossbow → 十字弓弩` 等术语。
- **设置不再混淆**：主页的 `OPTIONS` 汉化为「设置」；`PROFILES` 汉化为「配置方案」，两处不再混用。
- **中文字体**：运行时把启动器内嵌的 Roboto 替换为微软雅黑（依次回退到 Microsoft YaHei UI / SimHei / SimSun / Noto Sans CJK SC），保持字重与字号。
- **零侵入**：通过 Harmony 在内存中处理文本绘制与字体，不写回任何游戏或启动器文件。
- **标准 Mod**：带完整 `manifest.json`，游戏内「管理模组」可见、可开关。

## 原项目致谢 / Credits

- **原启动器**：[SotF Mods Launcher](https://github.com/ChoqueCastroLD/sotf-mods-launcher)，作者 **ChoqueCastroLD**（LGPL-2.1）。本仓库仅提供运行时汉化，不包含原项目源码或二进制。
- **RedLoader / SonsSdk**：Sons Of The Forest Mod Loader 生态。
- **汉化 / Localization**：**hunningtuu (HunNingTuu)**。
- 游戏《Sons Of The Forest》及相关名称归其权利人所有。

## 兼容性 / Compatibility

| 项目 | 版本 |
|---|---|
| 游戏 | Sons Of The Forest 1.0.0（Steam） |
| RedLoader | 0.8.6（官方或社区重编译版均可） |
| 平台 | Windows（需要系统安装微软雅黑或其它 CJK 字体） |
| 依赖 | 无。本 Mod 自动作用于启动器；原版 Nebula Menu 与其汉化为可选搭配，不强制依赖 |

## 安装 / Installation

1. 先安装好 **RedLoader 0.8.6** 及游戏。
2. 下载本仓库 Release 中的 `SotfModsLauncherZh-1.0.0.zip`。
3. 将压缩包解压到 **游戏根目录**，使其结构为：

   ```text
   游戏根目录/
   └── Mods/
       ├── SotfModsLauncherZh.dll
       └── SotfModsLauncherZh/
           └── manifest.json
   ```

4. 启动游戏，在启动器或游戏内模组管理器中确认 **SotF Mods 启动器汉化** 已启用。
5. 启动器会在加载完成后自动重绘为中文。

首次进入时 RedLoader 会先完成初始化，若在补丁挂上之前已经绘制了一帧英文标题，属于正常现象，重绘后会立即切换为中文。

## 从源码构建 / Build from source

需要 .NET SDK 8（生成 `net6.0` 目标）以及已安装 RedLoader 的游戏目录。

```powershell
pwsh -File build.ps1 -GamePath "E:\steam\steamapps\common\Sons Of The Forest"
```

或直接执行：

```powershell
dotnet build SotfModsLauncherZh\SotfModsLauncherZh.csproj -c Release `
  -p:GamePath="E:\steam\steamapps\common\Sons Of The Forest" `
  -p:ProjectAlias=_Redloader
```

构建会读取游戏目录中的 `RedLoader.dll`、`SonsSdk.dll`、`0Harmony.dll`（不打包进本仓库），生成：

- `SotfModsLauncherZh\bin\Release\net6.0\SotfModsLauncherZh.dll`
- `ReleaseBuild\SotfModsLauncherZh-1.0.0.zip`

## 工作原理 / How it works

- `Localization.cs`：内嵌 `zh.json`，采用「整串精确匹配 → 仅对含非字母字符的键做最长优先片段替换 + ASCII 词边界保护」两阶段策略，避免 `On`、`All` 等短词误伤。
- `LauncherPatches.cs`：对 `RedLoader.Launcher.LauncherWindow` 的文本入口（`Trim`、`TextWidth`、`Txt`、`RenderText`、`FitText`、`Para`）做 Harmony Prefix 翻译；`Para` 增加中文逐字测宽折行；`Font` 做 Postfix 替换字体。
- `FontProvider.cs`：用 GDI+ 加载系统中文字体并按字号/字重缓存。
- `Main.cs`：作为 `SonsMod` 手动挂接 7 个补丁，并通过反射调用 `LauncherWindow.Redraw()` 请求立即重绘。

## 相关项目 / Related

- Nebula Menu 汉化：<https://github.com/k694631546-sketch/nebula-menu-zh>
- 启动器汉化（修改启动器离线版本）：<https://github.com/k694631546-sketch/sotf-mods-launcher-zh>

## 许可 / License

本仓库中的汉化代码与词典以 [MIT License](LICENSE) 发布。原 SotF Mods Launcher 项目及其商标、代码归原作者 ChoqueCastroLD 所有，本项目不包含其源码。
