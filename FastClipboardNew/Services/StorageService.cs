using System.IO;
using System.Text.Json;
using FastClipboardNew.Models;

namespace FastClipboardNew.Services;

public static class StorageService
{
    private static readonly string DataDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "FastClipboard");

    private static readonly string DataFile = Path.Combine(DataDir, "data.json");
    private static readonly string TempFile = Path.Combine(DataDir, "data.tmp");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public static AppData Load()
    {
        try
        {
            if (!File.Exists(DataFile))
            {
                var defaults = CreateDefaults();
                Save(defaults);
                return defaults;
            }

            var json = File.ReadAllText(DataFile);
            var data = JsonSerializer.Deserialize<AppData>(json);
            return data ?? CreateDefaults();
        }
        catch
        {
            var defaults = CreateDefaults();
            Save(defaults);
            return defaults;
        }
    }

    public static void Save(AppData data)
    {
        Directory.CreateDirectory(DataDir);

        var json = JsonSerializer.Serialize(data, JsonOptions);
        File.WriteAllText(TempFile, json);
        File.Move(TempFile, DataFile, overwrite: true);

        if (File.Exists(TempFile))
            File.Delete(TempFile);
    }

    private static AppData CreateDefaults()
    {
        var data = new AppData
        {
            Blocks = new List<BlockData>(),
            Settings = new SettingsData()
        };

        for (int i = 0; i < 5; i++)
        {
            data.Blocks.Add(new BlockData { Index = i, Content = string.Empty });
        }

        return data;
    }
}
