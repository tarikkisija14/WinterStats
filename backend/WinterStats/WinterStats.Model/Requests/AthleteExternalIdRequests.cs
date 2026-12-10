using WinterStats.Model.Enums;

namespace WinterStats.Model.Requests;

public class AthleteExternalIdSearchObject : BaseSearchObject
{
    public int? AthleteId { get; set; }
    public ExternalIdProvider? Provider { get; set; }
}

public class AthleteExternalIdInsertRequest
{
    public int AthleteId { get; set; }
    public ExternalIdProvider Provider { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public DateOnly? ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
}

public class AthleteExternalIdUpdateRequest
{
    public string ExternalId { get; set; } = string.Empty;
    public DateOnly? ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
}
