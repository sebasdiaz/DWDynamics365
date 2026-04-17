namespace Api.Models;

public class MappingDefinition
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public EntityReference FnoEntity { get; set; } = new();
    public EntityReference DataverseEntity { get; set; } = new();
    public List<FieldMapping> FieldMappings { get; set; } = new();
}

public class EntityReference
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}

public class FieldMapping
{
    public string FnoField { get; set; } = string.Empty;
    public string FnoFieldType { get; set; } = string.Empty;
    public string DataverseField { get; set; } = string.Empty;
    public string DataverseFieldType { get; set; } = string.Empty;
    public string TransformType { get; set; } = "Direct";
}
