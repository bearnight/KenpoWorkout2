using System.Globalization;

namespace KenpoWorkout.Converters;

/// <summary>Inverts a bool binding (true → false, false → true).</summary>
public class InverseBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;
}

/// <summary>
/// Maps bool → one of two Color/string values supplied as "TrueValue|FalseValue" in ConverterParameter.
/// Set Inverse=true to treat true as false.
/// </summary>
public class BoolToColorConverter : IValueConverter
{
    public bool Inverse { get; set; }

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        bool flag = value is bool b && b;
        if (Inverse) flag = !flag;

        var parts = (parameter as string)?.Split('|');
        if (parts?.Length != 2) return null;

        string chosen = flag ? parts[0] : parts[1];

        if (targetType == typeof(Color))
            return Color.FromArgb(chosen);

        if (targetType == typeof(Brush))
            return new SolidColorBrush(Color.FromArgb(chosen));

        return chosen;   // string fallback (e.g. TextColor)
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
