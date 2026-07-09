## Context

FastClipboardNew is a greenfield Windows 10 desktop application built with C# .NET 8 WPF. No existing codebase — the repo contains only OpenSpec scaffolding. The app provides a vertically-oriented clipboard manager with configurable text blocks, fast copy/paste operations, and JSON-based local persistence.

**Constraints:**
- Must run on Windows 10+ without external runtime dependencies
- Single .csproj project (no multi-project solution)
- MVVM architecture using CommunityToolkit.Mvvm for source generation
- No unit test suite (pure UI application with minimal business logic)

## Goals / Non-Goals

**Goals:**
- WPF desktop app with resizable window (default 280x500, min 180x200)
- Clipboard blocks showing 3-line truncated preview, click to expand
- Fast copy (click filled block → copy to system clipboard)
- Fast paste (click empty block → paste from system clipboard)
- Independent toggles for fast copy/paste; when off, click enters edit mode
- Edit mode: auto-save on LostFocus, Escape to cancel
- Per-block operation buttons: delete, move up, move down
- Settings panel sliding in from right side (gear icon trigger)
- Settings: always-on-top, fast operation toggles, block count (+/-), font family/size/color
- JSON persistence at `%AppData%\FastClipboard\data.json` (atomic write)
- Default font: Consolas 14pt

**Non-Goals:**
- Clipboard history tracking (only manual snapshot via fast paste)
- Keyboard shortcuts (no global hotkeys in v1)
- Drag-and-drop block reordering
- Multiple profiles or cloud sync
- Rich text or image support — plain text only
- System tray minimization

## Decisions

### 1. MVVM with CommunityToolkit.Mvvm
**Choice:** Use CommunityToolkit.Mvvm source generators for `[ObservableProperty]` and `[RelayCommand]`.

**Rationale:** Eliminates INotifyPropertyChanged boilerplate. Single NuGet dependency. Standard WPF practice. Alternative code-behind approach would tightly couple UI to logic, making settings reactivity harder.

### 2. Single-window architecture with embedded settings panel
**Choice:** Settings panel is a UserControl embedded in the main window, not a separate window.

**Rationale:** Avoids window management complexity. The side-panel approach (slide from right) keeps the main block list visible while adjusting settings. Real-time preview of font changes requires the main view to stay rendered anyway.

### 3. JSON flat-file persistence
**Choice:** Single `data.json` file with blocks array + settings object.

**Rationale:** SQLite is overkill for ~5-20 text blocks. JSON is human-readable, debuggable, and the atomic write pattern (write to temp → rename) prevents corruption. Combined file reduces IO compared to separate block/settings files.

### 4. Text-only clipboard operations
**Choice:** Read/write only `TextDataFormat.Text` via `System.Windows.Clipboard`.

**Rationale:** The app is a text snippet manager. Images, files, or RTF would require a different UI paradigm (thumbnails, preview) that's out of scope.

### 5. Block expansion via IsExpanded flag
**Choice:** Each ClipBlock has an `IsExpanded` boolean. True = show full content (block auto-sizes). False = show truncated 3-line preview.

**Rationale:** Simple toggle pattern. WPF layout naturally reflows when Height changes from Auto to constrained. No custom measuring needed.

### 6. Font list filtered to monospace
**Choice:** Use `System.Drawing.Text.InstalledFontCollection` and filter to monospace families.

**Rationale:** Most clipboard content is code/log snippets where alignment matters. Restricting to monospace prevents layout confusion, but the user explicitly requested free/open-source monospace fonts.

### 7. Save on LostFocus trigger
**Choice:** Hook the TextBox `LostFocus` event in each block.

**Rationale:** Real-time save (keystroke-level) would cause excessive disk IO for no benefit. The user's requirement is "focus leaves → save". Debounced save adds complexity with no clear advantage for small text blocks. Manual save button adds unnecessary clicks.

## Architecture

```
FastClipboardNew.csproj
├── Models/
│   ├── ClipBlock.cs          (ObservableObject: Index, Content, IsEditing, IsExpanded)
│   └── AppSettings.cs        (ObservableObject: all setting properties)
├── ViewModels/
│   ├── MainViewModel.cs      (ObservableCollection<ClipBlock>, commands, clipboard logic)
│   └── SettingsViewModel.cs  (AppSettings instance, font list, apply/reset commands)
├── Services/
│   ├── ClipboardService.cs   (static: Copy(), PasteText(), static: HasText())
│   ├── StorageService.cs     (static: Save(AppData), Load() -> AppData)
│   └── FontService.cs        (static: GetMonospaceFonts() -> List<string>)
├── Views/
│   ├── MainWindow.xaml       (main window layout)
│   ├── MainWindow.xaml.cs    (minimal code-behind: window resize, chrome)
│   ├── SettingsPanel.xaml    (settings UserControl)
│   └── SettingsPanel.xaml.cs
├── Converters/
│   ├── BoolToVisibilityConverter.cs
│   └── StringToTruncatedConverter.cs (truncates to 3 lines)
├── Models/
│   └── AppData.cs            (serialization DTO: Blocks + Settings)
└── App.xaml / App.xaml.cs    (entry point, load data on startup)
```

### Data Flow

```
App.xaml.cs (startup)
  └─> StorageService.Load()
        └─> AppData (blocks[], settings)
              └─> MainViewModel (blocks, settings)
                    └─> SettingsViewModel (settings ref)

User clicks block:
  └─> MainViewModel.HandleBlockClick(ClipBlock)
        ├─ fastCopy ON + hasContent → ClipboardService.Copy(text)
        ├─ fastPaste ON + !hasContent → ClipboardService.Paste() → block.Content = text
        └─ otherwise → block.IsEditing = true

Block editing ends (LostFocus):
  └─> MainViewModel.OnEditEnd(ClipBlock)
        └─> StorageService.Save(appData)

Settings changed:
  └─> SettingsViewModel (property change)
        └─> StorageService.Save(appData)
        └─> MainViewModel reflects via data binding
```

## Risks / Trade-offs

- **System.Clipboard reliability**: Some Windows clipboard APIs can fail silently when clipboard is locked by another process. Mitigation: wrap all clipboard calls in try/catch, fail silently.
- **Font filtering may miss some monospace fonts**: InstalledFontCollection doesn't directly expose "is monospace" — we check `LogFont.lfPitchAndFamily`. Mitigation: provide a manual font name input fallback.
- **Data loss on crash**: LostFocus save means unsaved edits are lost if app crashes during editing. Mitigation: this is acceptable — blocks contain short snippets, and the default save behavior matches the user's spec.
- **No undo/redo**: Edit mode has no edit history. Mitigation: Escape-to-cancel provides a basic "revert to saved" escape hatch.
- **Atomic file write preserves old data on failure**: If rename fails, the temp file is left behind. Mitigation: clean up .tmp files on next launch if detected.

## Open Questions

<!-- No open questions — all design decisions resolved during brainstorming -->
