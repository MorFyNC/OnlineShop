using Avalonia.Controls;
using Avalonia.Interactivity;
using OnlineShop.Services;

namespace OnlineShop;

public partial class AdminWindow : Window
{
    private UsersPage _usersPage = new();
    private ProductsPage _productsPage = new();
    private ReportsPage _reportsPage = new();
    private ReviewsPage _reviewsPage = new();

    public AdminWindow()
    {
        InitializeComponent();

        MainContentControl.Content = _productsPage;
    }

    private void UsersTab_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        => SwitchTab(e, _usersPage);

    private void ProductsTab_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        => SwitchTab(e, _productsPage);

    private void ReportsTab_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        => SwitchTab(e, _reportsPage);

    private void ReviewsTab_Click(object? sender, RoutedEventArgs e)
        => SwitchTab(e, _reviewsPage);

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