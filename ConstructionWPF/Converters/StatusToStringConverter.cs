using System;
using System.Globalization;
using System.Windows.Data;
using ConstructionLib.Models;

namespace ConstructionWPF.Converters
{
    public class StatusToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ProjectStatus status)
            {
                return status switch
                {
                    ProjectStatus.Planning => "Планируется",
                    ProjectStatus.InProgress => "В работе",
                    ProjectStatus.Active => "Активный",
                    ProjectStatus.OnHold => "Приостановлен",
                    ProjectStatus.Completed => "Завершён",
                    ProjectStatus.Cancelled => "Отменён",
                    _ => status.ToString()
                };
            }
            return value?.ToString() ?? "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
