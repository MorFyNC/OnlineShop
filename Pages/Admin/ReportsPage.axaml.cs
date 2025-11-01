using Avalonia.Controls;
using ClosedXML.Excel;
using OnlineShop.Data;
using OnlineShop.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineShop;

public partial class ReportsPage : UserControl
{
    public List<Order> Orders { get; set; }
    public ReportsPage()
    {
        InitializeComponent();
        Orders = DbService.GetOrders();
        OrdersDg.ItemsSource = Orders;
        StartDatePicker.SelectedDate = DateTime.Now.AddMonths(-1);
        EndDatePicker.SelectedDate = DateTime.Now;
    }

    private async void GenerateBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (StartDatePicker.SelectedDate is null || EndDatePicker.SelectedDate is null)
            return;

        if (StartDatePicker.SelectedDate > EndDatePicker.SelectedDate)
        {
            ErrorMessageService.ShowError("Введите корректный диапазон");
            return;
        }
        var startDate = StartDatePicker.SelectedDate.Value.Date;
        var endDate = EndDatePicker.SelectedDate.Value.Date.AddDays(1).AddTicks(-1);

        var filteredOrders = Orders.Where(o => o.CreatedAt >= startDate && o.CreatedAt <= endDate).ToList();

        var saveFile = new SaveFileDialog()
        {
            Filters = new List<FileDialogFilter> { new FileDialogFilter { Name = "Excel", Extensions = { "xlsx" } } },
            DefaultExtension = "xlsx"
        };

        var path = await saveFile.ShowAsync((Parent!.Parent!.Parent!.Parent as Window)!);
        if (string.IsNullOrEmpty(path)) return;

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Финансовый отчет");

        ws.Cell(1, 1).Value = "Дата";
        ws.Cell(1, 2).Value = "Количество заказов";
        ws.Cell(1, 3).Value = "Средняя цена заказа";
        ws.Cell(1, 4).Value = "Общая сумма";

        int row = 2;
        foreach (var order in filteredOrders)
        {
            ws.Cell(row, 1).Value = order.CreatedAt.ToString("yyyy-MM-dd");
            ws.Cell(row, 2).Value = order.ItemsQuantity;
            ws.Cell(row, 3).Value = order.TotalPrice / (order.OrderItems.Count > 0 ? order.OrderItems.Count : 1);
            ws.Cell(row, 4).Value = order.TotalPrice;
            row++;
        }

        ws.Cell(row + 1, 3).Value = "Итог";
        ws.Cell(row + 1, 4).Value = filteredOrders.Sum(o => o.TotalPrice);

        workbook.SaveAs(path);
    }
}