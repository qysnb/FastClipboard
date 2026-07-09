using System.Globalization;
using System.Windows.Data;

namespace FastClipboardNew.Converters;

public class TruncateTextConverter : IMultiValueConverter
{
    private const int MaxLines = 3;

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 2) return string.Empty;

        var content = values[0] as string ?? string.Empty;
        var isExpanded = values[1] is bool expanded && expanded;

        if (isExpanded || string.IsNullOrEmpty(content))
            return content;

        var lines = content.Split('\n');
        if (lines.Length <= MaxLines)
            return content;

        return string.Join("\n", lines.Take(MaxLines)) + "\n...";
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
