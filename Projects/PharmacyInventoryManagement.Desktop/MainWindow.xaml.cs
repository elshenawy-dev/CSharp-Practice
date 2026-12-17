using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using PharmacyInventoryManagement.Desktop.Data;
using PharmacyInventoryManagement.Desktop.Models;

namespace PharmacyInventoryManagement.Desktop;
public partial class MainWindow : Window
{
    private readonly InventoryRepository _repository = new();
    private readonly ObservableCollection<Product> _products = new();
    private string _view = "Dashboard";
    public MainWindow()
    {
        InitializeComponent();
        ProductsGrid.ItemsSource = _products;
        Refresh();
    }
    private void Refresh(string? filter = null)
    {
        var all = _repository.GetAll();
        _products.Clear();
        foreach (var p in all.Where(p => string.IsNullOrWhiteSpace(filter) ||
            p.Name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
            p.Category.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
            p.Brand.Contains(filter, StringComparison.OrdinalIgnoreCase))) _products.Add(p);
        var s = _repository.GetSummary();
        ProductsCountText.Text = s.Count.ToString();
        UnitsText.Text = s.Units.ToString();
        ValueText.Text = $"{s.Value:N2} EGP";
        LowStockCountText.Text = s.LowStock.ToString();
        StatusText.Text = $"Showing {_products.Count} of {s.Count} products  ·  Data saved locally";
    }
    private void SetPage(string title, string subtitle, string? filter = null)
    {
        _view = title; PageTitle.Text = title; PageSubtitle.Text = subtitle; TableTitle.Text = title;
        SearchBox.Text = ""; Refresh(filter);
    }
    private void Dashboard_Click(object s, RoutedEventArgs e) => SetPage("Dashboard", "Here's what's happening in your inventory today.");
    private void Products_Click(object s, RoutedEventArgs e) => SetPage("Products", "Browse, search and manage your registered products.");
    private void LowStock_Click(object s, RoutedEventArgs e) { SetPage("Low Stock Alerts", "Products with fewer than 5 units remaining."); Refresh(); var low=_repository.GetAll().Where(p=>p.Stock<5).ToList(); _products.Clear(); foreach(var p in low)_products.Add(p); }
    private void Report_Click(object s, RoutedEventArgs e) { SetPage("Inventory Report", "Current stock valuation and quantity overview."); var all=_repository.GetAll(); MessageBox.Show($"Products: {all.Count}\nTotal units: {all.Sum(p=>p.Stock)}\nInventory value: {all.Sum(p=>p.InventoryValue):N2} EGP\nLow-stock products: {all.Count(p=>p.Stock<5)}", "Inventory Report", MessageBoxButton.OK, MessageBoxImage.Information); }
    private void UpdateStock_Click(object s, RoutedEventArgs e)
    {
        if (ProductsGrid.SelectedItem is not Product p) { MessageBox.Show("Select a product from the table first."); return; }
        var input = Microsoft.VisualBasic.Interaction.InputBox($"Current stock: {p.Stock}\nEnter the new stock quantity:", "Update Product Stock", p.Stock.ToString());
        if (string.IsNullOrWhiteSpace(input)) return;
        if (!int.TryParse(input, out int quantity) || quantity < 0) { MessageBox.Show("Enter a valid non-negative whole number.", "Invalid quantity", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        _repository.UpdateStock(p.Id, quantity); Refresh(SearchBox.Text);
        MessageBox.Show($"Stock updated successfully.\nProduct: {p.Name}\nOld stock: {p.Stock}\nNew stock: {quantity}", "Stock Updated", MessageBoxButton.OK, MessageBoxImage.Information);
    }
    private void AddProduct_Click(object s, RoutedEventArgs e)
    {
        var dialog = new ProductDialog { Owner = this };
        if (dialog.ShowDialog() == true) { try { _repository.Save(dialog.Product); Refresh(SearchBox.Text); } catch (Exception ex) { MessageBox.Show($"Could not save product. Check that its name is unique.\n{ex.Message}"); } }
    }
    private void ProductsGrid_SelectionChanged(object s, SelectionChangedEventArgs e) { }
    private void SearchBox_TextChanged(object s, TextChangedEventArgs e) { if (IsLoaded) Refresh(SearchBox.Text); }
}