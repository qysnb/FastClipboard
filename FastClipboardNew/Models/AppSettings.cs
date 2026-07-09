using CommunityToolkit.Mvvm.ComponentModel;

namespace FastClipboardNew.Models;

public partial class AppSettings : ObservableObject
{
    [ObservableProperty]
    private bool _isAlwaysOnTop;

    [ObservableProperty]
    private bool _fastCopyEnabled = true;

    [ObservableProperty]
    private bool _fastPasteEnabled = true;

    [ObservableProperty]
    private int _blockCount = 5;

    [ObservableProperty]
    private string _fontFamily = "Consolas";

    [ObservableProperty]
    private double _fontSize = 14;

    [ObservableProperty]
    private string _fontColor = "#000000";
}
