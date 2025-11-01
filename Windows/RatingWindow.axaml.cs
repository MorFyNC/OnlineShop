using Avalonia.Controls;
using OnlineShop.Data;
using OnlineShop.Services;
using System;
using System.Collections.Generic;

namespace OnlineShop;

public partial class RatingWindow : Window
{
    public Action? DoneEvent;
    private Product _product;
    public RatingWindow(Product product)
    {
        InitializeComponent();
        _product = product;
        RatingCb.ItemsSource = new List<int>() { 1, 2, 3, 4, 5 };
    }

    private void SaveBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (RatingCb.SelectedItem == null)
        {
            ErrorMessageService.ShowError("Выберите оценку");
            return;
        }
        DbService.AddReview(new Review() { CreatedAt = DateTime.Now, ProductId = _product.Id, Rating = Convert.ToInt32(RatingCb.SelectedItem), UserId = UserService.CurrentUser!.Id });
        DoneEvent?.Invoke();
        Close();
    }

    private void CancelBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }
}