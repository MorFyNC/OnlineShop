using Avalonia.Controls;
using Avalonia.Threading;
using OnlineShop.Data;
using OnlineShop.Services;
using System.Collections.Generic;

namespace OnlineShop;

public partial class UsersPage : UserControl
{
    private List<User> Users { get; set; }
    public UsersPage()
    {
        InitializeComponent();
        FetchData();
    }

    private void FetchData()
    {
        Dispatcher.UIThread.Post(() =>
        {
            Users = DbService.GetUsers();
            UsersDataGrid.ItemsSource = Users;
        });
    }

    private void EditBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selected = UsersDataGrid.SelectedItem as User;
        if (selected == null)
        {
            ErrorMessageService.ShowError("Выбермте элемент");
            return;
        }
        var win = new UserAddEditWindow(selected);
        win.DoneEvent += FetchData;
        win.Show();
    }

    private void AddBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var win = new UserAddEditWindow();
        win.DoneEvent += FetchData;
        win.Show();
    }


    private void DeleteBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selected = UsersDataGrid.SelectedItem as User;
        if (selected == null)
        {
            ErrorMessageService.ShowError("Выбермте элемент");
            return;
        }
        DbService.DeleteUser(selected);
        FetchData();
    }
}