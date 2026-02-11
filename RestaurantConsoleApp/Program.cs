using RestaurantConsoleApp.Models;
using RestaurantConsoleApp.Services;

Console.WriteLine("RESTORAN API - DEMO\n");
Console.WriteLine("========================================\n");

var service = new RestaurantService();

// TEST 1: GET - Barcha taomlarni olish
Console.WriteLine("TEST 1: GET - Barcha taomlar");
Console.WriteLine("----------------------------------------");

var allItems = await service.GetAllMenuItemsAsync();
foreach (var item in allItems)
{
    Console.WriteLine($"  - {item.Name} - {item.Price:N0} so'm ({item.Category})");
}
Console.WriteLine();

// TEST 2: GET - ID bo'yicha olish
Console.WriteLine("TEST 2: GET - ID bo'yicha");
Console.WriteLine("----------------------------------------");

var item1 = await service.GetMenuItemByIdAsync(1);
if (item1 != null)
{
    Console.WriteLine($"  ID: {item1.Id}");
    Console.WriteLine($"  Nomi: {item1.Name}");
    Console.WriteLine($"  Tavsif: {item1.Description}");
    Console.WriteLine($"  Narx: {item1.Price:N0} so'm");
    Console.WriteLine($"  Category: {item1.Category}");
    Console.WriteLine($"  Mavjud: {(item1.IsAvailable ? "Ha" : "Yo'q")}");
}
Console.WriteLine();

// TEST 3: POST - Yangi taom qo'shish
Console.WriteLine("TEST 3: POST - Yangi taom qo'shish");
Console.WriteLine("----------------------------------------");

var newItem = new MenuItem
{
    Name = "Manti",
    Description = "Bug'da pishirilgan manti",
    Price = 18000,
    Category = "Main",
    IsAvailable = true
};

var addedItem = await service.AddMenuItemAsync(newItem);
Console.WriteLine($"  Qo'shilgan taom:");
Console.WriteLine($"  ID: {addedItem.Id}");
Console.WriteLine($"  Nomi: {addedItem.Name}");
Console.WriteLine($"  Narx: {addedItem.Price:N0} so'm");
Console.WriteLine($"  Yaratilgan: {addedItem.CreatedAt}");
Console.WriteLine();

// TEST 4: GET - Yangi qo'shilgan taomni tekshirish
Console.WriteLine("TEST 4: GET - Yangi taom mavjudligini tekshirish");
Console.WriteLine("----------------------------------------");

var updatedList = await service.GetAllMenuItemsAsync();
Console.WriteLine($"  Jami taomlar: {updatedList.Count}");
Console.WriteLine("  Oxirgi qo'shilgan: " + updatedList.Last().Name);
Console.WriteLine();

// TEST 5: PARALLEL - Dashboard ma'lumotlari
Console.WriteLine("TEST 5: PARALLEL - Dashboard ma'lumotlari");
Console.WriteLine("----------------------------------------");

var (all, mains, apps) = await service.GetDashboardDataAsync();
Console.WriteLine($"  Jami taomlar: {all.Count}");
Console.WriteLine($"  Asosiy taomlar: {mains.Count}");
Console.WriteLine($"  Appetizer'lar: {apps.Count}");
Console.WriteLine();

// TEST 6: Error Handling
Console.WriteLine("TEST 6: Error Handling - Noto'g'ri ma'lumot");
Console.WriteLine("----------------------------------------");

try
{
    var invalidItem = new MenuItem
    {
        Name = "",
        Price = -1000,
        Category = "Main"
    };
    await service.AddMenuItemAsync(invalidItem);
}
catch (Exception ex)
{
    Console.WriteLine($"  Kutilgan xatolik: {ex.Message}");
}
Console.WriteLine();

// YAKUNIY STATISTIKA
Console.WriteLine("========================================");
Console.WriteLine("YAKUNIY STATISTIKA");
Console.WriteLine("========================================");

var finalItems = await service.GetAllMenuItemsAsync();
var avgPrice = finalItems.Average(i => i.Price);
var mostExpensive = finalItems.OrderByDescending(i => i.Price).First();
var cheapest = finalItems.OrderBy(i => i.Price).First();

Console.WriteLine($"  Jami taomlar: {finalItems.Count}");
Console.WriteLine($"  O'rtacha narx: {avgPrice:N0} so'm");
Console.WriteLine($"  Eng qimmati: {mostExpensive.Name} ({mostExpensive.Price:N0} so'm)");
Console.WriteLine($"  Eng arzoni: {cheapest.Name} ({cheapest.Price:N0} so'm)");

Console.WriteLine("\nBarcha testlar muvaffaqiyatli tugadi!");
