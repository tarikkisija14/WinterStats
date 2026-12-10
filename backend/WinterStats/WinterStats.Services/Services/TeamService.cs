using Microsoft.EntityFrameworkCore;
using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class TeamService
    : BaseCRUDService<Team, TeamResponse, TeamSearchObject, TeamInsertRequest, TeamUpdateRequest>,
      ITeamService
{
    public TeamService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<Team> ApplyFilter(IQueryable<Team> query, TeamSearchObject search)
    {
        query = query.Include(x => x.Country).Include(x => x.Discipline);

        if (!string.IsNullOrWhiteSpace(search.Name))
            query = query.Where(x => x.Name.Contains(search.Name));

        if (search.CountryId.HasValue)
            query = query.Where(x => x.CountryId == search.CountryId.Value);

        if (search.DisciplineId.HasValue)
            query = query.Where(x => x.DisciplineId == search.DisciplineId.Value);

        if (search.IsNationalTeam.HasValue)
            query = query.Where(x => x.IsNationalTeam == search.IsNationalTeam.Value);

        if (search.IsActive.HasValue)
            query = query.Where(x => x.IsActive == search.IsActive.Value);

        return query.OrderBy(x => x.Name);
    }
}
