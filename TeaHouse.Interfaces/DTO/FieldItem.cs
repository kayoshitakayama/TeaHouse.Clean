using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TeaHouse.Interfaces.DTO
{
    public class FieldItem : INotifyPropertyChanged
    {
        public string Title { get; set; }
        public string Value { get; set; }
        public bool IsEditable { get; set; } = true;
        public string PropertyName { get; set; }

        private bool _isRequired;
        public bool IsRequired
        {
            get => _isRequired;
            set { _isRequired = value; OnPropertyChanged(); }
        }

        private bool _hasError;
        public bool HasError
        {
            get => _hasError;
            set { _hasError = value; OnPropertyChanged(); }
        }

        private string _errorText = "";
        public string ErrorText
        {
            get => _errorText;
            set { _errorText = value; OnPropertyChanged(); }
        }

        private bool _isEnabled = true;
        public bool IsEnabled
        {
            get => _isEnabled;
            set { _isEnabled = value; OnPropertyChanged(); }
        }

        public bool IsDropdown { get; set; }
        public ObservableCollection<SelectOptionDto> Options { get; set; }

        private SelectOptionDto _selectedOption;
        public SelectOptionDto SelectedOption
        {
            get => _selectedOption;
            set { _selectedOption = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}