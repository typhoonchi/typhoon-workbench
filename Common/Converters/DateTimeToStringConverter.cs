using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Typhoon.Workbench.Common.Converters
{
    [ValueConversion(typeof(DateTime), typeof(string))]
    public class DateTimeToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            
            if (value is DateTime dateTime)
                return dateTime.ToString("yyyy-MM-dd HH:mm");
            else
                return Binding.DoNothing;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string str_datetime)
            {
                if (DateTime.TryParse(str_datetime, out DateTime dt))
                    return dt;
                else
                    return Binding.DoNothing;
            }
            else
                return Binding.DoNothing;
        }
    }
}
