using RestaurantWebAPI.Models;

namespace RestaurantWebAPI.Data;

public class RestaurantDb
{
    private static List<MenuItem> _items = new()
    {
        new MenuItem
        {
            Id = 1,
            Name = "Osh",
            Description = "An'anaviy o'zbek oshi",
            Price = 25000,
            Category = "Main",
            CreatedAt = DateTime.Now.AddDays(-10)
        },
        new MenuItem
        {
            Id = 2,
            Name = "Lag'mon",
            Description = "Qo'l tortmasi va sabzavotlar",
            Price = 22000,
            Category = "Main",
            CreatedAt = DateTime.Now.AddDays(-8)
        }
    };

    private static int _nextId = 3;

    public async Task<List<MenuItem>> GetAllAsync()
    {
        await Task.Delay(50);
        return _items.ToList();
    }

    public async Task<MenuItem?> GetByIdAsync(int id)
    {
        await Task.Delay(30);
        return _items.FirstOrDefault(i => i.Id == id);
    }

    public async Task<MenuItem> CreateAsync(CreateMenuItemRequest request)
    {
        await Task.Delay(50);

        var item = new MenuItem
        {
            Id = _nextId++,
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Category = request.Category,
            CreatedAt = DateTime.Now
        };

        _items.Add(item);
        return item;
    }
}
