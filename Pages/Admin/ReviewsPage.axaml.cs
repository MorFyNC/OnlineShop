using Avalonia.Controls;
using Avalonia.Threading;
using OnlineShop.Data;
using OnlineShop.Services;
using System.Collections.Generic;

namespace OnlineShop;

public partial class ReviewsPage : UserControl
{
    public List<Review> Reviews { get; set; }
    public ReviewsPage()
    {
        InitializeComponent();
        FetchData();
    }

    private void FetchData()
    {
        Dispatcher.UIThread.Post(() =>
        {
            ReviewsDg.ItemsSource = DbService.GetReviews();
        });
    }

    private void AddBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var win = new ReviewAddEditWindow();
        win.DoneEvent += FetchData;
        win.Show();
    }

    private void EditBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (ReviewsDg.SelectedItem is Review selected)
        {
            var win = new ReviewAddEditWindow(selected);
            win.DoneEvent += FetchData;
            win.Show();
        }
        else ErrorMessageService.ShowError("Не выбран элемент");
    }

    private void DeleteBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (ReviewsDg.SelectedItem is Review selected)
        {
            DbService.DeleteReview(selected);
            FetchData();
        }
        else ErrorMessageService.ShowError("Не выбран элемент");
    }
}