using Avalonia.Controls;
using Avalonia.Threading;
using OnlineShop.Data;
using OnlineShop.Services;
using System.Collections.Generic;

namespace OnlineShop;

public partial class ProductsPage : UserControl
{
    public List<Product>? Products { get; set; }
    public ProductsPage()
    {
        InitializeComponent();
        FetchData();
    }

    private void FetchData()
    {
        Dispatcher.UIThread.Post(() =>
        {
            Products = DbService.GetProducts();
            ProductsDg.ItemsSource = Products;
        });
    }

    private void AddBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var win = new ProductAddEditWindow();
        win.DoneEvent += FetchData;
        win.Show();
    }

    private void EditBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (ProductsDg.SelectedItem is Product selected)
        {
            var win = new ProductAddEditWindow(selected);
            win.DoneEvent += FetchData;
            win.Show();
        }
        else ErrorMessageService.ShowError("Выберите элемент");
    }

    private void DeleteBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (ProductsDg.SelectedItem is Product selected)
        {
            DbService.DeleteProduct(selected);
            FetchData();
        }
        else ErrorMessageService.ShowError("Выберите элемент");
    }
}