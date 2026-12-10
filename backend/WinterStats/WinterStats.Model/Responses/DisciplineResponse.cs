using WinterStats.Model.Enums;

namespace WinterStats.Model.Responses;

public class DisciplineResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public DisciplineVariant Variant { get; set; }
    public string? GoverningBodyCode { get; set; }
}
