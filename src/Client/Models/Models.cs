namespace Client.Models;

public class EntityInfo
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Source { get; set; } = string.Empty;
}

public class FieldInfo
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public bool IsKey { get; set; }
    public bool IsRequired { get; set; }
    public int? MaxLength { get; set; }
    public string? Description { get; set; }
}

public class MappingDefinition
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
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
