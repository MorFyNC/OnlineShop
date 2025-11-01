using Avalonia.Controls;
using Avalonia.Threading;
using OnlineShop.Data;
using OnlineShop.Services;
using System;

namespace OnlineShop;

public partial class UserAddEditWindow : Window
{
    public Action? DoneEvent;
    private User? _user;
    public UserAddEditWindow()
    {
        InitializeComponent();
    }

    public UserAddEditWindow(User user)
    {
        InitializeComponent();
        _user = user;
        Dispatcher.UIThread.Post(() =>
        {
            LoginTb.Text = user.Login;
            FullnameTb.Text = user.Fullname;
            PasswordTb.Text = user.Password;
            IsAdminCb.IsChecked = user.IsAdmin;
        });
    }

    private void OkBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var login = LoginTb.Text;
        var fullname = FullnameTb.Text;
        var password = PasswordTb.Text;
        var isAdmin = IsAdminCb.IsChecked;
        if (!string.IsNullOrEmpty(login) && !string.IsNullOrEmpty(fullname) && !string.IsNullOrEmpty(password))
        {
            var newUser = new User() { Login = login!, Fullname = fullname!, Password = password, IsAdmin = isAdmin!.Value, CreatedAt = DateTime.Now };
            if (_user == null)
            {
                DbService.AddUser(newUser);
            }
            else
            {
                _user.Login = login!;
                _user.Fullname = fullname!;
                _user.Password = password!;
                _user.IsAdmin = isAdmin.Value;

                DbService.UpdateUser(_user);
            }
            DoneEvent?.Invoke();
            Close();
            return;
        }
        ErrorMessageService.ShowError("Заполните все поля данными");
    }

    private void CancelBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }
}