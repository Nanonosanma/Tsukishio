# 月汐 · Tsukishio

**为 Galgame 和视觉小说收藏设计的 [Playnite](https://github.com/JosefNemec/Playnite) 桌面主题，针对 4K 屏幕优化。** 在详情页看大幅背景和作品介绍，在网格中按封面选游戏。接入 VNDB Nexus 后，还可以翻阅角色图鉴、查看声优，或把喜欢的角色放到背景上。

*A desktop theme for visual novel libraries, with a 4K layout, keyboard navigation and optional VNDB integration.*

**下载：** 打开本仓库的 **Releases → Assets**。第一次使用建议同时下载 `.pthm` 和 `.pext`；只想换外观，安装 `.pthm` 即可。

![月汐详情视图：左侧为游戏列表，右侧以月夜灯塔为背景，显示封面、游玩状态与作品资料](docs/screenshots/details.png)

<details>
<summary>展开查看网格视图 · 封面墙与右侧作品资料</summary>

![月汐网格视图：等比封面墙与当前作品的故事简介、开发商、发行日期和游玩信息](docs/screenshots/grid.png)

</details>

<details>
<summary>展开查看背景右上角的封面与轮播设置</summary>

![详情页右上角面板：背景不透明度、主封面、侧栏封面和画廊轮播间隔](docs/screenshots/slideshow.png)

</details>

三张预览均由 Playnite 控件渲染，使用虚构作品和示例插画。安装主题不会向你的游戏库添加这些作品。

## 安装

适用于 **Windows · Playnite 桌面模式**，界面以简体中文为主。不适用于全屏模式。主题和配套扩展独立更新，不要求版本号一致。

| 你想使用的功能 | 需要安装 |
| --- | --- |
| 详情与网格视图、等比封面、背景不透明度、临时调整主封面和侧栏封面 | `Tsukishio-2.3.0.pthm` |
| 分别记住两种封面大小、一键还原、按字母连续跳转 | 主题 + `TsukishioCast-1.3.0.pext` |
| 浏览「VNDB 详情」 | 主题 + [VNDB Nexus](https://github.com/darklinkpower/PlayniteExtensionsCollection#metadata) |
| 游戏画廊、背景轮播、角色图鉴、立绘、角色与声优的本地别名 | 主题 + Tsukishio Cast + VNDB Nexus |

1. 启动目标 Playnite 的**桌面模式**，把下载的 `.pthm` 和按需选择的 `.pext` 逐个拖进主窗口，按提示安装并重启。**不要解压安装包**，也不要把 GitHub 自动生成的 `Source code` 压缩包当成安装包。
2. 在 **主菜单 → 设置 → 外观 → 常规 → 主题** 中选择 **月汐 · Tsukishio**，保存并按提示重启。需要快捷键时，确认「月汐 · 角色图鉴 / Tsukishio Cast」已启用。
3. 需要 VNDB 功能时，在 **附加组件** 中搜索并安装 **VNDB Nexus**，启用其作品详情控件。给游戏关联正确的 VNDB 作品链接，再用 Nexus 获取或刷新资料。

便携版安装步骤相同。若同时使用多份 Playnite，请把安装包拖到你要更新的那一份。从旧版升级时，请同时更新主题和 Cast，才能使用背景轮播。原有的封面大小、立绘和姓名偏好会保留。

## 浏览游戏库

### 从大图进入阅读模式

在详情页点击「作品概览」「VNDB 详情」或「角色图鉴」，大背景会收起，所选内容直接显示在顶部。点「↑ 返回封面」或换一款游戏即可恢复大图。没有 VNDB Nexus 也可以使用「作品概览」。

### 调整封面与背景

把鼠标移到**详情页背景右上角**，可看到平时隐藏的控制面板。勾选「纯图」可以临时隐藏封面和文字，再次移到右上角即可取消。

- **封面大小**：50%～160%，每档 5%。100% 指主题根据窗口算出的默认尺寸，不是图片原始像素。125% 会把宽和高各放大 25%，不改变比例。安装 Cast 后，所有游戏共用此设置，重启后保留。
- **背景不透明度**：0%～100%，默认 100%。拖动仅临时生效，和封面大小的保存方式不同。
- **侧栏封面**：在同一个面板拖动「侧栏封面」，无需移到游戏列表。50%～160%，每档 5%，100% 对应 58 × 70 的布局框。Cast 会分别记住侧栏和主封面的大小。
- **网格封面**：横版、方形和竖版均等比居中，选中框和悬停层贴合实际封面。图片之外不填底色；缺少封面时仍可显示作品名。
- 完成状态、游玩时间和安装大小取自 Playnite，受游戏资料和字段可见性设置影响。

### 让画廊截图在背景上轮播

在详情视图中，将鼠标移到大图右上角，在「背景轮播」一行勾选「启用」。拖动滑块选择每张图的显示时间（3～60 秒，默认 10 秒）。轮播默认关闭。开关和间隔由 Cast 自动保存，所有游戏共用。

- 从当前作品的第一张可用截图开始，按画廊顺序循环。图片等比完整显示，沿用背景不透明度和「纯图」。取消勾选即恢复原背景，不修改游戏库中的图片。
- 轮播只读 VNDB Nexus 的本地大图缓存，并遵循其截图分级设置，不会把缩略图放大。没有可用截图时保留原背景，只有一张时静态显示。若预期有图，请用 Nexus 刷新该作的资料，再切回该作。
- 角色立绘优先显示；退出立绘、从阅读模式回到封面或恢复最小化的窗口后，轮播会重新开始。

### 按字母连续选游戏

在**详情视图**中，单按 <kbd>A</kbd>～<kbd>Z</kbd> 选中游戏。侧栏滚动、分组展开和详情页会一起更新，不会启动游戏。

例如，当前筛选结果里有两款 SMEE 作品和一款 Studio X 作品。按开发商分组后，依次按 <kbd>S</kbd>：

| 第 1 次 | 第 2 次 | 第 3 次 | 第 4 次 |
| --- | --- | --- | --- |
| SMEE · 第 1 款 | SMEE · 第 2 款 | Studio X · 第 1 款 | 回到 SMEE · 第 1 款 |

- **按开发商分组**：按列表顺序遍历所有匹配组，跳过其他首字母。**不分组**：按游戏显示名首字母循环。其他分组方式不接管。
- 每次松开再按，无需快速双击。换字母、手动切换游戏、筛选或排序刷新后，从头匹配。只匹配拉丁字母，不自动转换拼音或假名。
- 在搜索框、文本框或下拉框中输入时不触发，也不接管组合键。没有反应时，先单击一下游戏列表。

## VNDB 与角色

「VNDB 详情」由 Nexus 提供；「角色图鉴」由 Cast 读取 Nexus 已加载的资料生成。月汐不实时抓取 VNDB 网页，也不单独保存网页副本。数据获取、刷新和图片缓存由 Nexus 管理。

- **游戏画廊**：有截图时从月汐的「游戏画廊」打开。滚轮向上看上一张、向下看下一张，也可用 ← / →。点击弹窗外的暗色区域、按 Esc 或点右上角关闭。若 Nexus 版本不兼容，可能回退到它原来的窗口。
- **角色图鉴**：详情页和网格侧栏都可使用，每页最多六人。默认隐藏带剧透标记的内容；没有标记的剧透仍可能出现。
- **姓名偏好**：默认选择「日文原名」，优先显示角色和声优的原文名。可切换中文名、罗马音或英文名。中文和英文主要依赖本地别名，罗马音取自 VNDB 常用名，并非自动翻译或转写。缺少译名时可选中角色，点击「编辑本地名称」。
- **角色立绘**：在详情页勾选「角色立绘」，点击头像切换人物。无自定义图片时会尝试使用 Nexus 已缓存、标为 Safe / Tame 的角色图，可能只有头像。安装包不含游戏立绘。

<details>
<summary>如何添加透明 PNG、备份偏好和别名？</summary>

找到 Playnite 的用户数据目录：安装版通常为 `%APPDATA%\Playnite`，便携版通常为程序所在目录。打开其下的：

```text
ExtensionsData\9c712633-8cfd-4a26-9aed-2b50c1fbc117\
├── Portraits\       自定义立绘，可自行创建目录
├── display.txt      姓名模式、立绘开关、两种封面大小、轮播开关及间隔
└── names.tsv        角色与声优的本地别名
```

将图片放进 `Portraits`。优先按角色编号命名，例如 `c12345.png`；也可以使用角色图编号，例如 `ch97196.png`。切到另一款游戏再切回来即可检查效果。偏好和别名文件在保存相应设置后生成。

</details>

## 常见问题

**没有角色图鉴或立绘开关？** 先确认「VNDB 详情」能显示正确的作品，再检查 Cast 已启用、Nexus 已加载角色资料。只有主题时不会显示这些控件。立绘开关仅在详情视图提供。

**怎样修改背景的默认不透明度？** 如果你从源码打包，可在 [theme/Constants.xaml](theme/Constants.xaml) 中将 `TideArtOpacity` 的值从 `1.00` 改成所需比例（例如 `0.85` 代表 85%），再按下方步骤仅打包主题。

**没有封面滑块？** 检查当前游戏是否有封面、Playnite 是否允许显示封面，并退出「纯图」。详情区域过窄时主题会隐藏大封面，试试扩大窗口或缩窄侧栏。

**任务栏还是旧图标？** 月汐会为运行中的桌面主窗口提供与左上角同色的图标，不修改程序或 Windows 固定快捷方式。若固定项仍是原图标，可将快捷方式的图标指向 [applogo.ico](theme/Images/applogo.ico)。

**如何恢复默认外观？** 在外观设置中切回默认桌面主题，按需停用 Cast 并重启。若无法正常启动，可运行 Playnite 安装目录下的 `Safe Mode.bat`，用[安全模式](https://api.playnite.link/docs/manual/gettingStarted/helpAndTroubleshooting/faq.html#what-is-safe-mode)打开。

## 从源码构建

在 Windows 上使用 PowerShell，从仓库根目录执行。将 `$playnite` 指向完整的 Playnite 程序目录（含 `Playnite.SDK.dll`、`Toolbox.exe` 和 `Localization` 等资源），不要只拷贝 SDK 和打包工具。只修改主题时，可跳过扩展编译和最后一条打包命令。

```powershell
$playnite = 'D:\Playnite'
$root = (Get-Location).Path
$dist = New-Item -ItemType Directory -Path (Join-Path $root 'dist') -Force
& .\extension\build.ps1 -PlaynitePath $playnite
& "$playnite\Toolbox.exe" pack "$root\theme" $dist.FullName
& "$playnite\Toolbox.exe" pack "$root\extension\addon" $dist.FullName
```

- [theme](theme/)：XAML 视图、样式、图片和主题清单，桌面主题 API `2.10.0`。
- [extension](extension/)：C# 扩展，使用 .NET Framework 的 `csc.exe` 和 WPF。编译后 `extension/addon/` 中应有 `extension.yaml` 和 `TsukishioCast.dll`。安装包输出到 `dist/`，自动文件名可能包含组件 ID。
- 验证环境为 Playnite `10.67`、SDK `6.20.0`、VNDB Nexus `1.14`，包括 3840 × 2160 渲染和无 Nexus 的导航测试。这是验证记录，不是最低版本声明。

## 反馈与致谢

提交 Issue 时，请附 Playnite、主题和扩展版本，说明分辨率、Windows 缩放比例、视图、分组方式及复现步骤。截图请先遮盖个人路径和不想公开的游戏信息。

主题部分文件及重新配色的菜单和窗口图标基于 [Playnite 默认桌面主题](https://github.com/JosefNemec/Playnite)，保留了[上游 MIT 许可与署名](theme/LICENSE.txt)。感谢 darklinkpower 的 [VNDB Nexus](https://github.com/darklinkpower/PlayniteExtensionsCollection#metadata) 提供作品资料，以及 [Stardust](https://github.com/darklinkpower/Stardust) 带来的设计启发。VNDB Nexus 是独立的第三方扩展，不包含在月汐安装包中。
