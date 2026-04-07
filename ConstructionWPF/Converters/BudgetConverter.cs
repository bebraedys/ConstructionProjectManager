using System;
using System.Globalization;
using System.Windows.Data;

namespace ConstructionWPF.Converters
{
    public class BudgetConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is decimal budget)
            {
                return $"{budget:N2} ₽";
            }
            return "0 ₽";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
