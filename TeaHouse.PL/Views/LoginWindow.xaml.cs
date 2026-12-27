using System;
using System.Windows;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;

namespace TeaHouse.PL.Views
{
    public partial class LoginWindow : Window
    {
        private readonly IUserService _userService;
        private readonly bool _isAdmin;

        public UserDto AuthenticatedUser { get; private set; }

        public LoginWindow(IUserService userService, bool isAdmin, string prefillPhone = null, string prefillPassword = null)
        {
            InitializeComponent();
            _userService = userService;
            _isAdmin = isAdmin;

            if (isAdmin)
            {
                txtLogin.Text = "9999999999";
                txtPassword.Text = "999999";
                RegisterPanel.Visibility = Visibility.Collapsed;
            }
            else if (!string.IsNullOrEmpty(prefillPhone))
            {
                txtLogin.Text = prefillPhone;
                txtPassword.Text = prefillPassword ?? "";
            }
            else
            {
                txtLogin.Text = "9106987997";
                txtPassword.Text = "12345";
            }
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string phone = "+7" + txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            var user = _userService.Authenticate(phone, password);
            if (user != null)
            {
                AuthenticatedUser = user;
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("Неверные данные для входа!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnGoToRegister_Click(object sender, RoutedEventArgs e)
        {
            // регистрация запрещена для администраторов
            if (_isAdmin) return;

            LoginPanel.Visibility = Visibility.Collapsed;
            RegisterPanel.Visibility = Visibility.Visible;
            Title = "Регистрация";
        }

        private void BtnBackToLogin_Click(object sender, RoutedEventArgs e)
        {
            RegisterPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
            Title = "Авторизация";
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (_isAdmin)
            {
                MessageBox.Show("Регистрация доступна только клиентам",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var phone = "+7" + txtRegPhone.Text.Trim();

                var user = _userService.Register(
                    txtRegFullName.Text.Trim(),
                    phone,
                    txtRegPassword.Text.Trim());

                AuthenticatedUser = user;
                MessageBox.Show("Регистрация успешна!", "Успех");
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (DialogResult != true)
                e.Cancel = true;
        }
    }
}