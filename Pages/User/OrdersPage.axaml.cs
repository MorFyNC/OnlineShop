using Avalonia.Controls;
using OnlineShop.Data;
using OnlineShop.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineShop;

public partial class OrdersPage : UserControl
{
    public List<Order>? Orders { get; set; }
    public OrdersPage()
    {
        InitializeComponent();
        FetchData();
    }

    private void FetchData()
    {
        var start = StartDatePicker.SelectedDate?.DateTime ?? DateTime.MinValue;
        var end = EndDatePicker.SelectedDate?.DateTime.AddDays(1) ?? DateTime.MaxValue;

        Orders = [.. DbService.GetOrders().Where(x => x.User == UserService.CurrentUser && x.CreatedAt >= start && x.CreatedAt < end)];
        OrdersDg.ItemsSource = Orders;
    }

    private void ApplyFilter_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var startDate = StartDatePicker.SelectedDate;
        var endDate = EndDatePicker.SelectedDate;
        if (startDate == null || endDate == null)
        {
            ErrorMessageService.ShowError("Заполните все поля");
            return;
        }
        if (startDate > endDate)
        {
            ErrorMessageService.ShowError("Введите корректный диапазон");
            return;
        }

        FetchData();
    }
}