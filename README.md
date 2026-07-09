# FastClipboard 快速剪贴板

一个轻量级的 Windows 10 剪贴板管理器，基于 C# .NET 8 WPF 构建，界面简洁，操作高效。

## 功能特性

- **剪贴块管理**：支持多个可编号的文本块，默认 5 个，可在设置中实时增减，支持上移/下移排序
- **快速复制**：点击有内容的剪贴块，一键将文本复制到系统剪贴板
- **快速黏贴**：点击空的剪贴块，自动将系统剪贴板内容填入该块
- **编辑模式**：关闭快速操作后点击进入编辑，焦点离开自动保存，Esc 取消修改
- **设置面板**：侧边滑出式面板，支持始终置顶、快速操作开关、块数量、字体/字号/颜色等配置，实时生效
- **本地持久化**：所有数据以 JSON 格式保存在 `%AppData%\FastClipboard\data.json`
- **窗口可调**：拖动边缘自由调整窗口大小，滚轮平滑滚动内容
- **一键编辑**：每个剪贴块自带编辑按钮，直接进入编辑模式

## 系统要求

- Windows 10 1809 及以上版本（x64）
- .NET 8 Desktop Runtime

## 安装使用

1. 从 [Releases](https://github.com/qysnb/FastClipboard/releases) 下载最新版本 `FastClipboard-vX.X.zip`
2. 解压到任意目录
3. 运行 `FastClipboardNew.exe` 即可

## 开发

```bash
# 克隆仓库
git clone https://github.com/qysnb/FastClipboard.git

# 构建项目
dotnet build FastClipboardNew\FastClipboardNew.csproj

# 发布（框架依赖）
dotnet publish FastClipboardNew\FastClipboardNew.csproj -c Release -r win-x64
```

## 技术栈

- **框架**: .NET 8 + WPF
- **架构**: MVVM（CommunityToolkit.Mvvm）
- **持久化**: JSON 文件（原子写入）
- **剪贴板**: 支持 UnicodeText + Text 双格式，兼容 Win+V 剪贴板历史

## 开源协议

Apache License 2.0
