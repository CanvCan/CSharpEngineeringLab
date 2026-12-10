using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Day03.CollectionsAndConverters.Converters;

// TODO 1: Implement IValueConverter
public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // TODO 2: If 'value' is bool flag:
        // - Check if parameter is string "Invert" (case-insensitive) -> if so, invert flag (!flag)
        // - Return flag ? Visibility.Visible : Visibility.Collapsed
        // - Otherwise return Visibility.Collapsed

        // Check if the incoming value is a boolean and extract it into 'flag'.
        if (value is bool flag)
        {
            // Flip the boolean if XAML passes ConverterParameter="Invert" (ignoring case).
            if (parameter is string param && param.Equals("Invert", StringComparison.OrdinalIgnoreCase))
            {
                flag = !flag;
            }

            return flag ? Visibility.Visible : Visibility.Collapsed;
        }

        // Default to Collapsed if the bound value is null or not a boolean.
        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}