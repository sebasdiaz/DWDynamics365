using System.Net.Http.Json;
using Client.Models;

namespace Client.Services;

public class ApiService
{
    private readonly HttpClient _http;

    public ApiService(HttpClient http)
    {
        _http = http;
    }

    private async Task<T> GetJsonAsync<T>(string url) where T : new()
    {
        var response = await _http.GetAsync(url);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"API returned {(int)response.StatusCode} {response.ReasonPhrase}");

        var contentType = response.Content.Headers.ContentType?.MediaType ?? "";
        if (!contentType.Contains("json"))
        {
            var preview = await response.Content.ReadAsStringAsync();
            if (preview.TrimStart().StartsWith('<'))
                throw new InvalidOperationException(
                    "API returned HTML instead of JSON. Ensure the Azure Functions API is running.");
            throw new InvalidOperationException(
                $"API returned unexpected content type '{contentType}'");
        }

        return await response.Content.ReadFromJsonAsync<T>() ?? new T();
    }

    // F&O Metadata
    public async Task<List<EntityInfo>> GetFnoEntitiesAsync()
    {
        return await GetJsonAsync<List<EntityInfo>>("api/fno/entities");
    }

    public async Task<List<FieldInfo>> GetFnoFieldsAsync(string entityName)
    {
        return await GetJsonAsync<List<FieldInfo>>($"api/fno/fields/{entityName}");
    }

    // Dataverse Metadata
    public async Task<List<EntityInfo>> GetDataverseEntitiesAsync()
    {
        return await GetJsonAsync<List<EntityInfo>>("api/dv/entities");
    }

    public async Task<List<FieldInfo>> GetDataverseFieldsAsync(string entityName)
    {
        return await GetJsonAsync<List<FieldInfo>>($"api/dv/fields/{entityName}");
    }

    // Mappings
    public async Task<List<MappingDefinition>> GetMappingsAsync()
    {
        return await GetJsonAsync<List<MappingDefinition>>("api/mappings");
    }

    public async Task<MappingDefinition?> GetMappingAsync(string id)
    {
        return await GetJsonAsync<MappingDefinition>($"api/mappings/{id}");
    }

    public async Task<MappingDefinition> SaveMappingAsync(MappingDefinition mapping)
    {
        var response = await _http.PostAsJsonAsync("api/mappings", mapping);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<MappingDefinition>())!;
    }

    public async Task DeleteMappingAsync(string id)
    {
        var response = await _http.DeleteAsync($"api/mappings/{id}");
        response.EnsureSuccessStatusCode();
    }
}
