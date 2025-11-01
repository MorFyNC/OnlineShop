using Avalonia.Controls;
using OnlineShop.Data;
using OnlineShop.Services;
using System;

namespace OnlineShop;

public partial class ProductAddEditWindow : Window
{
    public Action? DoneEvent;
    private Product product;
    public ProductAddEditWindow()
    {
        InitializeComponent();
        CategoryCb.ItemsSource = DbService.GetCategories();
    }

    public ProductAddEditWindow(Product product)
    {
        InitializeComponent();
        CategoryCb.ItemsSource = DbService.GetCategories();

        this.product = product;

        NameTb.Text = product.Name;
        DescriptionTb.Text = product.Description;
        PriceNum.Value = product.Price;
        CategoryCb.SelectedItem = product.Category;
    }

    private void OkBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var name = NameTb.Text;
        var description = DescriptionTb.Text;
        var price = PriceNum.Value ?? 0m;
        var category = CategoryCb.SelectedItem as Category;
        if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(description) && price > 0 && category != null)
        {
            if (product == null)
            {
                var newProduct = new Product() { Name = name, Description = description, Price = price, CategoryId = category.Id, CreatedAt = DateTime.Now };
                DbService.AddProduct(newProduct);
            }
            else
            {
                product.Name = name;
                product.Description = description;
                product.Price = price;
                product.CategoryId = category.Id;
                DbService.UpdateProduct(product);
            }
            DoneEvent?.Invoke();
            Close();
        }
        else ErrorMessageService.ShowError("Заполните все поля данными");
    }

    private void CancelBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }
}