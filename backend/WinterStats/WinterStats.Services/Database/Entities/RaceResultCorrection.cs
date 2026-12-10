namespace WinterStats.Services.Database.Entities;

public class RaceResultCorrection
{
    public int Id { get; set; }
    public int RaceResultId { get; set; }
    public CorrectionType CorrectionType { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    public int? DataSourceId { get; set; }

    public RaceResult RaceResult { get; set; } = null!;
    public DataSource? DataSource { get; set; }
}
