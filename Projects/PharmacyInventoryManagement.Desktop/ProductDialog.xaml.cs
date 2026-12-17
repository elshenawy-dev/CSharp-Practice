using System.Windows;
using PharmacyInventoryManagement.Desktop.Models;
namespace PharmacyInventoryManagement.Desktop;
public partial class ProductDialog : Window
{
    public Product Product { get; private set; } = new();
    public ProductDialog() => InitializeComponent();
    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text) || !decimal.TryParse(PriceBox.Text, out var price) || price <= 0 ||
            !int.TryParse(StockBox.Text, out var stock) || stock < 0)
        { MessageBox.Show("Enter a product name, a price greater than zero, and a non-negative whole stock quantity.", "Check product details", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        Product = new Product { Name=NameBox.Text.Trim(), Category=CategoryBox.Text.Trim(), Brand=BrandBox.Text.Trim(), Price=price, Stock=stock };
        DialogResult = true;
    }
    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}