using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WinterStats.Services.Database.Entities;

namespace WinterStats.Services.Database;

public class ApplicationDbContext : IdentityDbContext<AppUser, IdentityRole<int>, int>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // Reference data
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Discipline> Disciplines => Set<Discipline>();
    public DbSet<WsSeason> Seasons => Set<WsSeason>();
    public DbSet<GoverningBody> GoverningBodies => Set<GoverningBody>();
    public DbSet<AgeCategory> AgeCategories => Set<AgeCategory>();
    public DbSet<DataSource> DataSources => Set<DataSource>();

    // Venue & infrastructure
    public DbSet<NationalFederation> NationalFederations => Set<NationalFederation>();
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Hill> Hills => Set<Hill>();
    public DbSet<HillProfileHistory> HillProfileHistories => Set<HillProfileHistory>();
    public DbSet<CourseProfile> CourseProfiles => Set<CourseProfile>();

    // Athlete
    public DbSet<Athlete> Athletes => Set<Athlete>();
    public DbSet<AthleteExternalId> AthleteExternalIds => Set<AthleteExternalId>();
    public DbSet<AthleteNationality> AthleteNationalities => Set<AthleteNationality>();
    public DbSet<AthleteDiscipline> AthleteDisciplines => Set<AthleteDiscipline>();

    // Team
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();

    // Competition
    public DbSet<Competition> Competitions => Set<Competition>();
    public DbSet<CompetitionEdition> CompetitionEditions => Set<CompetitionEdition>();
    public DbSet<CompetitionNameHistory> CompetitionNameHistories => Set<CompetitionNameHistory>();
    public DbSet<Race> Races => Set<Race>();
    public DbSet<RaceWeather> RaceWeathers => Set<RaceWeather>();
    public DbSet<RaceAlpineMetadata> RaceAlpineMetadatas => Set<RaceAlpineMetadata>();
    public DbSet<AlpineCourseProfile> AlpineCourseProfiles => Set<AlpineCourseProfile>();
    public DbSet<RaceXcMetadata> RaceXcMetadatas => Set<RaceXcMetadata>();
    public DbSet<RaceSjMetadata> RaceSjMetadatas => Set<RaceSjMetadata>();
    public DbSet<RaceBiathlonMetadata> RaceBiathlonMetadatas => Set<RaceBiathlonMetadata>();
    public DbSet<RaceNcMetadata> RaceNcMetadatas => Set<RaceNcMetadata>();
    public DbSet<RaceRound> RaceRounds => Set<RaceRound>();
    public DbSet<StartList> StartLists => Set<StartList>();
    public DbSet<StartListEntry> StartListEntries => Set<StartListEntry>();

    // Results (shared)
    public DbSet<RaceResult> RaceResults => Set<RaceResult>();
    public DbSet<RaceResultRun> RaceResultRuns => Set<RaceResultRun>();
    public DbSet<RaceRoundResult> RaceRoundResults => Set<RaceRoundResult>();
    public DbSet<RaceResultCorrection> RaceResultCorrections => Set<RaceResultCorrection>();

    // Results Alpine
    public DbSet<AlpineSectorTime> AlpineSectorTimes => Set<AlpineSectorTime>();
    public DbSet<AlpineCombinedResult> AlpineCombinedResults => Set<AlpineCombinedResult>();
    public DbSet<ParallelDuelResult> ParallelDuelResults => Set<ParallelDuelResult>();

    // Results XC
    public DbSet<SkiathlonSegmentResult> SkiathlonSegmentResults => Set<SkiathlonSegmentResult>();
    public DbSet<XcLapTime> XcLapTimes => Set<XcLapTime>();
    public DbSet<SplitPoint> SplitPoints => Set<SplitPoint>();
    public DbSet<XcSplitTime> XcSplitTimes => Set<XcSplitTime>();

    // Results SJ
    public DbSet<SkiJumpingRaceResult> SkiJumpingRaceResults => Set<SkiJumpingRaceResult>();
    public DbSet<SkiJumpingJumpResult> SkiJumpingJumpResults => Set<SkiJumpingJumpResult>();
    public DbSet<SkiFlyingRaceResult> SkiFlyingRaceResults => Set<SkiFlyingRaceResult>();

    // Results Biathlon
    public DbSet<BiathlonRaceResult> BiathlonRaceResults => Set<BiathlonRaceResult>();
    public DbSet<BiathlonShootingStage> BiathlonShootingStages => Set<BiathlonShootingStage>();
    public DbSet<BiathlonShotDetail> BiathlonShotDetails => Set<BiathlonShotDetail>();
    public DbSet<BiathlonLapTime> BiathlonLapTimes => Set<BiathlonLapTime>();

    // Results NC
    public DbSet<NordicCombinedRaceResult> NordicCombinedRaceResults => Set<NordicCombinedRaceResult>();

    // Results Relay
    public DbSet<RelayRaceResult> RelayRaceResults => Set<RelayRaceResult>();
    public DbSet<RelayLegResult> RelayLegResults => Set<RelayLegResult>();
    public DbSet<BiathlonRelayLegResult> BiathlonRelayLegResults => Set<BiathlonRelayLegResult>();
    public DbSet<BiathlonRelayShootingStage> BiathlonRelayShootingStages => Set<BiathlonRelayShootingStage>();
    public DbSet<CrossCountryRelayLegResult> CrossCountryRelayLegResults => Set<CrossCountryRelayLegResult>();
    public DbSet<NordicCombinedRelayLegResult> NordicCombinedRelayLegResults => Set<NordicCombinedRelayLegResult>();

    // Series & Tours
    public DbSet<CompetitionSeries> CompetitionSeries => Set<CompetitionSeries>();
    public DbSet<CompetitionSeriesEdition> CompetitionSeriesEditions => Set<CompetitionSeriesEdition>();
    public DbSet<SeriesStage> SeriesStages => Set<SeriesStage>();
    public DbSet<SeriesClassification> SeriesClassifications => Set<SeriesClassification>();
    public DbSet<SeriesStanding> SeriesStandings => Set<SeriesStanding>();

    // Standings
    public DbSet<WorldCupStanding> WorldCupStandings => Set<WorldCupStanding>();
    public DbSet<NationsCupStanding> NationsCupStandings => Set<NationsCupStanding>();
    public DbSet<WcPointsScale> WcPointsScales => Set<WcPointsScale>();
    public DbSet<AthletePointsRanking> AthletePointsRankings => Set<AthletePointsRanking>();
    public DbSet<OfficialRecord> OfficialRecords => Set<OfficialRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Global: all FKs use Restrict — never Cascade (prevents SQL Server cycle errors)
        foreach (var relationship in builder.Model.GetEntityTypes()
            .SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
