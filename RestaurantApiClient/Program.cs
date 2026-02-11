using RestaurantApiClient.Models;
using RestaurantApiClient.Services;

Console.WriteLine("RESTORAN API CLIENT - DEMO");
Console.WriteLine("========================================");
Console.WriteLine("API ishlab turganiga ishonch hosil qiling!");
Console.WriteLine("   http://localhost:5000");
Console.WriteLine("========================================\n");

var client = new RestaurantClient();

await Task.Delay(1000);

try
{
    // TEST 1: GET - Barcha taomlar
    Console.WriteLine("\nTEST 1: GET - Barcha taomlar");
    Console.WriteLine("----------------------------------------");

    var allItems = await client.GetAllMenuItemsAsync();

    if (allItems.Count > 0)
    {
        foreach (var item in allItems)
        {
            Console.WriteLine($"  - ID {item.Id}: {item.Name} - {item.Price:N0} so'm");
        }
    }

    // TEST 2: GET - Bitta taom
    Console.WriteLine("\nTEST 2: GET - Bitta taom (ID=1)");
    Console.WriteLine("----------------------------------------");

    var singleItem = await client.GetMenuItemByIdAsync(1);

    if (singleItem != null)
    {
        Console.WriteLine($"  Nomi: {singleItem.Name}");
        Console.WriteLine($"  Tavsif: {singleItem.Description}");
        Console.WriteLine($"  Narx: {singleItem.Price:N0} so'm");
        Console.WriteLine($"  Category: {singleItem.Category}");
    }

    // TEST 3: POST - Yangi taom qo'shish
    Console.WriteLine("\nTEST 3: POST - Yangi taom qo'shish");
    Console.WriteLine("----------------------------------------");

    var newItem = new CreateMenuItemRequest
    {
        Name = "Manti",
        Description = "Bug'da pishirilgan manti",
        Price = 18000,
        Category = "Main"
    };

    var createdItem = await client.CreateMenuItemAsync(newItem);

    if (createdItem != null)
    {
        Console.WriteLine($"  Yangi ID: {createdItem.Id}");
        Console.WriteLine($"  Nomi: {createdItem.Name}");
        Console.WriteLine($"  Yaratilgan: {createdItem.CreatedAt}");
    }

    // TEST 4: GET - Yangi listni ko'rish
    Console.WriteLine("\nTEST 4: GET - Yangilangan list");
    Console.WriteLine("----------------------------------------");

    var updatedList = await client.GetAllMenuItemsAsync();
    Console.WriteLine($"  Jami taomlar: {updatedList.Count}");

    // TEST 5: PARALLEL - Bir nechta item
    Console.WriteLine("\nTEST 5: PARALLEL - Bir nechta item yuklash");
    Console.WriteLine("----------------------------------------");

    var parallelItems = await client.GetMultipleItemsParallelAsync(1, 2, 3);
    Console.WriteLine($"  Yuklangan: {parallelItems.Count} ta item");

    // TEST 6: Error Handling - Topilmagan item
    Console.WriteLine("\nTEST 6: Error Handling - Yo'q ID");
    Console.WriteLine("----------------------------------------");

    var notFound = await client.GetMenuItemByIdAsync(9999);

    // TEST 7: Noto'g'ri ma'lumot POST qilish
    Console.WriteLine("\nTEST 7: Validatsiya xatosi");
    Console.WriteLine("----------------------------------------");

    var invalidItem = new CreateMenuItemRequest
    {
        Name = "",
        Price = -100,
        Category = "Main"
    };

    await client.CreateMenuItemAsync(invalidItem);
}
catch (Exception ex)
{
    Console.WriteLine($"\nKutilmagan xatolik: {ex.Message}");
    Console.WriteLine("API ishlab turganiga ishonch hosil qiling!");
}

Console.WriteLine("\n========================================");
Console.WriteLine("Barcha testlar tugadi!");
Console.WriteLine("========================================");
