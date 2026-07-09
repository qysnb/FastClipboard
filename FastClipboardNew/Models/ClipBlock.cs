using CommunityToolkit.Mvvm.ComponentModel;

namespace FastClipboardNew.Models;

public partial class ClipBlock : ObservableObject
{
    [ObservableProperty]
    private int _index;

    [ObservableProperty]
    private string _content = string.Empty;

    [ObservableProperty]
    private bool _isEditing;

    [ObservableProperty]
    private bool _isExpanded;

    public bool HasContent => !string.IsNullOrEmpty(Content);
}
