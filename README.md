![Melvor2Aurora · Pet Codex / 宠物图鉴](media/cover.png)

# Melvor2Aurora-PetCodex

**03 / Pet Codex · 宠物图鉴 · v0.1.0**
[English](#english) · [简体中文](#简体中文) · [Screenshots / 游戏截图](#screenshots) · [Downloads / 下载](https://github.com/transbot/Melvor2Aurora-PetCodex/releases/latest) · [Source / 源码](https://github.com/transbot/Melvor2Aurora-PetCodex)

## English

See which pets you have collected, which ones you are missing and what they do. Press **F8** after loading a character. Press **F8** again or **Esc** to close.

- Search by pet name, skill or bonus. Combine words to narrow the list, then filter by collection status.
- Choose a pet to see its source and passive bonuses. For pets unlocked through experience, the chance shown for 100 XP is an example. The actual chance depends on the XP earned in that action.
- This is a read-only guide. It cannot unlock pets, change levels or spend resources.

### Screenshots

The selected pet shows its skill, unlock chance and permanent bonus. Captured in a test save with v0.1.0. Select any image to view it at full size. [Gallery on GitHub](https://github.com/transbot/Melvor2Aurora-PetCodex/tree/main/media/screenshots)

| English | 简体中文 |
| :---: | :---: |
| [![Pet Codex · English](media/screenshots/en_GB.png)](media/screenshots/en_GB.png) | [![Pet Codex · 简体中文](media/screenshots/zh_CN.png)](media/screenshots/zh_CN.png) |

| 日本語 | 한국어 |
| :---: | :---: |
| [![Pet Codex · 日本語](media/screenshots/ja_JP.png)](media/screenshots/ja_JP.png) | [![Pet Codex · 한국어](media/screenshots/ko_KR.png)](media/screenshots/ko_KR.png) |

<details>
<summary>More screenshots · Deutsch, Français, Español, Português (Brasil)</summary>

| Deutsch | Français |
| :---: | :---: |
| [![Pet Codex · Deutsch](media/screenshots/de_DE.png)](media/screenshots/de_DE.png) | [![Pet Codex · Français](media/screenshots/fr_FR.png)](media/screenshots/fr_FR.png) |

| Español | Português (Brasil) |
| :---: | :---: |
| [![Pet Codex · Español](media/screenshots/es_ES.png)](media/screenshots/es_ES.png) | [![Pet Codex · Português (Brasil)](media/screenshots/pt_BR.png)](media/screenshots/pt_BR.png) |

</details>

### Windows installation

Tested with Melvor Idle 2 v0.11.9-alpha.7 on Windows x64. The panel supports 13 languages.

1. Back up your saves and exit Melvor Idle 2. Download and extract [**Melvor2Aurora-PetCodex-0.1.0-win64.zip**](https://github.com/transbot/Melvor2Aurora-PetCodex/releases/latest) into its own folder outside the game. The Aurora loader is included.
2. Double-click `install.cmd`. The installer **automatically searches your Steam libraries** for Melvor Idle 2.

   - **One installation** — Check the path and press **Enter** to confirm.
   - **Several installations** — Type the number next to the version you play (Retail or Playtest) and press **Enter**. Pressing **Enter** alone cancels.
   - **Your game isn't listed** — In your Steam Library, right-click the game and choose **Manage → Browse local files**. Copy the path to the folder containing `Melvor2.exe`. If other installations are listed, type `M` and press **Enter** first. Paste the path at the folder prompt and press **Enter**.

3. Launch the game as usual. Shortcuts are inactive on the title screen and during offline progress. If another Aurora panel is open, switching panels closes it.
4. Keep the extracted folder. To uninstall, exit the game and run `uninstall.cmd` from that folder. It also searches your Steam libraries. Confirm the same installation. Keep other Aurora modules in separate folders.

**Optional** · From Command Prompt, run `install.cmd -Target Retail` or `install.cmd -Target Playtest`. You can also drag the game folder containing `Melvor2.exe` onto `install.cmd`.

**Language and updates** · The panel follows the game language. [Aurora Localization](https://github.com/transbot/Melvor2Aurora-Localization) is optional. If a game update removes startup files, close the game and run the installer again. If it reports an unfamiliar or changed file, stop and keep the error message. Avoid overwriting game files by hand.

**[Feedback](https://github.com/transbot/Melvor2Aurora-PetCodex/issues)** · Include the game and module versions, language, steps, expected and actual results. Remove personal details before sharing a screenshot. Please do not attach your save or game files.

**Build from source** · Windows x64, .NET 10 SDK, Python 3.12 and the managed files from your own game installation. Run `python -B -m unittest discover -s tests` and `dotnet run --project tests/Logic.csproj -c Release` for offline checks. Run `.\build.ps1 -ManagedDir $ManagedDir` in PowerShell after setting `$ManagedDir` to the folder containing `GamesByMalcs.Melvor2.dll` and `GodotSharp.dll`. The single Windows ZIP is written to `artifacts/release`.

An unofficial community mod for Melvor Idle 2. Code licensed under [MIT](LICENSE). Game artwork and trademarks belong to their respective owners.

---

## 简体中文

进入角色后按 **F8**，查看哪些宠物已经获得、哪些还没收集，以及它们各自的加成。再按 **F8** 或 **Esc** 关闭。

- 可以搜宠物名、技能或加成。用空格分隔多个关键词，再按收集状态筛选。
- 选中宠物即可查看获得方式和被动加成。靠经验解锁的宠物会显示获得 100 点经验时的参考概率，实际概率取决于单次获得的经验。
- 图鉴只供查询，不能解锁宠物、修改等级或消耗资源。

### 在 Windows 上安装

已在 Windows x64 的《梅尔沃放置 2》v0.11.9-alpha.7 测试。面板支持 13 种语言。

1. 备份存档并退出游戏。把 [**Melvor2Aurora-PetCodex-0.1.0-win64.zip**](https://github.com/transbot/Melvor2Aurora-PetCodex/releases/latest) 完整解压到游戏目录外的单独文件夹。压缩包自带 Aurora 加载组件。
2. 双击 `install.cmd`。安装程序会**自动查找 Steam 游戏库**中的《梅尔沃放置 2》。

   - **只找到一份**：确认目录无误，直接按**回车**。
   - **找到多份**：输入平时玩的版本（正式版或 Playtest 测试版）前面的编号，再按**回车**。不输入编号直接回车会取消操作。
   - **没找到你玩的版本**：在 Steam 库中右键点击游戏，选择**管理 → 浏览本地文件**，复制包含 `Melvor2.exe` 的文件夹路径。若列出了其他版本，先输入 `M` 并按回车。看到输入目录的提示后，粘贴路径并按回车。

3. 照常启动游戏。在标题界面和离线结算期间，快捷键不生效。切换到另一个 Aurora 独立面板时，前一个面板会自动关闭。
4. 请保留解压目录。卸载时先退出游戏，再在该目录运行 `uninstall.cmd`。卸载程序也会自动查找游戏，请确认选中当初安装的那一份。每个 Aurora 模块都应单独解压。

**其他安装方式** · 在命令提示符中运行 `install.cmd -Target Retail` 安装到正式版，或运行 `install.cmd -Target Playtest` 安装到测试版。也可以把包含 `Melvor2.exe` 的游戏文件夹拖到 `install.cmd` 上。

**语言和更新** · 面板跟随游戏语言。[Aurora 多语言插件](https://github.com/transbot/Melvor2Aurora-Localization)可按需安装。若游戏更新后缺少启动文件，请退出游戏并重新运行安装脚本。如果脚本提示存在未知文件或文件已被修改，请保留报错信息，避免手动覆盖游戏文件。

**[反馈](https://github.com/transbot/Melvor2Aurora-PetCodex/issues)** · 请写明游戏及插件版本、语言、操作步骤、预期结果和实际结果。截图请先遮住个人信息，无需上传存档或游戏文件。

**从源码构建** · 需要 Windows x64、.NET 10 SDK、Python 3.12 和本机游戏中的托管程序集。离线检查可运行 `python -B -m unittest discover -s tests` 和 `dotnet run --project tests/Logic.csproj -c Release`。在 PowerShell 中，将 `$ManagedDir` 设为同时包含 `GamesByMalcs.Melvor2.dll` 和 `GodotSharp.dll` 的目录，再运行 `.\build.ps1 -ManagedDir $ManagedDir`。唯一的 Windows 安装包会输出到 `artifacts/release`。

本插件由《梅尔沃放置 2》社区制作，非官方出品。代码采用 [MIT 许可证](LICENSE)。游戏美术和商标归各自权利人所有。
