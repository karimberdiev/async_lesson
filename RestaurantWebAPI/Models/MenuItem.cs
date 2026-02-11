namespace RestaurantWebAPI.Models;

public record MenuItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public string Category { get; set; } = "";
    public bool IsAvailable { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}

public record CreateMenuItemRequest
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public string Category { get; set; } = "";
}
