using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using TeaHouse.Interfaces.DTO;

namespace TeaHouse.PL.Views
{
    public partial class EntityEditWindow : Window
    {
        public List<FieldItem> Fields { get; set; } = new List<FieldItem>();

        public EntityEditWindow()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += (s, e) => HookDeliveryType();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            bool allValid = true;

            foreach (var f in Fields)
            {
                bool empty = f.IsDropdown
                    ? f.SelectedOption == null
                    : string.IsNullOrWhiteSpace(f.Value);

                if (f.IsRequired && empty)
                {
                    f.ErrorText = "Поле обязательно для заполнения";
                    f.HasError = true;
                    allValid = false;
                }
                else
                {
                    f.ErrorText = "";
                    f.HasError = false;
                }
            }

            if (!allValid) return;
            DialogResult = true;
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            var tb = sender as System.Windows.Controls.TextBox;
            if (tb == null) return;

            if (tb.Text == "0")
                tb.Text = "";
        }

        private void HookDeliveryType()
        {
            var dt = Fields.FirstOrDefault(f => f.PropertyName == "DeliveryType");
            if (dt == null) return;

            dt.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(FieldItem.SelectedOption))
                    UpdateOrderFieldStates();
            };
            UpdateOrderFieldStates();
        }

        private void UpdateOrderFieldStates()
        {
            var dt = Fields.FirstOrDefault(f => f.PropertyName == "DeliveryType");
            var title = dt?.SelectedOption?.Title;
            bool isDelivery = title == "Доставка" || title == "Delivery";

            foreach (var f in Fields)
            {
                if (f.PropertyName == "DeliveryAddress") f.IsEnabled = isDelivery;
                if (f.PropertyName == "SalePointId") f.IsEnabled = !isDelivery;
            }
        }
    }

    //public class FieldItem : System.ComponentModel.INotifyPropertyChanged
    //{
    //    public string Title { get; set; }
    //    public string Value { get; set; }
    //    public bool IsEditable { get; set; } = true;
    //    public string PropertyName { get; set; }

    //    private bool _isRequired = false;
    //    public bool IsRequired
    //    {
    //        get => _isRequired;
    //        set { _isRequired = value; OnPropertyChanged(nameof(IsRequired)); }
    //    }

    //    private bool _hasError = false;
    //    public bool HasError
    //    {
    //        get => _hasError;
    //        set { _hasError = value; OnPropertyChanged(nameof(HasError)); }
    //    }

    //    private string _errorText = "";
    //    public string ErrorText
    //    {
    //        get => _errorText;
    //        set { _errorText = value; OnPropertyChanged(nameof(ErrorText)); }
    //    }
    //    private bool _isEnabled = true;
    //    public bool IsEnabled
    //    {
    //        get => _isEnabled;
    //        set { _isEnabled = value; OnPropertyChanged(nameof(IsEnabled)); }
    //    }
    //    public bool IsDropdown { get; set; } = false;
    //    public ObservableCollection<SelectOptionDto> Options { get; set; }
    //    public SelectOptionDto SelectedOption { get; set; }

    //    public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
    //    protected void OnPropertyChanged(string name)
    //    {
    //        PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(name));
    //    }
    //}


}