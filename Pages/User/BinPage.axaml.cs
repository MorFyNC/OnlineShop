using Avalonia.Controls;
using Avalonia.Threading;
using OnlineShop.Data;
using OnlineShop.Services;
using System.Collections.Generic;
using System.Linq;

namespace OnlineShop;

public partial class BinPage : UserControl
{
    public List<CartItem>? CartItems { get; set; }
    public BinPage()
    {
        InitializeComponent();
        FetchData();
    }

    private void FetchData()
    {
        Dispatcher.UIThread.Post(() =>
        {
            CartItems = DbService.GetCart();
            CartDg.ItemsSource = CartItems;
            TotalSumTb.Text = CartItems.Sum(x => x.CalculateSum).ToString();
            CheckoutBtn.IsEnabled = CartItems.Count != 0;
        });
    }

    private void DeleteBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selected = (e.Source as Button)!.DataContext as CartItem;
        DbService.DeleteFromCart(selected!);
        FetchData();
    }

    private void CheckoutBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {

        var win = new CheckoutWindow();
        win.DoneEvent += FetchData;
        win.Show();
    }

    private void DecreaseBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selected = (e.Source as Button)!.DataContext as CartItem;
        DbService.RemoveFromCart(selected!);
        FetchData();
    }

    private void IncreaseBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selected = (e.Source as Button)!.DataContext as CartItem;
        DbService.AddToCart(selected!.Product);
        FetchData();
    }
}