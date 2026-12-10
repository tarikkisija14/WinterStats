using Microsoft.EntityFrameworkCore;
using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class CompetitionService
    : BaseCRUDService<Competition, CompetitionResponse, CompetitionSearchObject, CompetitionInsertRequest, CompetitionUpdateRequest>,
      ICompetitionService
{
    public CompetitionService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<Competition> ApplyFilter(IQueryable<Competition> query, CompetitionSearchObject search)
    {
        query = query.Include(x => x.Discipline);

        if (!string.IsNullOrWhiteSpace(search.Name))
            query = query.Where(x => x.Name.Contains(search.Name));

        if (search.DisciplineId.HasValue)
            query = query.Where(x => x.DisciplineId == search.DisciplineId.Value);

        if (search.Level.HasValue)
            query = query.Where(x => x.Level == search.Level.Value);

        return query.OrderBy(x => x.Name);
    }
}
