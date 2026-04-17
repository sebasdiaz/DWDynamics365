using Api.Models;

namespace Api.Services;

public interface IMappingStorageService
{
    Task<List<MappingDefinition>> GetAllAsync();
    Task<MappingDefinition?> GetByIdAsync(string id);
    Task<MappingDefinition> SaveAsync(MappingDefinition mapping);
    Task DeleteAsync(string id);
}
