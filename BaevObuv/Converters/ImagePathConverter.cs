using System;
using System.Globalization;
using System.Windows.Data;

namespace BaevObuv
{
    public class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string rawPath = value?.ToString()?.Trim();
            if (string.IsNullOrEmpty(rawPath) ||
                string.Equals(rawPath, "picture.png", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(rawPath, "picture", StringComparison.OrdinalIgnoreCase))
            {
                return "Resources/Images/picture.png";
            }

            string fileName = System.IO.Path.GetFileName(rawPath);
            return $"Resources/Images/{fileName}";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}