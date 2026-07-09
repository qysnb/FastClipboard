using System.Drawing.Text;

namespace FastClipboardNew.Services;

public static class FontService
{
    private static readonly HashSet<string> KnownMonospaceFonts = new(StringComparer.OrdinalIgnoreCase)
    {
        "Consolas", "Cascadia Code", "Cascadia Mono", "Courier New",
        "Fira Code", "JetBrains Mono", "Source Code Pro", "Hack",
        "DejaVu Sans Mono", "Liberation Mono", "Ubuntu Mono",
        "Fira Mono", "Inconsolata", "Lucida Console", "Menlo",
        "Monaco", "Droid Sans Mono", "Noto Mono"
    };

    public static List<string> GetMonospaceFonts()
    {
        var result = new List<string>();

        try
        {
            using var fonts = new InstalledFontCollection();
            foreach (var family in fonts.Families)
            {
                var name = family.Name;
                if (KnownMonospaceFonts.Contains(name))
                {
                    result.Add(name);
                }
            }
        }
        catch
        {
            // Fallback: return commonly available monospace fonts
        }

        if (result.Count == 0)
        {
            result.Add("Consolas");
            result.Add("Courier New");
        }

        result.Sort();
        return result;
    }
}
