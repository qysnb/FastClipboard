## Why

Windows 内置剪贴板历史功能不支持自定义文本框、无法快速分类保存常用文本片段。FastClipboardNew 提供一个高窄矩形、始终可置顶的剪贴板管理器，用户可将文本片段分块保存，通过点击即可快速复制/粘贴，大幅提升频繁文本操作场景的效率。

## What Changes

- 创建完整的 Windows 10 WPF 桌面应用程序
- 实现可增删改、可排序的剪贴块列表（默认 5 个，数量可在设置中实时调整）
- 实现快速复制（点击有内容块 → 复制到系统剪贴板）和快速粘贴（点击空块 → 从系统剪贴板粘贴）
- 实现编辑模式：关闭快速操作时，点击块进入编辑，焦点离开时自动保存
- 实现设置面板（侧边滑出）：始终置顶、快速操作开关、块数量、字体/字号/颜色
- 实现本地 JSON 持久化：`%AppData%\FastClipboard\data.json`

## Capabilities

### New Capabilities

- `clipboard-blocks`: 剪贴块列表管理 — 增删改排序，内容展开/截断，显示3行截断 + 点击展开
- `fast-operations`: 快速复制/粘贴 — 配置驱动的点击行为切换，系统剪贴板读写
- `settings-panel`: 设置面板 — 侧边滑出面板，实时生效的字体/颜色/置顶/数量配置
- `data-persistence`: 本地持久化 — JSON 文件读写，blocks + settings 合并存储

### Modified Capabilities

<!-- 无现有能力变更，此为全新项目 -->

## Impact

- 新增 .NET 8 WPF 项目（单一 .csproj）
- NuGet 依赖：`CommunityToolkit.Mvvm`（MVVM 源代码生成器）
- 文件系统：在 `%AppData%\FastClipboard\` 下创建 JSON 数据文件
- 系统剪贴板：通过 `System.Windows.Clipboard` 读写
