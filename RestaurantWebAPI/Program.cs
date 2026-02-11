using RestaurantWebAPI.Data;
using RestaurantWebAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddSingleton<RestaurantDb>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// GET 1: Barcha taomlar
// URL: GET http://localhost:5000/api/menu
app.MapGet("/api/menu", async (RestaurantDb db) =>
{
    Console.WriteLine("GET /api/menu - Barcha taomlar so'raldi");

    var items = await db.GetAllAsync();
    Console.WriteLine($"[OK] {items.Count} ta taom qaytarildi");

    return Results.Ok(new
    {
        success = true,
        count = items.Count,
        data = items
    });
})
.WithName("GetAllMenuItems")
.WithOpenApi();

// GET 2: ID bo'yicha bitta taom
// URL: GET http://localhost:5000/api/menu/1
app.MapGet("/api/menu/{id:int}", async (int id, RestaurantDb db) =>
{
    Console.WriteLine($"GET /api/menu/{id} - ID bo'yicha so'raldi");

    var item = await db.GetByIdAsync(id);

    if (item == null)
    {
        Console.WriteLine($"[XATO] ID {id} topilmadi");
        return Results.NotFound(new
        {
            success = false,
            message = $"ID {id} topilmadi"
        });
    }

    Console.WriteLine($"[OK] Topildi: {item.Name}");

    return Results.Ok(new
    {
        success = true,
        data = item
    });
})
.WithName("GetMenuItemById")
.WithOpenApi();

// POST: Yangi taom qo'shish
// URL: POST http://localhost:5000/api/menu
app.MapPost("/api/menu", async (CreateMenuItemRequest request, RestaurantDb db) =>
{
    Console.WriteLine($"POST /api/menu - Yangi taom: {request.Name}");

    // Validatsiya
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        Console.WriteLine("[XATO] Validatsiya xatosi: Nom bo'sh");
        return Results.BadRequest(new
        {
            success = false,
            message = "Taom nomi bo'sh bo'lishi mumkin emas"
        });
    }

    if (request.Price <= 0)
    {
        Console.WriteLine("[XATO] Validatsiya xatosi: Noto'g'ri narx");
        return Results.BadRequest(new
        {
            success = false,
            message = "Narx musbat bo'lishi kerak"
        });
    }

    var newItem = await db.CreateAsync(request);
    Console.WriteLine($"[OK] Taom yaratildi! ID: {newItem.Id}");

    return Results.Created($"/api/menu/{newItem.Id}", new
    {
        success = true,
        message = "Taom muvaffaqiyatli qo'shildi",
        data = newItem
    });
})
.WithName("CreateMenuItem")
.WithOpenApi();

// ROOT - API haqida ma'lumot
app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        api = "Restaurant Menu API",
        version = "1.0",
        endpoints = new
        {
            getAllItems = "GET /api/menu",
            getItemById = "GET /api/menu/{id}",
            createItem = "POST /api/menu"
        },
        swagger = "/swagger"
    });
});

Console.WriteLine("RESTORAN API ishga tushmoqda...");
Console.WriteLine("URL: http://localhost:5000");
Console.WriteLine("Swagger: http://localhost:5000/swagger");
Console.WriteLine("========================================\n");

app.Run();
