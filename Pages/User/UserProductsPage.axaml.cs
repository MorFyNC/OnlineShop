using Avalonia.Controls;
using Avalonia.Threading;
using OnlineShop.Data;
using OnlineShop.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineShop;

public partial class UserProductsPage : UserControl
{
    public List<Product> Products { get; set; }
    public UserProductsPage()
    {
        InitializeComponent();
        CategoryCb.ItemsSource = DbService.GetCategories();
        FetchData();
    }

    private void FetchData()
    {
        Dispatcher.UIThread.Post(() =>
        {
            Products = DbService.GetProducts()
                .Where(x => (CategoryCb.SelectedItem == null || x.Category == CategoryCb.SelectedItem) &&
                Convert.ToDecimal(x.GetRating) >= (MinRatingNum.Value ?? 0) &&
                x.Price >= (MinPriceNum.Value ?? 0) &&
                x.Price <= (MaxPriceNum.Value ?? decimal.MaxValue)).ToList();
            ProductsDg.ItemsSource = Products;
        });
    }

    private void ApplyFiltersBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        FetchData();
    }

    private void RateBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selected = (e.Source as Button)!.DataContext as Product;
        var win = new RatingWindow(selected!);
        win.DoneEvent += FetchData;
        win.Show();
    }

    private void ToCartBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selected = (e.Source as Button)!.DataContext as Product;
        DbService.AddToCart(selected!);
        FetchData();
    }
}