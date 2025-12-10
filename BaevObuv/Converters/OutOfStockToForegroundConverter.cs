using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace BaevObuv
{
    public class OutOfStockToBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int ostatok && ostatok == 0)
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ADD8E6"));
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}