namespace WinterStats.Services.Database.Entities;

public class RaceNcMetadata
{
    public int Id { get; set; }
    public int RaceId { get; set; }
    public NcFormat Format { get; set; }
    public int? XcDistanceM { get; set; }
    public XcTechnique XcTechnique { get; set; } = XcTechnique.Freestyle;
    public int? NumberOfJumpRounds { get; set; }
    public int? JumpHillId { get; set; }

    public Race Race { get; set; } = null!;
    public Hill? JumpHill { get; set; }
}
