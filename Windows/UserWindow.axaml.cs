using Avalonia.Controls;
using Avalonia.Interactivity;
using OnlineShop.Services;

namespace OnlineShop;

public partial class UserWindow : Window
{
    private UserProductsPage _productsPage = new();
    public UserWindow()
    {
        InitializeComponent();
        MainContentControl.Content = _productsPage;
    }

    private void ProductsTab_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        => SwitchTab(e, _productsPage);

    private void CartTab_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        => SwitchTab(e, new BinPage());

    private void OrdersTab_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        => SwitchTab(e, new OrdersPage());

    private void Logout_Click(object? sender, RoutedEventArgs e)
    {
        UserService.Logout();
        var win = new MainWindow();
        win.Show();
        Close();
    }

    private void SwitchTab(RoutedEventArgs e, UserControl page)
    {
        MainContentControl.Content = page;
    }
}