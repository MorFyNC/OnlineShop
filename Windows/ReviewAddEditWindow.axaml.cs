using Avalonia.Controls;
using OnlineShop.Data;
using OnlineShop.Services;
using System;

namespace OnlineShop;

public partial class ReviewAddEditWindow : Window
{
    public Action? DoneEvent;
    private Review review;
    public ReviewAddEditWindow()
    {
        InitializeComponent();
        BindComboBoxes();
    }

    public ReviewAddEditWindow(Review review)
    {
        InitializeComponent();
        BindComboBoxes();
        this.review = review;

        ProductCb.SelectedItem = review.Product;
        UserCb.SelectedItem = review.User;
        RatingNum.Value = review.Rating;
    }

    private void BindComboBoxes()
    {
        ProductCb.ItemsSource = DbService.GetProducts();
        UserCb.ItemsSource = DbService.GetUsers();
    }

    private void OkBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var product = ProductCb.SelectedItem as Product;
        var user = UserCb.SelectedItem as User;
        var rating = Convert.ToInt32(RatingNum.Value ?? 0m);

        if (product != null && user != null && rating > 0)
        {
            if (review == null)
            {
                review = new Review() { ProductId = product.Id, UserId = user.Id, Rating = rating, CreatedAt = DateTime.Now };
                DbService.AddReview(review);
            }
            else
            {
                {
                    review.ProductId = product.Id;
                    review.UserId = user.Id;
                    review.Rating = rating;
                    DbService.UpdateReview(review);
                }
            }
            DoneEvent?.Invoke();
            Close();
        }
        else ErrorMessageService.ShowError("Заполните все поля");
    }

    private void CancelBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }
}