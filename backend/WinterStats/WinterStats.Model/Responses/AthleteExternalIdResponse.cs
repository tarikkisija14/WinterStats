using WinterStats.Model.Enums;

namespace WinterStats.Model.Responses;

public class AthleteExternalIdResponse
{
    public int Id { get; set; }
    public int AthleteId { get; set; }
    public ExternalIdProvider Provider { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public DateOnly? ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
}
