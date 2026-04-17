using System.Xml.Linq;
using Api.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;

namespace Api.Services;

public class FnoMetadataService : IFnoMetadataService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _config;
    private readonly ILogger<FnoMetadataService> _logger;
    private string? _cachedToken;
    private DateTimeOffset _tokenExpiry = DateTimeOffset.MinValue;

    private static readonly XNamespace Edmx = "http://docs.oasis-open.org/odata/ns/edmx";
    private static readonly XNamespace Edm = "http://docs.oasis-open.org/odata/ns/edm";

    public FnoMetadataService(
        IHttpClientFactory httpClientFactory,
        IConfiguration config,
        ILogger<FnoMetadataService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _config = config;
        _logger = logger;
    }

    private async Task<string> GetAccessTokenAsync()
    {
        if (_cachedToken != null && DateTimeOffset.UtcNow < _tokenExpiry)
            return _cachedToken;

        var baseUrl = _config["FnO__BaseUrl"]!.TrimEnd('/');
        var tenantId = _config["FnO__TenantId"]!;
        var clientId = _config["FnO__ClientId"]!;
        var clientSecret = _config["FnO__ClientSecret"]!;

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
        var baseUrl = _config["FnO__BaseUrl"]!.TrimEnd('/');
        var token = await GetAccessTokenAsync();

        var client = _httpClientFactory.CreateClient("FnO");
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        _logger.LogInformation("Fetching F&O metadata from {Url}", baseUrl);

        var response = await client.GetAsync($"{baseUrl}/data/$metadata");
        response.EnsureSuccessStatusCode();

        var xml = await response.Content.ReadAsStringAsync();
        var doc = XDocument.Parse(xml);

        var entities = new List<EntityInfo>();

        var entityTypes = doc.Descendants(Edm + "EntityType");
        foreach (var et in entityTypes)
        {
            var name = et.Attribute("Name")?.Value;
            if (string.IsNullOrEmpty(name)) continue;

            entities.Add(new EntityInfo
            {
                Name = name,
                DisplayName = name,
                Description = null,
                Source = "FnO"
            });
        }

        _logger.LogInformation("Found {Count} F&O entities", entities.Count);
        return entities.OrderBy(e => e.Name).ToList();
    }

    public async Task<List<FieldInfo>> GetFieldsAsync(string entityName)
    {
        var baseUrl = _config["FnO__BaseUrl"]!.TrimEnd('/');
        var token = await GetAccessTokenAsync();

        var client = _httpClientFactory.CreateClient("FnO");
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync($"{baseUrl}/data/$metadata");
        response.EnsureSuccessStatusCode();

        var xml = await response.Content.ReadAsStringAsync();
        var doc = XDocument.Parse(xml);

        var entityType = doc.Descendants(Edm + "EntityType")
            .FirstOrDefault(e => string.Equals(
                e.Attribute("Name")?.Value, entityName, StringComparison.OrdinalIgnoreCase));

        if (entityType == null)
            return new List<FieldInfo>();

        var keyNames = entityType.Descendants(Edm + "PropertyRef")
            .Select(p => p.Attribute("Name")?.Value)
            .Where(n => n != null)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var fields = new List<FieldInfo>();
        foreach (var prop in entityType.Elements(Edm + "Property"))
        {
            var name = prop.Attribute("Name")?.Value;
            var type = prop.Attribute("Type")?.Value ?? "Edm.String";
            var nullable = prop.Attribute("Nullable")?.Value;

            if (string.IsNullOrEmpty(name)) continue;

            int? maxLength = null;
            if (int.TryParse(prop.Attribute("MaxLength")?.Value, out var ml))
                maxLength = ml;

            fields.Add(new FieldInfo
            {
                Name = name,
                DisplayName = name,
                DataType = SimplifyEdmType(type),
                IsKey = keyNames.Contains(name),
                IsRequired = nullable == "false",
                MaxLength = maxLength
            });
        }

        return fields.OrderBy(f => f.Name).ToList();
    }

    private static string SimplifyEdmType(string edmType)
    {
        return edmType switch
        {
            "Edm.String" => "String",
            "Edm.Int32" => "Int32",
            "Edm.Int64" => "Int64",
            "Edm.Decimal" => "Decimal",
            "Edm.Double" => "Double",
            "Edm.Boolean" => "Boolean",
            "Edm.DateTimeOffset" => "DateTimeOffset",
            "Edm.Date" => "Date",
            "Edm.Guid" => "Guid",
            "Edm.Binary" => "Binary",
            _ => edmType.Replace("Edm.", "")
        };
    }
}
