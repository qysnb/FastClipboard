using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FastClipboardNew.Models;
using FastClipboardNew.Services;

namespace FastClipboardNew.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public ObservableCollection<ClipBlock> Blocks { get; } = new();

    [ObservableProperty]
    private AppSettings _settings = new();

    [ObservableProperty]
    private bool _isSettingsOpen;

    [ObservableProperty]
    private string _previousEditContent = string.Empty;

    private ClipBlock? _editingBlock;

    public MainViewModel()
    {
        LoadData();
    }

    public SettingsViewModel CreateSettingsViewModel()
    {
        var svm = new SettingsViewModel(Settings, this);
        svm.PropertyChanged += (_, _) => SaveData();
        return svm;
    }

    private void LoadData()
    {
        var data = StorageService.Load();

        Settings.IsAlwaysOnTop = data.Settings.IsAlwaysOnTop;
        Settings.FastCopyEnabled = data.Settings.FastCopyEnabled;
        Settings.FastPasteEnabled = data.Settings.FastPasteEnabled;
        Settings.BlockCount = data.Settings.BlockCount;
        Settings.FontFamily = data.Settings.FontFamily;
        Settings.FontSize = data.Settings.FontSize;
        Settings.FontColor = data.Settings.FontColor;

        Blocks.Clear();
        foreach (var bd in data.Blocks.OrderBy(b => b.Index))
        {
            Blocks.Add(new ClipBlock
            {
                Index = bd.Index,
                Content = bd.Content
            });
        }
    }

    private void SaveData()
    {
        var data = new AppData
        {
            Settings = new SettingsData
            {
                IsAlwaysOnTop = Settings.IsAlwaysOnTop,
                FastCopyEnabled = Settings.FastCopyEnabled,
                FastPasteEnabled = Settings.FastPasteEnabled,
                BlockCount = Settings.BlockCount,
                FontFamily = Settings.FontFamily,
                FontSize = Settings.FontSize,
                FontColor = Settings.FontColor
            },
            Blocks = Blocks.Select((b, i) => new BlockData
            {
                Index = i,
                Content = b.Content
            }).ToList()
        };

        StorageService.Save(data);
    }

    [RelayCommand]
    private void EditBlock(ClipBlock block)
    {
        EnterEditMode(block);
    }

    [RelayCommand]
    private void HandleBlockClick(ClipBlock block)
    {
        if (block.IsEditing) return;

        if (block.HasContent)
        {
            if (Settings.FastCopyEnabled)
            {
                ClipboardService.CopyText(block.Content);
            }
            else
            {
                EnterEditMode(block);
                return;
            }
        }
        else
        {
            if (Settings.FastPasteEnabled)
            {
                var text = ClipboardService.PasteText();
                if (!string.IsNullOrEmpty(text))
                {
                    block.Content = text;
                    SaveData();
                }
            }
            else
            {
                EnterEditMode(block);
                return;
            }
        }

        block.IsExpanded = !block.IsExpanded;
    }

    public void EnterEditMode(ClipBlock block)
    {
        _editingBlock = block;
        PreviousEditContent = block.Content;
        block.IsEditing = true;
    }

    [RelayCommand]
    private void EndEdit(ClipBlock block)
    {
        if (block == null || !block.IsEditing) return;

        block.IsEditing = false;
        _editingBlock = null;
        SaveData();
    }

    [RelayCommand]
    private void CancelEdit(ClipBlock block)
    {
        if (block == null || !block.IsEditing) return;

        block.Content = PreviousEditContent;
        block.IsEditing = false;
        _editingBlock = null;
    }

    [RelayCommand]
    private void AddBlock()
    {
        var block = new ClipBlock { Index = Blocks.Count, Content = string.Empty };
        Blocks.Add(block);
        Settings.BlockCount = Blocks.Count;
        SaveData();
    }

    [RelayCommand]
    private void DeleteBlock(ClipBlock block)
    {
        if (block == null || Blocks.Count <= 1) return;

        var index = Blocks.IndexOf(block);
        Blocks.RemoveAt(index);

        for (int i = index; i < Blocks.Count; i++)
        {
            Blocks[i].Index = i;
        }

        Settings.BlockCount = Blocks.Count;
        SaveData();
    }

    [RelayCommand]
    private void MoveBlockUp(ClipBlock block)
    {
        if (block == null) return;

        var index = Blocks.IndexOf(block);
        if (index <= 0) return;

        Blocks.Move(index, index - 1);
        Blocks[index].Index = index;
        Blocks[index - 1].Index = index - 1;
    }

    [RelayCommand]
    private void MoveBlockDown(ClipBlock block)
    {
        if (block == null) return;

        var index = Blocks.IndexOf(block);
        if (index >= Blocks.Count - 1) return;

        Blocks.Move(index, index + 1);
        Blocks[index].Index = index;
        Blocks[index + 1].Index = index + 1;
    }

    public void SyncBlockCount()
    {
        var target = Settings.BlockCount;
        while (Blocks.Count > target)
        {
            var last = Blocks[^1];
            if (!string.IsNullOrEmpty(last.Content))
            {
                break;
            }
            Blocks.RemoveAt(Blocks.Count - 1);
        }

        while (Blocks.Count < target)
        {
            Blocks.Add(new ClipBlock { Index = Blocks.Count, Content = string.Empty });
        }
    }
}
