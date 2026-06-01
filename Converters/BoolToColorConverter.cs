using System.Globalization;

namespace TarologMAUI.Converters;

public sealed class BoolToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var isUser = value is true;
        return isUser
            ? Application.Current?.Resources["UserBubble"] as Color ?? Colors.MediumPurple
            : Application.Current?.Resources["BotBubble"] as Color ?? Colors.DarkSlateBlue;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
