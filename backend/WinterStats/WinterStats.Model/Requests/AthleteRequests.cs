
namespace WinterStats.Model.Requests;

public class AthleteSearchObject : BaseSearchObject
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public int? CountryId { get; set; }
    public Gender? Gender { get; set; }
    public bool? IsActive { get; set; }
}

public class AthleteInsertRequest
{
    public int CountryId { get; set; }
    public int? NationalFederationId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
}

public class AthleteUpdateRequest
{
    public int CountryId { get; set; }
    public int? NationalFederationId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
}
