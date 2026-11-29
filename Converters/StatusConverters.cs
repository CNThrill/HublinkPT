using Avalonia.Data.Converters;
using Avalonia.Media;
using System.Globalization;

namespace HubLink.Converters;

/// <summary>Returns the badge background brush for a shipment status string.</summary>
public class StatusBadgeBgConverter : IValueConverter
{
    public static readonly StatusBadgeBgConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return (value as string) switch
        {
            "Delivered"  => new SolidColorBrush(Color.Parse("#DCFCE7")),
            "InTransit"  => new SolidColorBrush(Color.Parse("#E0F2FE")),
            "Pending"    => new SolidColorBrush(Color.Parse("#FEF3C7")),
            "Exception"  => new SolidColorBrush(Color.Parse("#FEE2E2")),
            _            => new SolidColorBrush(Color.Parse("#F1F5F9")),
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>Returns the badge foreground brush for a shipment status string.</summary>
public class StatusBadgeFgConverter : IValueConverter
{
    public static readonly StatusBadgeFgConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return (value as string) switch
        {
            "Delivered"  => new SolidColorBrush(Color.Parse("#15803D")),
            "InTransit"  => new SolidColorBrush(Color.Parse("#0369A1")),
            "Pending"    => new SolidColorBrush(Color.Parse("#B45309")),
            "Exception"  => new SolidColorBrush(Color.Parse("#B91C1C")),
            _            => new SolidColorBrush(Color.Parse("#475569")),
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>Maps HasError bool to status bar background color.</summary>
public class ErrorBgConverter : IValueConverter
{
    public static readonly ErrorBgConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true
            ? new SolidColorBrush(Color.Parse("#FEF2F2"))
            : new SolidColorBrush(Color.Parse("#F1F5F9"));

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>Maps HasError bool to status message foreground color.</summary>
public class ErrorFgConverter : IValueConverter
{
    public static readonly ErrorFgConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true
            ? new SolidColorBrush(Color.Parse("#B91C1C"))
            : new SolidColorBrush(Color.Parse("#475569"));

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
