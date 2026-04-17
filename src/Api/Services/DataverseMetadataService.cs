using System.Net.Http.Headers;
using System.Text.Json;
using Api.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;

namespace Api.Services;

public class DataverseMetadataService : IDataverseMetadataService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _config;
    private readonly ILogger<DataverseMetadataService> _logger;
    private string? _cachedToken;
    private DateTimeOffset _tokenExpiry = DateTimeOffset.MinValue;

    public DataverseMetadataService(
        IHttpClientFactory httpClientFactory,
        IConfiguration config,
        ILogger<DataverseMetadataService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _config = config;
        _logger = logger;
    }

    private async Task<string> GetAccessTokenAsync()
    {
        if (_cachedToken != null && DateTimeOffset.UtcNow < _tokenExpiry)
            return _cachedToken;

        var baseUrl = _config["Dataverse__BaseUrl"]!.TrimEnd('/');
        var tenantId = _config["Dataverse__TenantId"]!;
        var clientId = _config["Dataverse__ClientId"]!;
        var clientSecret = _config["Dataverse__ClientSecret"]!;

        var app = ConfidentialClientApplicationBuilder
            .Create(clientId)
            .WithClientSecret(clientSecret)
            .WithAuthority($"https://login.microsoftonline.com/{tenantId}")
            .Build();

        var result = await app.AcquireTokenForClient(new[] { $"{baseUrl}/.default" })
            .ExecuteAsync();

        _cachedToken = result.AccessToken;
        _tokenExpiry = result.ExpiresOn.AddMinutes(-5);
        return _cachedToken;
    }

    public async Task<List<EntityInfo>> GetEntitiesAsync()
    {
        var baseUrl = _config["Dataverse__BaseUrl"]!.TrimEnd('/');
        var token = await GetAccessTokenAsync();

        var client = _httpClientFactory.CreateClient("Dataverse");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        client.DefaultRequestHeaders.Add("OData-MaxVersion", "4.0");
        client.DefaultRequestHeaders.Add("OData-Version", "4.0");

        _logger.LogInformation("Fetching Dataverse entity definitions from {Url}", baseUrl);

        var url = $"{baseUrl}/api/data/v9.2/EntityDefinitions?$select=LogicalName,DisplayName,Description,IsCustomEntity";
        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        var entities = new List<EntityInfo>();
        foreach (var item in doc.RootElement.GetProperty("value").EnumerateArray())
        {
            var logicalName = item.GetProperty("LogicalName").GetString() ?? "";
            var displayName = GetLocalizedLabel(item, "DisplayName") ?? logicalName;
            var description = GetLocalizedLabel(item, "Description");

            entities.Add(new EntityInfo
            {
                Name = logicalName,
                DisplayName = displayName,
                Description = description,
                Source = "Dataverse"
            });
        }

        _logger.LogInformation("Found {Count} Dataverse entities", entities.Count);
        return entities.OrderBy(e => e.DisplayName).ToList();
    }

    public async Task<List<FieldInfo>> GetFieldsAsync(string entityName)
    {
        var baseUrl = _config["Dataverse__BaseUrl"]!.TrimEnd('/');
        var token = await GetAccessTokenAsync();

        var client = _httpClientFactory.CreateClient("Dataverse");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        client.DefaultRequestHeaders.Add("OData-MaxVersion", "4.0");
        client.DefaultRequestHeaders.Add("OData-Version", "4.0");

        var url = $"{baseUrl}/api/data/v9.2/EntityDefinitions(LogicalName='{Uri.EscapeDataString(entityName)}')/Attributes" +
                  "?$select=LogicalName,DisplayName,AttributeType,IsValidForCreate,MaxLength,IsPrimaryId,RequiredLevel";

        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        var fields = new List<FieldInfo>();
        foreach (var item in doc.RootElement.GetProperty("value").EnumerateArray())
        {
            var logicalName = item.GetProperty("LogicalName").GetString() ?? "";
            var displayName = GetLocalizedLabel(item, "DisplayName") ?? logicalName;
            var attrType = item.GetProperty("AttributeType").GetString() ?? "String";

            var isPrimaryId = false;
            if (item.TryGetProperty("IsPrimaryId", out var pkProp))
                isPrimaryId = pkProp.GetBoolean();

            var isRequired = false;
            if (item.TryGetProperty("RequiredLevel", out var reqProp) &&
                reqProp.TryGetProperty("Value", out var reqVal))
            {
                isRequired = reqVal.GetString() == "ApplicationRequired" ||
                             reqVal.GetString() == "SystemRequired";
            }

            int? maxLength = null;
            if (item.TryGetProperty("MaxLength", out var mlProp) &&
                mlProp.ValueKind == JsonValueKind.Number)
            {
                maxLength = mlProp.GetInt32();
            }

            fields.Add(new FieldInfo
            {
                Name = logicalName,
                DisplayName = displayName,
                DataType = attrType,
                IsKey = isPrimaryId,
                IsRequired = isRequired,
                MaxLength = maxLength
            });
        }

        return fields.OrderBy(f => f.Name).ToList();
    }

    private static string? GetLocalizedLabel(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var displayProp))
            return null;
        if (!displayProp.TryGetProperty("UserLocalizedLabel", out var localProp))
            return null;
        if (localProp.ValueKind == JsonValueKind.Null)
            return null;
        if (!localProp.TryGetProperty("Label", out var labelProp))
            return null;
        return labelProp.GetString();
    }
}
