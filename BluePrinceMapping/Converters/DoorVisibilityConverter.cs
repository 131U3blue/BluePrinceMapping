using BluePrinceMapping.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace BluePrinceMapping.Converters
{
    class DoorVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not CardinalDirection direction || parameter is not string side)
                return Visibility.Collapsed;

            var target = Enum.Parse<CardinalDirection>(side);

            return direction.HasFlag(target) ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
