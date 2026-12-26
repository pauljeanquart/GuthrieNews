using System.Globalization;

namespace GuthrieNews.Converters;

public sealed class BoolToColorConverter : IValueConverter
{
    public Color LightTrue { get; set; } = Colors.Transparent;
    public Color DarkTrue { get; set; } = Colors.Transparent;
    public Color LightFalse { get; set; } = Colors.Transparent;
    public Color DarkFalse { get; set; } = Colors.Transparent;

    public BoolToColorConverter()
    {
    }

    public BoolToColorConverter(Color lightTrue, Color darkTrue, Color lightFalse, Color darkFalse)
    {
        LightTrue = lightTrue;
        DarkTrue = darkTrue;
        LightFalse = lightFalse;
        DarkFalse = darkFalse;
    }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var flag = value is true;
        var dark = Application.Current?.RequestedTheme == AppTheme.Dark;
        if (flag)
        {
            return dark ? DarkTrue : LightTrue;
        }

        return dark ? DarkFalse : LightFalse;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
