using Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Api.Functions;

public class FnoMetadataFunctions
{
    private readonly IFnoMetadataService _fnoService;
    private readonly ILogger<FnoMetadataFunctions> _logger;

    public FnoMetadataFunctions(IFnoMetadataService fnoService, ILogger<FnoMetadataFunctions> logger)
    {
        _fnoService = fnoService;
        _logger = logger;
    }

    [Function("GetFnoEntities")]
    public async Task<IActionResult> GetEntities(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "fno/entities")] HttpRequest req)
    {
        try
        {
            var entities = await _fnoService.GetEntitiesAsync();
            return new OkObjectResult(entities);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching F&O entities");
            return new ObjectResult(new { error = "Failed to fetch F&O entities", details = ex.Message })
            {
                StatusCode = 500
            };
        }
    }

    [Function("GetFnoFields")]
    public async Task<IActionResult> GetFields(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "fno/fields/{entityName}")] HttpRequest req,
        string entityName)
    {
        try
        {
            var fields = await _fnoService.GetFieldsAsync(entityName);
            if (fields.Count == 0)
                return new NotFoundObjectResult(new { error = $"Entity '{entityName}' not found in F&O" });

            return new OkObjectResult(fields);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching F&O fields for {Entity}", entityName);
            return new ObjectResult(new { error = $"Failed to fetch fields for {entityName}", details = ex.Message })
            {
                StatusCode = 500
            };
        }
    }
}
