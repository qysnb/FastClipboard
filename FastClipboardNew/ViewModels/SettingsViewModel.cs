using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FastClipboardNew.Models;
using FastClipboardNew.Services;

namespace FastClipboardNew.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly MainViewModel _mainVm;

    [ObservableProperty]
    private AppSettings _settings;

    public ObservableCollection<string> FontFamilies { get; } = new();

    public SettingsViewModel(AppSettings settings, MainViewModel mainVm)
    {
        _settings = settings;
        _mainVm = mainVm;

        var fonts = FontService.GetMonospaceFonts();
        foreach (var f in fonts)
            FontFamilies.Add(f);
    }

    [RelayCommand]
    private void IncreaseBlockCount()
    {
        Settings.BlockCount++;
        _mainVm.SyncBlockCount();
    }

    [RelayCommand]
    private void DecreaseBlockCount()
    {
        if (Settings.BlockCount <= 1) return;
        Settings.BlockCount--;
        _mainVm.SyncBlockCount();
    }

    [RelayCommand]
    private void ResetDefaults()
    {
        Settings.IsAlwaysOnTop = false;
        Settings.FastCopyEnabled = true;
        Settings.FastPasteEnabled = true;
        Settings.FontFamily = "Consolas";
        Settings.FontSize = 14;
        Settings.FontColor = "#D4D4DC";

        var oldCount = Settings.BlockCount;
        Settings.BlockCount = 5;

        if (oldCount != 5)
            OnPropertyChanged(nameof(Settings));
    }
}
