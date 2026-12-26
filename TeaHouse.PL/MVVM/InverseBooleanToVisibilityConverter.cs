using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace TeaHouse.PL.MVVM
{
    // конвертер: true -> Collapsed, false -> Visible (инверсия BooleanToVisibility)
    public class InverseBooleanToVisibilityConverter : IValueConverter
    {
        #region IValueConverter

        // прямое преобразование bool -> Visibility (инвертированное)
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is bool b && b) ? Visibility.Collapsed : Visibility.Visible;
        }

        // обратное преобразование не используется (one-way)
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}