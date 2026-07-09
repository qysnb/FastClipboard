using System.Windows;

namespace FastClipboardNew.Services;

public static class ClipboardService
{
    public static void CopyText(string text)
    {
        if (string.IsNullOrEmpty(text)) return;

        try
        {
            var dataObj = new DataObject();
            dataObj.SetText(text, TextDataFormat.UnicodeText);
            dataObj.SetText(text, TextDataFormat.Text);
            Clipboard.SetDataObject(dataObj, copy: true);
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
            var dataObj = Clipboard.GetDataObject();
            if (dataObj == null) return null;

            if (dataObj.GetDataPresent(DataFormats.UnicodeText))
                return (string?)dataObj.GetData(DataFormats.UnicodeText);

            if (dataObj.GetDataPresent(DataFormats.Text))
                return (string?)dataObj.GetData(DataFormats.Text);

            return null;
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
            return Clipboard.ContainsText(TextDataFormat.UnicodeText)
                || Clipboard.ContainsText(TextDataFormat.Text);
        }
        catch
        {
            return false;
        }
    }
}
