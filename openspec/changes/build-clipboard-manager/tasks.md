## 1. Project Setup

- [x] 1.1 Create a new .NET 8 WPF project `FastClipboardNew.csproj` targeting `net8.0-windows10.0.17763.0`
- [x] 1.2 Add NuGet package `CommunityToolkit.Mvvm` (latest stable)
- [x] 1.3 Create folder structure: Models/, ViewModels/, Services/, Views/, Converters/
- [x] 1.4 Configure `App.xaml` with dark theme base style (dark background, light text, accent colors)

## 2. Models

- [x] 2.1 Create `AppData.cs` — serialization DTO with `List<BlockData>` and `SettingsData` (used for JSON read/write only)
- [x] 2.2 Create `ClipBlock.cs` — ObservableObject with `Index`, `Content`, `IsEditing`, `IsExpanded` properties, `HasContent` computed property
- [x] 2.3 Create `AppSettings.cs` — ObservableObject with `IsAlwaysOnTop`, `FastCopyEnabled`, `FastPasteEnabled`, `BlockCount`, `FontFamily`, `FontSize`, `FontColor` properties

## 3. Services

- [x] 3.1 Create `StorageService.cs` — static `Save(AppData)` with atomic write (temp file + rename), static `Load()` returning `AppData` with default fallback for missing/corrupted file, data directory auto-creation at `%AppData%\FastClipboard\`
- [x] 3.2 Create `ClipboardService.cs` — static `CopyText(string)`, `PasteText()` returns `string?`, `HasText()` returns `bool`, with try/catch for clipboard access failures
- [x] 3.3 Create `FontService.cs` — static `GetMonospaceFonts()` returns `List<string>` by filtering `System.Drawing.Text.InstalledFontCollection` for monospace families

## 4. Converters

- [x] 4.1 Create `InverseBoolConverter.cs` — `IValueConverter` that inverts boolean values (for visibility bindings)
- [x] 4.2 Create `TruncateTextConverter.cs` — `IValueConverter` that truncates text to 3 lines when `IsExpanded` is false (accepts multi-binding or parameter for the IsExpanded flag)

## 5. MainViewModel

- [x] 5.1 Create `MainViewModel.cs` — `ObservableObject` with `ObservableCollection<ClipBlock> Blocks`, `AppSettings Settings`, load/save via `StorageService`
- [x] 5.2 Implement `HandleBlockClick(ClipBlock)` — decision logic for fast copy/paste/edit based on block content and settings flags
- [x] 5.3 Implement block management commands: AddBlock, DeleteBlock, MoveBlockUp, MoveBlockDown (RelayCommand)
- [x] 5.4 Implement `OnEditEnd(ClipBlock)` — save on focus lost, revert on Escape cancellation
- [x] 5.5 Implement block count sync — when `Settings.BlockCount` changes, add/remove trailing blocks with confirmation for non-empty removal

## 6. SettingsViewModel

- [x] 6.1 Create `SettingsViewModel.cs` — `ObservableObject` referencing the same `AppSettings` instance as MainViewModel, expose `FontFamilies` list from `FontService`
- [x] 6.2 Implement `ResetDefaultsCommand` — reset all settings to initial values
- [x] 6.3 Implement settings change auto-persist — any property change triggers `StorageService.Save()`

## 7. MainWindow Layout

- [x] 7.1 Design `MainWindow.xaml` — custom window chrome (no OS title bar), title text "FastClipboard" + gear icon button in custom title bar area
- [x] 7.2 Implement block list using `ItemsControl` with `ScrollViewer`, bound to `Blocks` collection with DataTemplate for each block
- [x] 7.3 Design block DataTemplate — header row (block index label + delete/up/down buttons), content preview area (3-line truncated or full expanded), edit TextBox (shown when IsEditing)
- [x] 7.4 Add bottom "+" button below the ScrollViewer
- [x] 7.5 Apply resizable window: min 180x200, default 280x500, ResizeMode=CanResizeWithGrip, WindowChrome for borderless behavior

## 8. SettingsPanel Layout

- [x] 8.1 Create `SettingsPanel.xaml` UserControl — slide-in panel from right, semi-transparent overlay, close button
- [x] 8.2 Add always-on-top toggle
- [x] 8.3 Add fast copy / fast paste toggles
- [x] 8.4 Add block count control with numeric display and -/+ buttons
- [x] 8.5 Add font family dropdown (monospace only), font size numeric control, font color picker
- [x] 8.6 Add "Restore Defaults" button and close button at bottom

## 9. App Integration

- [x] 9.1 Implement `App.xaml.cs` startup — call `StorageService.Load()`, create ViewModels, assign to MainWindow DataContext, show window
- [x] 9.2 Bind `AlwaysOnTop` setting to `Window.Topmost` property in `MainWindow.xaml.cs` (two-way)
- [x] 9.3 Bind font settings (Family, Size, Color) to block text style via dynamic resource or DataTemplate binding
- [x] 9.4 Wire settings panel open/close to gear icon click and close button, with slide animation (WPF Storyboard)

## 10. Polish and Verification

- [x] 10.1 Verify all spec scenarios from clipboard-blocks spec (expand/collapse, add/delete/reorder, edit mode, scroll)
- [x] 10.2 Verify all spec scenarios from fast-operations spec (copy, paste, toggles, non-text handling)
- [x] 10.3 Verify all spec scenarios from settings-panel spec (panel open/close, all controls, real-time preview, reset)
- [x] 10.4 Verify all spec scenarios from data-persistence spec (save/load, default creation, corrupted file recovery, atomic write)
- [x] 10.5 Manual smoke test: fresh install, block add/delete/reorder, copy/paste flows, resize, scroll, settings changes persist across restart
