using exam_1.Models;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace exam_1.Converters
{
    public class DiscountBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Product product)
            {
                if (product.StockQuantity <= 0)
                    return new SolidColorBrush(Colors.LightBlue);

                if (product.DiscountPercent > 15)
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2E8B57"));
            }

            return new SolidColorBrush(Colors.White);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}