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

    // F&O Metadata
    public async Task<List<EntityInfo>> GetFnoEntitiesAsync()
    {
        return await _http.GetFromJsonAsync<List<EntityInfo>>("api/fno/entities") ?? new();
    }

    public async Task<List<FieldInfo>> GetFnoFieldsAsync(string entityName)
    {
        return await _http.GetFromJsonAsync<List<FieldInfo>>($"api/fno/fields/{entityName}") ?? new();
    }

    // Dataverse Metadata
    public async Task<List<EntityInfo>> GetDataverseEntitiesAsync()
    {
        return await _http.GetFromJsonAsync<List<EntityInfo>>("api/dv/entities") ?? new();
    }

    public async Task<List<FieldInfo>> GetDataverseFieldsAsync(string entityName)
    {
        return await _http.GetFromJsonAsync<List<FieldInfo>>($"api/dv/fields/{entityName}") ?? new();
    }

    // Mappings
    public async Task<List<MappingDefinition>> GetMappingsAsync()
    {
        return await _http.GetFromJsonAsync<List<MappingDefinition>>("api/mappings") ?? new();
    }

    public async Task<MappingDefinition?> GetMappingAsync(string id)
    {
        return await _http.GetFromJsonAsync<MappingDefinition>($"api/mappings/{id}");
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
