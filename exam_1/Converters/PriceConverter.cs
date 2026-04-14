using System.Globalization;
using System.Windows.Data;

namespace exam_1.Converters
{
    public class PriceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is exam_1.Models.Product p)
            {
                decimal finalPrice = p.Price * (1 - (decimal)p.DiscountPercent / 100);
                return $"{finalPrice:F2} руб.";
            }
            return "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}