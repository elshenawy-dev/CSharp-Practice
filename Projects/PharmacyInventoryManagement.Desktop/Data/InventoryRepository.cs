using Microsoft.Data.Sqlite;
using PharmacyInventoryManagement.Desktop.Models;
using System.Globalization;

namespace PharmacyInventoryManagement.Desktop.Data;
public sealed class InventoryRepository
{
    private readonly string _connectionString;
    public InventoryRepository()
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PharmacyInventory");
        Directory.CreateDirectory(folder);
        _connectionString = new SqliteConnectionStringBuilder { DataSource = Path.Combine(folder, "inventory.db") }.ToString();
        Initialize();
    }
    private SqliteConnection Open() { var c = new SqliteConnection(_connectionString); c.Open(); return c; }
    private void Initialize()
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
        CREATE TABLE IF NOT EXISTS Products(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL COLLATE NOCASE UNIQUE,
          Category TEXT NOT NULL DEFAULT '', Brand TEXT NOT NULL DEFAULT '',
          Price TEXT NOT NULL, Stock INTEGER NOT NULL CHECK(Stock >= 0));
        CREATE TABLE IF NOT EXISTS StockHistory(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, ProductId INTEGER NOT NULL,
          OldStock INTEGER NOT NULL, NewStock INTEGER NOT NULL, ChangedAt TEXT NOT NULL,
          FOREIGN KEY(ProductId) REFERENCES Products(Id));
        """;
        cmd.ExecuteNonQuery();
        cmd.CommandText = "SELECT COUNT(*) FROM Products";
        if (Convert.ToInt32(cmd.ExecuteScalar(), CultureInfo.InvariantCulture) == 0)
        {
            AddSeed(c, "Panadol Extra 500 mg", "Analgesics", "GSK", 85m, 24);
            AddSeed(c, "Augmentin 1 g", "Antibiotics", "GSK", 120m, 18);
            AddSeed(c, "Omeprazole 20 mg", "GIT & Stomach", "Eva", 45m, 6);
            AddSeed(c, "Cetirizine 10 mg", "Antihistamines", "Global Napi", 30m, 32);
            AddSeed(c, "Ventolin Inhaler", "Respiratory", "GSK", 95m, 4);
        }
    }
    private static void AddSeed(SqliteConnection c, string name, string category, string brand, decimal price, int stock)
    {
        using var cmd = c.CreateCommand();
        cmd.CommandText = "INSERT INTO Products(Name,Category,Brand,Price,Stock) VALUES($n,$c,$b,$p,$s)";
        cmd.Parameters.AddWithValue("$n", name); cmd.Parameters.AddWithValue("$c", category);
        cmd.Parameters.AddWithValue("$b", brand); cmd.Parameters.AddWithValue("$p", price.ToString(CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$s", stock); cmd.ExecuteNonQuery();
    }
    public List<Product> GetAll()
    {
        using var c = Open(); using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT Id,Name,Category,Brand,Price,Stock FROM Products ORDER BY Name";
        using var r = cmd.ExecuteReader(); var list = new List<Product>();
        while (r.Read()) list.Add(Read(r));
        return list;
    }
    private static Product Read(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(0), Name = r.GetString(1), Category = r.GetString(2), Brand = r.GetString(3),
        Price = decimal.Parse(r.GetString(4), CultureInfo.InvariantCulture), Stock = r.GetInt32(5)
    };
    public void Save(Product p)
    {
        using var c = Open(); using var cmd = c.CreateCommand();
        if (p.Id == 0) cmd.CommandText = "INSERT INTO Products(Name,Category,Brand,Price,Stock) VALUES($n,$c,$b,$p,$s)";
        else cmd.CommandText = "UPDATE Products SET Name=$n,Category=$c,Brand=$b,Price=$p,Stock=$s WHERE Id=$id";
        cmd.Parameters.AddWithValue("$n", p.Name.Trim()); cmd.Parameters.AddWithValue("$c", p.Category.Trim());
        cmd.Parameters.AddWithValue("$b", p.Brand.Trim()); cmd.Parameters.AddWithValue("$p", p.Price.ToString(CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$s", p.Stock); if (p.Id != 0) cmd.Parameters.AddWithValue("$id", p.Id);
        cmd.ExecuteNonQuery();
    }
    public void Delete(int id) { using var c=Open(); using var cmd=c.CreateCommand(); cmd.CommandText="DELETE FROM Products WHERE Id=$id"; cmd.Parameters.AddWithValue("$id",id); cmd.ExecuteNonQuery(); }
    public void UpdateStock(int id, int newStock)
    {
        using var c=Open(); using var tx=c.BeginTransaction();
        using var get=c.CreateCommand(); get.Transaction=tx; get.CommandText="SELECT Stock FROM Products WHERE Id=$id"; get.Parameters.AddWithValue("$id",id);
        var old=Convert.ToInt32(get.ExecuteScalar(),CultureInfo.InvariantCulture);
        using var update=c.CreateCommand(); update.Transaction=tx; update.CommandText="UPDATE Products SET Stock=$s WHERE Id=$id";
        update.Parameters.AddWithValue("$s",newStock); update.Parameters.AddWithValue("$id",id); update.ExecuteNonQuery();
        using var history=c.CreateCommand(); history.Transaction=tx;
        history.CommandText="INSERT INTO StockHistory(ProductId,OldStock,NewStock,ChangedAt) VALUES($id,$o,$n,$d)";
        history.Parameters.AddWithValue("$id",id); history.Parameters.AddWithValue("$o",old); history.Parameters.AddWithValue("$n",newStock);
        history.Parameters.AddWithValue("$d",DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")); history.ExecuteNonQuery(); tx.Commit();
    }
    public (int Count, int Units, decimal Value, int LowStock) GetSummary()
    {
        var items=GetAll(); return (items.Count,items.Sum(x=>x.Stock),items.Sum(x=>x.InventoryValue),items.Count(x=>x.Stock<5));
    }
}