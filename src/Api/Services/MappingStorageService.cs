using System.Text.Json;
using Api.Models;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Api.Services;

public class MappingStorageService : IMappingStorageService
{
    private readonly BlobContainerClient _container;
    private readonly ILogger<MappingStorageService> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public MappingStorageService(IConfiguration config, ILogger<MappingStorageService> logger)
    {
        _logger = logger;
        var connectionString = config["Storage__ConnectionString"]!;
        var containerName = config["Storage__ContainerName"] ?? "mappings";
        _container = new BlobContainerClient(connectionString, containerName);
        _container.CreateIfNotExists();
    }

    public async Task<List<MappingDefinition>> GetAllAsync()
    {
        var mappings = new List<MappingDefinition>();
        await foreach (var blob in _container.GetBlobsAsync())
        {
            if (!blob.Name.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                continue;

            var blobClient = _container.GetBlobClient(blob.Name);
            var content = await blobClient.DownloadContentAsync();
            var mapping = JsonSerializer.Deserialize<MappingDefinition>(
                content.Value.Content.ToString(), JsonOptions);

            if (mapping != null)
                mappings.Add(mapping);
        }

        return mappings.OrderByDescending(m => m.UpdatedAt).ToList();
    }

    public async Task<MappingDefinition?> GetByIdAsync(string id)
    {
        var blobClient = _container.GetBlobClient($"{id}.json");

        if (!await blobClient.ExistsAsync())
            return null;

        var content = await blobClient.DownloadContentAsync();
        return JsonSerializer.Deserialize<MappingDefinition>(
            content.Value.Content.ToString(), JsonOptions);
    }

    public async Task<MappingDefinition> SaveAsync(MappingDefinition mapping)
    {
        if (string.IsNullOrEmpty(mapping.Id))
            mapping.Id = Guid.NewGuid().ToString();

        mapping.UpdatedAt = DateTime.UtcNow;

        var json = JsonSerializer.Serialize(mapping, JsonOptions);
        var blobClient = _container.GetBlobClient($"{mapping.Id}.json");

        await blobClient.UploadAsync(
            BinaryData.FromString(json),
            new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = "application/json" }
            });

        _logger.LogInformation("Saved mapping {Id}: {Name}", mapping.Id, mapping.Name);
        return mapping;
    }

    public async Task DeleteAsync(string id)
    {
        var blobClient = _container.GetBlobClient($"{id}.json");
        await blobClient.DeleteIfExistsAsync();
        _logger.LogInformation("Deleted mapping {Id}", id);
    }
}
