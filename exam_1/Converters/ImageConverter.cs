using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace exam_1.Converters
{
    public class ImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string photoPath = value as string;
            string fileName = string.IsNullOrWhiteSpace(photoPath) ? "picture.png" : photoPath;

            try
            {
                return new BitmapImage(new Uri($"pack://application:,,,/Images/{fileName}", UriKind.Absolute));
            }
            catch
            {
                return new BitmapImage(new Uri("pack://application:,,,/Images/picture.png", UriKind.Absolute));
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}