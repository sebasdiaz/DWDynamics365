using Api.Models;
using Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Api.Functions;

public class MappingFunctions
{
    private readonly IMappingStorageService _mappingService;
    private readonly ILogger<MappingFunctions> _logger;

    public MappingFunctions(IMappingStorageService mappingService, ILogger<MappingFunctions> logger)
    {
        _mappingService = mappingService;
        _logger = logger;
    }

    [Function("GetMappings")]
    public async Task<IActionResult> GetAll(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "mappings")] HttpRequest req)
    {
        try
        {
            var mappings = await _mappingService.GetAllAsync();
            return new OkObjectResult(mappings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching mappings");
            return new ObjectResult(new { error = "Failed to fetch mappings", details = ex.Message })
            {
                StatusCode = 500
            };
        }
    }

    [Function("GetMappingById")]
    public async Task<IActionResult> GetById(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "mappings/{id}")] HttpRequest req,
        string id)
    {
        try
        {
            var mapping = await _mappingService.GetByIdAsync(id);
            if (mapping == null)
                return new NotFoundObjectResult(new { error = $"Mapping '{id}' not found" });

            return new OkObjectResult(mapping);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching mapping {Id}", id);
            return new ObjectResult(new { error = $"Failed to fetch mapping {id}", details = ex.Message })
            {
                StatusCode = 500
            };
        }
    }

    [Function("SaveMapping")]
    public async Task<IActionResult> Save(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "mappings")] HttpRequest req)
    {
        try
        {
            var mapping = await req.ReadFromJsonAsync<MappingDefinition>();
            if (mapping == null)
                return new BadRequestObjectResult(new { error = "Invalid mapping data" });

            if (string.IsNullOrWhiteSpace(mapping.Name))
                return new BadRequestObjectResult(new { error = "Mapping name is required" });

            if (string.IsNullOrWhiteSpace(mapping.FnoEntity?.Name))
                return new BadRequestObjectResult(new { error = "F&O entity is required" });

            if (string.IsNullOrWhiteSpace(mapping.DataverseEntity?.Name))
                return new BadRequestObjectResult(new { error = "Dataverse entity is required" });

            var saved = await _mappingService.SaveAsync(mapping);
            return new OkObjectResult(saved);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving mapping");
            return new ObjectResult(new { error = "Failed to save mapping", details = ex.Message })
            {
                StatusCode = 500
            };
        }
    }

    [Function("DeleteMapping")]
    public async Task<IActionResult> Delete(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "mappings/{id}")] HttpRequest req,
        string id)
    {
        try
        {
            var existing = await _mappingService.GetByIdAsync(id);
            if (existing == null)
                return new NotFoundObjectResult(new { error = $"Mapping '{id}' not found" });

            await _mappingService.DeleteAsync(id);
            return new OkObjectResult(new { message = $"Mapping '{id}' deleted" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting mapping {Id}", id);
            return new ObjectResult(new { error = $"Failed to delete mapping {id}", details = ex.Message })
            {
                StatusCode = 500
            };
        }
    }
}
