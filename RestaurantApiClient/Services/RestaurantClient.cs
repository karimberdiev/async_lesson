using System.Net.Http.Json;
using RestaurantApiClient.Models;

namespace RestaurantApiClient.Services;

public class RestaurantClient
{
    private static readonly HttpClient _httpClient = new HttpClient
    {
        BaseAddress = new Uri("http://localhost:5000/"),
        Timeout = TimeSpan.FromSeconds(30)
    };

    public RestaurantClient()
    {
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "RestaurantClient/1.0");
    }

    // GET 1: Barcha taomlarni olish
    public async Task<List<MenuItem>> GetAllMenuItemsAsync()
    {
        try
        {
            Console.WriteLine("GET request: /api/menu");

            var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<MenuItem>>>("api/menu");

            if (response?.Success == true)
            {
                Console.WriteLine($"[OK] {response.Count} ta taom olindi");
                return response.Data ?? new List<MenuItem>();
            }

            Console.WriteLine("[XATO] Response noto'g'ri");
            return new List<MenuItem>();
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"[XATO] Network xatolik: {ex.Message}");
            return new List<MenuItem>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[XATO] {ex.Message}");
            return new List<MenuItem>();
        }
    }

    // GET 2: ID bo'yicha bitta taom
    public async Task<MenuItem?> GetMenuItemByIdAsync(int id)
    {
        try
        {
            Console.WriteLine($"GET request: /api/menu/{id}");

            var response = await _httpClient.GetFromJsonAsync<ApiResponse<MenuItem>>($"api/menu/{id}");

            if (response?.Success == true)
            {
                Console.WriteLine($"[OK] Topildi: {response.Data?.Name}");
                return response.Data;
            }

            Console.WriteLine($"[XATO] ID {id} topilmadi");
            return null;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"[XATO] Network xatolik: {ex.Message}");
            return null;
        }
    }

    // POST: Yangi taom qo'shish
    public async Task<MenuItem?> CreateMenuItemAsync(CreateMenuItemRequest request)
    {
        try
        {
            Console.WriteLine($"POST request: /api/menu");
            Console.WriteLine($"   Taom: {request.Name}");

            var response = await _httpClient.PostAsJsonAsync("api/menu", request);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<MenuItem>>();
                Console.WriteLine($"[OK] Yaratildi! ID: {result?.Data?.Id}");
                return result?.Data;
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[XATO] ({response.StatusCode}): {error}");
                return null;
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"[XATO] Network xatolik: {ex.Message}");
            return null;
        }
    }

    // Parallel ravishda bir nechta item olish
    public async Task<List<MenuItem>> GetMultipleItemsParallelAsync(params int[] ids)
    {
        Console.WriteLine($"PARALLEL: {ids.Length} ta item parallel yuklanmoqda...");

        var tasks = new List<Task<MenuItem?>>();
        foreach (var id in ids)
        {
            tasks.Add(GetMenuItemByIdAsync(id));
        }

        var results = await Task.WhenAll(tasks);

        var validResults = results.Where(r => r != null).Cast<MenuItem>().ToList();

        Console.WriteLine($"[OK] {validResults.Count} ta item yuklandi");
        return validResults;
    }

    // Timeout bilan request
    public async Task<MenuItem?> GetWithTimeoutAsync(int id, int timeoutSeconds = 5)
    {
        try
        {
            Console.WriteLine($"Timeout {timeoutSeconds}s bilan request...");

            var getTask = GetMenuItemByIdAsync(id);
            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(timeoutSeconds));

            var completedTask = await Task.WhenAny(getTask, timeoutTask);

            if (completedTask == timeoutTask)
            {
                Console.WriteLine("[XATO] Timeout! Juda uzoq kutdi");
                return null;
            }

            return await getTask;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[XATO] {ex.Message}");
            return null;
        }
    }
}
