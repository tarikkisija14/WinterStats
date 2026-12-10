namespace WinterStats.Services.Database.Entities;

public class HillProfileHistory
{
    public int Id { get; set; }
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

    public Hill Hill { get; set; } = null!;
}
