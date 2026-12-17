namespace PharmacyInventoryManagement.Desktop.Models;
public sealed class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Brand { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public decimal InventoryValue => Price * Stock;
    public string StockStatus => Stock == 0 ? "Out of stock" : Stock < 5 ? "Low stock" : "In stock";
}