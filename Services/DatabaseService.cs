using System.ComponentModel;
using System.Runtime.CompilerServices;
using SQLite;

namespace Parcial_2;

// ===== ENTIDADES / TABLAS =====

public class GroceryListEntity
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Title { get; set; } = "Lista sin título";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

// Notificamos cambios para que el UI se actualice (tachado/opacidad)
public class GroceryItemEntity : INotifyPropertyChanged
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int ListId { get; set; }

    string _name = "";
    public string Name
    {
        get => _name;
        set { if (_name != value) { _name = value; OnPropertyChanged(); } }
    }

    string _quantity = "";
    public string Quantity
    {
        get => _quantity;
        set { if (_quantity != value) { _quantity = value; OnPropertyChanged(); } }
    }

    bool _isChecked;
    public bool IsChecked
    {
        get => _isChecked;
        set { if (_isChecked != value) { _isChecked = value; OnPropertyChanged(); } }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    void OnPropertyChanged([CallerMemberName] string propName = null!)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
}

// ===== SERVICIO DB =====

public static class DatabaseService
{
    private static SQLiteAsyncConnection? _db;
    private static bool _initialized = false;

    public static async Task InitAsync()
    {
        if (_initialized) return;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "maui_senior.db3");
        _db = new SQLiteAsyncConnection(dbPath);
        await _db.CreateTableAsync<GroceryListEntity>();
        await _db.CreateTableAsync<GroceryItemEntity>();
        _initialized = true;
    }

    // ---- LISTAS ----
    public static async Task<List<GroceryListEntity>> GetListsAsync()
    {
        await InitAsync();
        return await _db!.Table<GroceryListEntity>()
                         .OrderByDescending(l => l.CreatedAt)
                         .ToListAsync();
    }

    public static async Task<int> AddListAsync(string? title)
    {
        await InitAsync();
        var list = new GroceryListEntity
        {
            Title = string.IsNullOrWhiteSpace(title) ? "Lista sin título" : title
        };
        return await _db!.InsertAsync(list);
    }

    public static async Task<int> DeleteListAsync(int listId)
    {
        await InitAsync();

        // Borrar ítems primero
        var items = await _db!.Table<GroceryItemEntity>()
                              .Where(i => i.ListId == listId)
                              .ToListAsync();
        foreach (var it in items)
            await _db.DeleteAsync(it);

        // Borrar la lista
        return await _db.DeleteAsync<GroceryListEntity>(listId);
    }

    // ---- ÍTEMS ----
    public static async Task<List<GroceryItemEntity>> GetItemsAsync(int listId)
    {
        await InitAsync();
        // ⚠️ SIN reordenar por IsChecked -> se quedan en su lugar de creación
        return await _db!.Table<GroceryItemEntity>()
                         .Where(i => i.ListId == listId)
                         .OrderBy(i => i.Id)
                         .ToListAsync();
    }

    public static async Task<int> AddItemAsync(int listId, string name, string qty)
    {
        await InitAsync();
        var it = new GroceryItemEntity
        {
            ListId = listId,
            Name = name ?? "",
            Quantity = qty ?? ""
        };
        return await _db!.InsertAsync(it);
    }

    public static async Task<int> UpdateItemAsync(GroceryItemEntity item)
    {
        await InitAsync();
        return await _db!.UpdateAsync(item);
    }

    public static async Task<int> DeleteCheckedItemsAsync(int listId)
    {
        await InitAsync();
        var items = await _db!.Table<GroceryItemEntity>()
                              .Where(i => i.ListId == listId && i.IsChecked)
                              .ToListAsync();
        int count = 0;
        foreach (var it in items)
            count += await _db.DeleteAsync(it);
        return count;
    }
}
