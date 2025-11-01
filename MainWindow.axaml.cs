using Avalonia.Controls;
using OnlineShop.Services;

namespace OnlineShop
{
    public partial class MainWindow : Window
    {
        private LoginPage _loginPage = new();
        private RegisterPage _registerPage = new();
        public MainWindow()
        {
            InitializeComponent();

            MainContentControl.Content = _loginPage;

            _loginPage.RegisterClicked += () => MainContentControl.Content = _registerPage;
            _registerPage.LoginClicked += () => MainContentControl.Content = _loginPage;
            _loginPage.SuccesfullyAuth = SuccesfullyAuth;
            _registerPage.SuccesfullyAuth = SuccesfullyAuth;
        }

        public void SuccesfullyAuth()
        {
            Window win;
            if (UserService.CurrentUser!.IsAdmin)
                win = new AdminWindow();
            else
                win = new UserWindow();
            win.Show();
            Close();
        }
    }
}