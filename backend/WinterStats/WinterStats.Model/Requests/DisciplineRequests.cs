using WinterStats.Model.Enums;
using WinterStats.Model.SearchObjects;

namespace WinterStats.Model.Requests;

public class DisciplineSearchObject : BaseSearchObject
{
    public string? Name { get; set; }
    public DisciplineVariant? Variant { get; set; }
}

public class DisciplineInsertRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public DisciplineVariant Variant { get; set; } = DisciplineVariant.Standard;
    public string? GoverningBodyCode { get; set; }
}

public class DisciplineUpdateRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public DisciplineVariant Variant { get; set; } = DisciplineVariant.Standard;
    public string? GoverningBodyCode { get; set; }
}
