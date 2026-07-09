# FastClipboard

A lightweight Windows 10 clipboard manager with a vertically-oriented GUI, built with C# .NET 8 WPF.

## Features

- **Clipboard Blocks**: Manage multiple text snippets in numbered blocks (default 5, configurable)
- **Fast Copy**: Click a filled block to instantly copy its content to the system clipboard
- **Fast Paste**: Click an empty block to paste current clipboard content into it
- **Configurable Settings**: Always-on-top, fast operation toggles, block count, font/size/color
- **Local Persistence**: All data saved as JSON in `%AppData%\FastClipboard\`
- **Resizable Window**: Drag edges to resize, blocks adjust automatically

## Requirements

- Windows 10 1809+ (x64)
- .NET 8 Desktop Runtime

## License

Apache License 2.0
