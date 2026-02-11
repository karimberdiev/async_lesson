using RestaurantConsoleApp.Data;
using RestaurantConsoleApp.Models;

namespace RestaurantConsoleApp.Services;

public class RestaurantService
{
    private readonly RestaurantDatabase _database;

    public RestaurantService()
    {
        _database = new RestaurantDatabase();
    }

    // GET 1: Barcha taomlarni olish
    public async Task<List<MenuItem>> GetAllMenuItemsAsync()
    {
        try
        {
            Console.WriteLine("Barcha menu itemlar yuklanmoqda...");
            var items = await _database.GetAllItemsAsync();
            Console.WriteLine($"[OK] {items.Count} ta item topildi");
            return items;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[XATO] {ex.Message}");
            throw;
        }
    }

    // GET 2: ID bo'yicha bitta taom olish
    public async Task<MenuItem?> GetMenuItemByIdAsync(int id)
    {
        try
        {
            Console.WriteLine($"ID {id} bo'yicha qidirilmoqda...");
            var item = await _database.GetItemByIdAsync(id);

            if (item == null)
            {
                Console.WriteLine($"[XATO] ID {id} topilmadi");
                return null;
            }

            Console.WriteLine($"[OK] Topildi: {item.Name}");
            return item;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[XATO] {ex.Message}");
            throw;
        }
    }

    // POST: Yangi taom qo'shish
    public async Task<MenuItem> AddMenuItemAsync(MenuItem newItem)
    {
        try
        {
            Console.WriteLine($"Yangi taom qo'shilmoqda: {newItem.Name}");

            if (string.IsNullOrWhiteSpace(newItem.Name))
                throw new ArgumentException("Taom nomi bo'sh bo'lishi mumkin emas");

            if (newItem.Price <= 0)
                throw new ArgumentException("Narx musbat bo'lishi kerak");

            var addedItem = await _database.AddItemAsync(newItem);
            Console.WriteLine($"[OK] Taom qo'shildi! ID: {addedItem.Id}");
            return addedItem;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[XATO] {ex.Message}");
            throw;
        }
    }

    // Category bo'yicha filter
    public async Task<List<MenuItem>> GetItemsByCategoryAsync(string category)
    {
        try
        {
            Console.WriteLine($"Category '{category}' bo'yicha qidirilmoqda...");
            var items = await _database.GetItemsByCategoryAsync(category);
            Console.WriteLine($"[OK] {items.Count} ta item topildi");
            return items;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[XATO] {ex.Message}");
            throw;
        }
    }

    // Parallel ravishda bir nechta operatsiya
    public async Task<(List<MenuItem> AllItems, List<MenuItem> MainDishes, List<MenuItem> Appetizers)>
        GetDashboardDataAsync()
    {
        Console.WriteLine("Dashboard ma'lumotlari yuklanmoqda (PARALLEL)...");

        // 3 ta operatsiyani parallel boshlash
        var allItemsTask = _database.GetAllItemsAsync();
        var mainDishesTask = _database.GetItemsByCategoryAsync("Main");
        var appetizersTask = _database.GetItemsByCategoryAsync("Appetizer");

        // Hammasi tugashini kutish
        await Task.WhenAll(allItemsTask, mainDishesTask, appetizersTask);

        Console.WriteLine("[OK] Barcha ma'lumotlar yuklandi!");

        return (
            await allItemsTask,
            await mainDishesTask,
            await appetizersTask
        );
    }
}
