using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace FastClipboardNew.Converters;

public class InverseBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var b = value is bool boolVal && boolVal;
        if (targetType == typeof(Visibility))
            return b ? Visibility.Collapsed : Visibility.Visible;
        return !b;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Visibility vis)
            return vis != Visibility.Visible;
        if (value is bool b2)
            return !b2;
        return value;
    }
}
