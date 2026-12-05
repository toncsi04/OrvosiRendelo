using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Contracts;

namespace BlazorApp.Services;

public class OrvosApiClient(HttpClient http)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    // --- BETEGEK ---
    public async Task<List<BetegDto>> GetBetegekAsync() =>
        await http.GetFromJsonAsync<List<BetegDto>>("api/betegek", JsonOptions) ?? [];

    public async Task CreateBetegAsync(CreateBetegRequestDto dto)
    {
        var response = await http.PostAsJsonAsync("api/betegek", dto, JsonOptions);
        await EnsureSuccessOrThrowMessageAsync(response);
    }

    public async Task UpdateBetegAsync(string tajSzam, UpdateBetegRequestDto dto)
    {
        var response = await http.PutAsJsonAsync($"api/betegek/{tajSzam}", dto, JsonOptions);
        await EnsureSuccessOrThrowMessageAsync(response);
    }

    public async Task DeleteBetegAsync(string tajSzam)
    {
        var response = await http.DeleteAsync($"api/betegek/{tajSzam}");
        await EnsureSuccessOrThrowMessageAsync(response);
    }

    // --- VIZSGÁLATOK ---
    public async Task<List<VizsgalatDto>> GetVizsgalatokAsync() =>
        await http.GetFromJsonAsync<List<VizsgalatDto>>("api/vizsgalatok", JsonOptions) ?? [];

    public async Task CreateVizsgalatAsync(CreateVizsgalatRequestDto dto)
    {
        var response = await http.PostAsJsonAsync("api/vizsgalatok", dto, JsonOptions);
        await EnsureSuccessOrThrowMessageAsync(response);
    }

    public async Task UpdateVizsgalatAsync(Guid id, UpdateVizsgalatRequestDto dto)
    {
        var response = await http.PutAsJsonAsync($"api/vizsgalatok/{id}", dto, JsonOptions);
        await EnsureSuccessOrThrowMessageAsync(response);
    }

    public async Task DeleteVizsgalatAsync(Guid id)
    {
        var response = await http.DeleteAsync($"api/vizsgalatok/{id}");
        await EnsureSuccessOrThrowMessageAsync(response);
    }

    // Szerveroldali ProblemDetails hibaüzenet kiolvasása (pl. duplikált TAJ, visszalépő státusz)
    private static async Task EnsureSuccessOrThrowMessageAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;

        var content = await response.Content.ReadAsStringAsync();
        try
        {
            using var doc = JsonDocument.Parse(content);
            if (doc.RootElement.TryGetProperty("detail", out var detail) &&
                !string.IsNullOrWhiteSpace(detail.GetString()))
            {
                throw new Exception(detail.GetString());
            }
        }
        catch (JsonException) { }

        throw new Exception($"Szerverhiba ({(int)response.StatusCode}): {content}");
    }
}