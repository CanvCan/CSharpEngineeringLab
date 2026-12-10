using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Day03.CollectionsAndConverters.Converters;

// TODO 1: Implement IValueConverter
public class BatteryToBrushConverter : IValueConverter
{
    // Pre-allocated frozen brushes (avoids creating new Brush objects on every binding evaluation)
    private static readonly SolidColorBrush CriticalBrush = CreateFrozenBrush(244, 71, 71); // Red (< 20%)
    private static readonly SolidColorBrush WarningBrush = CreateFrozenBrush(220, 220, 170); // Yellow (< 50%)
    private static readonly SolidColorBrush HealthyBrush = CreateFrozenBrush(78, 201, 176); // Green (>= 50%)

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // TODO 2: Check if 'value' is double batteryPercent:
        // - If batteryPercent < 20.0 -> return CriticalBrush
        // - If batteryPercent < 50.0 -> return WarningBrush
        // - Otherwise -> return HealthyBrush
        // - If 'value' is not double -> return Binding.DoNothing

        if (value is double batteryPercent)
        {
            if (batteryPercent < 20)
            {
                return CriticalBrush;
            }
            else if (batteryPercent < 50)
            {
                return WarningBrush;
            }
            else
            {
                return HealthyBrush;
            }
        }
        else
        {
            return Binding.DoNothing;
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // One-way visual conversion only
        return Binding.DoNothing;
    }

    private static SolidColorBrush CreateFrozenBrush(byte r, byte g, byte b)
    {
        var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
        brush.Freeze();
        return brush;
    }
}