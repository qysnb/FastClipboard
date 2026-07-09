using System.Windows;

namespace FastClipboardNew.Services;

public static class ClipboardService
{
    public static void CopyText(string text)
    {
        if (string.IsNullOrEmpty(text)) return;

        try
        {
            Clipboard.SetText(text, TextDataFormat.Text);
        }
        catch
        {
            // Clipboard access may fail if locked by another process
        }
    }

    public static string? PasteText()
    {
        try
        {
            if (!Clipboard.ContainsText(TextDataFormat.Text))
                return null;

            return Clipboard.GetText(TextDataFormat.Text);
        }
        catch
        {
            return null;
        }
    }

    public static bool HasText()
    {
        try
        {
            return Clipboard.ContainsText(TextDataFormat.Text);
        }
        catch
        {
            return false;
        }
    }
}
