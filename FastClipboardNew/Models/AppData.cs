using System.Text.Json.Serialization;

namespace FastClipboardNew.Models;

public class AppData
{
    [JsonPropertyName("blocks")]
    public List<BlockData> Blocks { get; set; } = new();

    [JsonPropertyName("settings")]
    public SettingsData Settings { get; set; } = new();
}

public class BlockData
{
    [JsonPropertyName("index")]
    public int Index { get; set; }

    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;
}

public class SettingsData
{
    [JsonPropertyName("isAlwaysOnTop")]
    public bool IsAlwaysOnTop { get; set; }

    [JsonPropertyName("fastCopyEnabled")]
    public bool FastCopyEnabled { get; set; } = true;

    [JsonPropertyName("fastPasteEnabled")]
    public bool FastPasteEnabled { get; set; } = true;

    [JsonPropertyName("blockCount")]
    public int BlockCount { get; set; } = 5;

    [JsonPropertyName("fontFamily")]
    public string FontFamily { get; set; } = "Consolas";

    [JsonPropertyName("fontSize")]
    public double FontSize { get; set; } = 14;

    [JsonPropertyName("fontColor")]
    public string FontColor { get; set; } = "#000000";
}
