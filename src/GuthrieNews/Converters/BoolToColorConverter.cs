using System.Globalization;

namespace GuthrieNews.Converters;

public sealed class BoolToColorConverter : IValueConverter
{
    private readonly Color _lightTrue;
    private readonly Color _darkTrue;
    private readonly Color _lightFalse;
    private readonly Color _darkFalse;

    public BoolToColorConverter(Color lightTrue, Color darkTrue, Color lightFalse, Color darkFalse)
    {
        _lightTrue = lightTrue;
        _darkTrue = darkTrue;
        _lightFalse = lightFalse;
        _darkFalse = darkFalse;
    }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var flag = value is true;
        var dark = Application.Current?.RequestedTheme == AppTheme.Dark;
        if (flag)
        {
            return dark ? _darkTrue : _lightTrue;
        }

        return dark ? _darkFalse : _lightFalse;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
