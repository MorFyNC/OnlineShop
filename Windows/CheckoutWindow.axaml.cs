using Avalonia.Controls;
using OnlineShop.Data;
using OnlineShop.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineShop;

public partial class CheckoutWindow : Window
{
    public Action? DoneEvent;
    public CheckoutWindow()
    {
        InitializeComponent();
        PaymentMethodCb.ItemsSource = DbService.GetPaymentMethods();
    }

    private void PaymentMethodCb_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var selected = PaymentMethodCb.SelectedItem as PaymentMethod;
        if (selected!.Id == 2)
            CardFieldsPanel.IsVisible = false;
        else CardFieldsPanel.IsVisible = true;
    }

    private void PayBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selected = PaymentMethodCb.SelectedItem as PaymentMethod;
        if (selected == null)
        {
            ErrorMessageService.ShowError("Выберите метод оплаты");
            return;
        }
        if (selected.Id == 1 && (string.IsNullOrEmpty(CardNumberTb.Text) || string.IsNullOrEmpty(CardCvvTb.Text) || string.IsNullOrEmpty(CardExpiryTb.Text)))
        {
            ErrorMessageService.ShowError("Заполните данные карты");
            return;
        }

        if (!ValidateCardData()) return;

        var order = new Order() { CreatedAt = DateTime.Now, UserId = UserService.CurrentUser!.Id, TotalPrice = DbService.GetCart().Sum(x => x.CalculateSum) };
        List<OrderItem> orderItems = [.. DbService.GetCart().Select(x => new OrderItem() { OrderId = order.Id, ProductId = x.ProductId, Quantity = x.Quantity })];
        var payment = new Payment() { OrderId = order.Id, PaymentMethodId = selected.Id };
        DbService.AddOrder(order, orderItems, payment);
        DoneEvent?.Invoke();
        Close();
    }

    private bool ValidateCardData()
    {
        var number = CardNumberTb.Text?.Replace(" ", "") ?? "";
        var expiry = CardExpiryTb.Text?.Trim() ?? "";
        var cvv = CardCvvTb.Text?.Trim() ?? "";

        if (number.Length < 13 || number.Length > 19 || !ulong.TryParse(number, out _))
        {
            ErrorMessageService.ShowError("Неверный номер карты.");
            return false;
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(expiry, @"^(0[1-9]|1[0-2])\/\d{2}$"))
        {
            ErrorMessageService.ShowError("Неверный срок действия карты.");
            return false;
        }

        var parts = expiry.Split('/');
        int month = int.Parse(parts[0]);
        int year = 2000 + int.Parse(parts[1]);
        var lastDayOfMonth = DateTime.DaysInMonth(year, month);
        var expiryDate = new DateTime(year, month, lastDayOfMonth, 23, 59, 59);

        if (expiryDate < DateTime.Now)
        {
            ErrorMessageService.ShowError("Срок действия карты истёк.");
            return false;
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(cvv, @"^\d{3}$"))
        {
            ErrorMessageService.ShowError("Неверный CVV.");
            return false;
        }

        return true;
    }
}