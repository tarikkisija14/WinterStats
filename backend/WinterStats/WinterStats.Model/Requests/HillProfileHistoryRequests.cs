
namespace WinterStats.Model.Requests;

public class HillProfileHistorySearchObject : BaseSearchObject
{
    public int? HillId { get; set; }
}

public class HillProfileHistoryInsertRequest
{
    public int HillId { get; set; }
    public DateOnly ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    public decimal HillSize { get; set; }
    public decimal KPoint { get; set; }
    public decimal? MeterValue { get; set; }
    public decimal? GateFactorK { get; set; }
    public decimal? WindFactorK { get; set; }
    public string? HomologationNumber { get; set; }
    public string? Notes { get; set; }
}

public class HillProfileHistoryUpdateRequest
{
    public DateOnly ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    public decimal HillSize { get; set; }
    public decimal KPoint { get; set; }
    public decimal? MeterValue { get; set; }
    public decimal? GateFactorK { get; set; }
    public decimal? WindFactorK { get; set; }
    public string? HomologationNumber { get; set; }
    public string? Notes { get; set; }
}
