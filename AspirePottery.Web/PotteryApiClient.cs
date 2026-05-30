using System.Net.Http.Json;

namespace AspirePottery.Web;

// ---------------------------------------------------------------------------
// Shared DTOs (mirror the API's shape)
// ---------------------------------------------------------------------------

public enum PotteryStatus { Greenware, Bisque, Glazed, Fired, ReadyForPickup, Complete }

public class PotteryItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string ClayType { get; set; } = "";
    public PotteryStatus Status { get; set; }
    public string ArtistName { get; set; } = "";
    public string? ContactPhone { get; set; }
    public string? PictureBlobName { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class KilnFiringSummary
{
    public int Id { get; set; }
    public DateTime FiringDate { get; set; }
    public int TemperatureFahrenheit { get; set; }
    public string FiringType { get; set; } = "";
    public string? Notes { get; set; }
    public int PieceCount { get; set; }
    public List<int> PotteryItemIds { get; set; } = [];
}

public record KilnFiringRequest(
    DateTime FiringDate,
    int TemperatureFahrenheit,
    string FiringType,
    string? Notes,
    List<int> PotteryItemIds);

// ---------------------------------------------------------------------------
// Typed HTTP client
// ---------------------------------------------------------------------------

public class PotteryApiClient(HttpClient http)
{
    // Pottery
    public Task<PotteryItem[]?> GetPotteryAsync() =>
        http.GetFromJsonAsync<PotteryItem[]>("/pottery");

    public Task<PotteryItem?> GetPotteryItemAsync(int id) =>
        http.GetFromJsonAsync<PotteryItem>($"/pottery/{id}");

    public async Task<PotteryItem?> CreatePotteryItemAsync(PotteryItem item)
    {
        var response = await http.PostAsJsonAsync("/pottery", item);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PotteryItem>();
    }

    public async Task UpdatePotteryItemAsync(int id, PotteryItem item)
    {
        var response = await http.PutAsJsonAsync($"/pottery/{id}", item);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeletePotteryItemAsync(int id)
    {
        var response = await http.DeleteAsync($"/pottery/{id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task UploadPictureAsync(int id, Stream imageStream, string fileName, string contentType)
    {
        var content = new MultipartFormDataContent();
        var streamContent = new StreamContent(imageStream);
        streamContent.Headers.ContentType = new(contentType);
        content.Add(streamContent, "file", fileName);
        var response = await http.PostAsync($"/pottery/{id}/picture", content);
        response.EnsureSuccessStatusCode();
    }

    public Task<Stream> GetPictureStreamAsync(int id) =>
        http.GetStreamAsync($"/pottery/{id}/picture");

    public async Task DeletePictureAsync(int id)
    {
        var response = await http.DeleteAsync($"/pottery/{id}/picture");
        response.EnsureSuccessStatusCode();
    }

    // Kiln firings
    public Task<KilnFiringSummary[]?> GetKilnFiringsAsync() =>
        http.GetFromJsonAsync<KilnFiringSummary[]>("/kiln");

    public Task<KilnFiringSummary?> GetKilnFiringAsync(int id) =>
        http.GetFromJsonAsync<KilnFiringSummary>($"/kiln/{id}");

    public async Task CreateKilnFiringAsync(KilnFiringRequest request)
    {
        var response = await http.PostAsJsonAsync("/kiln", request);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateKilnFiringAsync(int id, KilnFiringRequest request)
    {
        var response = await http.PutAsJsonAsync($"/kiln/{id}", request);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteKilnFiringAsync(int id)
    {
        var response = await http.DeleteAsync($"/kiln/{id}");
        response.EnsureSuccessStatusCode();
    }
}
