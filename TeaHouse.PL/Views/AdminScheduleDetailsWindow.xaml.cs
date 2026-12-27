using System.Windows;
using TeaHouse.PL.ViewModels;

namespace TeaHouse.PL.Views
{
    public partial class AdminScheduleDetailsWindow : Window
    {
        public AdminScheduleDetailsWindow()
        {
            InitializeComponent();
            DataContextChanged += OnDataContextChanged;
        }

        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            var vm = DataContext as AdminScheduleDetailsViewModel;
            if (vm != null)
                vm.CloseRequested += () => this.Close();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}