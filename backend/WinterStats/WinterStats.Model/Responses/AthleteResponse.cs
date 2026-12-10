
namespace WinterStats.Model.Responses;

public class AthleteResponse
{
    public int Id { get; set; }
    public int CountryId { get; set; }
    public string CountryName { get; set; } = string.Empty;
    public int? NationalFederationId { get; set; }
    public string? NationalFederationName { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool IsActive { get; set; }
}
