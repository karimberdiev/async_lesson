using RestaurantConsoleApp.Models;

namespace RestaurantConsoleApp.Data;

public class RestaurantDatabase
{
    private static List<MenuItem> _menuItems = new List<MenuItem>
    {
        new MenuItem
        {
            Id = 1,
            Name = "Osh",
            Description = "An'anaviy o'zbek oshi",
            Price = 25000,
            Category = "Main",
            IsAvailable = true,
            CreatedAt = DateTime.Now.AddDays(-10)
        },
        new MenuItem
        {
            Id = 2,
            Name = "Lag'mon",
            Description = "Qo'l tortmasi va sabzavotlar",
            Price = 22000,
            Category = "Main",
            IsAvailable = true,
            CreatedAt = DateTime.Now.AddDays(-8)
        },
        new MenuItem
        {
            Id = 3,
            Name = "Somsa",
            Description = "Go'shtli somsa",
            Price = 8000,
            Category = "Appetizer",
            IsAvailable = true,
            CreatedAt = DateTime.Now.AddDays(-5)
        }
    };

    private static int _nextId = 4;

    // Barcha itemlarni olish
    public async Task<List<MenuItem>> GetAllItemsAsync()
    {
        await Task.Delay(100); // DB ga request yuborish simulyatsiya
        return _menuItems.ToList();
    }

    // ID bo'yicha bitta item olish
    public async Task<MenuItem?> GetItemByIdAsync(int id)
    {
        await Task.Delay(50); // DB query simulyatsiya
        return _menuItems.FirstOrDefault(item => item.Id == id);
    }

    // Yangi item qo'shish
    public async Task<MenuItem> AddItemAsync(MenuItem newItem)
    {
        await Task.Delay(100); // DB insert simulyatsiya

        newItem.Id = _nextId++;
        newItem.CreatedAt = DateTime.Now;

        _menuItems.Add(newItem);
        return newItem;
    }

    // Category bo'yicha filter
    public async Task<List<MenuItem>> GetItemsByCategoryAsync(string category)
    {
        await Task.Delay(80);
        return _menuItems
            .Where(item => item.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
