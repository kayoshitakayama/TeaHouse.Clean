using System.Windows;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;

namespace TeaHouse.PL.Views
{
    public partial class LoginWindow : Window
    {
        private readonly IUserService _userService;
        public UserDto AuthenticatedUser { get; private set; }

        public LoginWindow(IUserService userService, bool isAdmin)
        {
            InitializeComponent();
            _userService = userService;

            // Предзаполнение данных
            if (isAdmin)
            {
                txtLogin.Text = "9999999999"; // +7 уже в UI
                txtPassword.Text = "999999";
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
                MessageBox.Show("Неверные данные для входа!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}