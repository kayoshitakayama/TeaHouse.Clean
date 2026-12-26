using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TeaHouse.PL.MVVM
{
    // базовый класс для всех ViewModel — реализует INotifyPropertyChanged
    public class BaseViewModel : INotifyPropertyChanged
    {
        #region INotifyPropertyChanged

        // событие изменения свойства
        public event PropertyChangedEventHandler PropertyChanged;

        // уведомление UI об изменении свойства
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}