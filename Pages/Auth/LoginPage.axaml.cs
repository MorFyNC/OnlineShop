using Avalonia.Controls;
using OnlineShop.Services;
using System;

namespace OnlineShop;

public partial class LoginPage : UserControl
{
    public Action? RegisterClicked;
    public Action? SuccesfullyAuth;
    public LoginPage()
    {
        InitializeComponent();
    }

    private void TextBlock_PointerPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
    {
        RegisterClicked?.Invoke();
    }

    private void LoginBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var login = LoginTb.Text;
        var password = PasswordTb.Text;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            ErrorMessageService.ShowError("Заполните все поля");
            return;
        }

        var auth = UserService.TryLogin(login, password);

        if (auth) SuccesfullyAuth?.Invoke();
    }

    private void Register_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        RegisterClicked?.Invoke();
    }
}