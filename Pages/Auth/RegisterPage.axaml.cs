using Avalonia.Controls;
using Avalonia.Interactivity;
using OnlineShop.Services;
using System;

namespace OnlineShop;

public partial class RegisterPage : UserControl
{
    public Action? LoginClicked;
    public Action? SuccesfullyAuth;
    public RegisterPage()
    {
        InitializeComponent();
    }

    private void RegisterBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        string login = LoginTb.Text!;
        string fullname = FullnameTb.Text!;
        string password = PasswordTb.Text!;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(fullname) || string.IsNullOrWhiteSpace(password))
        {
            ErrorMessageService.ShowError("Заполните все поля");
            return;
        }

        var registration = UserService.TryRegister(login, password, fullname);

        if (registration) SuccesfullyAuth?.Invoke();
    }

    private void Login_Click(object? sender, RoutedEventArgs e)
    {
        LoginClicked?.Invoke();
    }
}