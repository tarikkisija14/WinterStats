using System.Text;
using FluentValidation;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using WinterStats.Extensions;
using WinterStats.Filters;
using WinterStats.Middleware;
using WinterStats.Services.Database;
using WinterStats.Services.Services;

var builder = WebApplication.CreateBuilder(args);

// DB
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Identity
builder.Services.AddIdentity<AppUser, IdentityRole<int>>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// JWT
var jwtKey = builder.Configuration.GetRequiredValue("Jwt:Key");
var jwtIssuer = builder.Configuration.GetRequiredValue("Jwt:Issuer");
var jwtAudience = builder.Configuration.GetRequiredValue("Jwt:Audience");

builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// Mapster
builder.Services.AddMapster();

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddValidatorsFromAssemblyContaining<CountryService>();

// Services
builder.Services.AddScoped<ICountryService, CountryService>();
builder.Services.AddScoped<IDisciplineService, DisciplineService>();
builder.Services.AddScoped<IWsSeasonService, WsSeasonService>();
builder.Services.AddScoped<IGoverningBodyService, GoverningBodyService>();
builder.Services.AddScoped<IAgeCategoryService, AgeCategoryService>();
builder.Services.AddScoped<IDataSourceService, DataSourceService>();
builder.Services.AddScoped<INationalFederationService, NationalFederationService>();
builder.Services.AddScoped<IVenueService, VenueService>();
builder.Services.AddScoped<IHillService, HillService>();
builder.Services.AddScoped<ICourseProfileService, CourseProfileService>();
builder.Services.AddScoped<IAthleteService, AthleteService>();
builder.Services.AddScoped<ITeamService, TeamService>();
builder.Services.AddScoped<ICompetitionService, CompetitionService>();
builder.Services.AddScoped<ICompetitionEditionService, CompetitionEditionService>();
builder.Services.AddScoped<IRaceService, RaceService>();
builder.Services.AddScoped<IRaceResultService, RaceResultService>();
builder.Services.AddScoped<ICompetitionSeriesService, CompetitionSeriesService>();
builder.Services.AddScoped<ICompetitionSeriesEditionService, CompetitionSeriesEditionService>();
builder.Services.AddScoped<ISeriesStageService, SeriesStageService>();
builder.Services.AddScoped<ISeriesClassificationService, SeriesClassificationService>();
builder.Services.AddScoped<ISeriesStandingService, SeriesStandingService>();
builder.Services.AddScoped<IWorldCupStandingService, WorldCupStandingService>();
builder.Services.AddScoped<INationsCupStandingService, NationsCupStandingService>();
builder.Services.AddScoped<IWcPointsScaleService, WcPointsScaleService>();
builder.Services.AddScoped<IOfficialRecordService, OfficialRecordService>();
builder.Services.AddScoped<IAthletePointsRankingService, AthletePointsRankingService>();
builder.Services.AddScoped<IHillProfileHistoryService, HillProfileHistoryService>();
builder.Services.AddScoped<IAthleteNationalityService, AthleteNationalityService>();
builder.Services.AddScoped<IAthleteDisciplineService, AthleteDisciplineService>();
builder.Services.AddScoped<IAthleteExternalIdService, AthleteExternalIdService>();
builder.Services.AddScoped<ITeamMemberService, TeamMemberService>();
builder.Services.AddScoped<IStartListService, StartListService>();
builder.Services.AddScoped<IStartListEntryService, StartListEntryService>();

// CORS
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

// MVC + exception filter
builder.Services.AddControllers(options =>
    options.Filters.Add<AppExceptionFilter>());

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "WinterStats API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Enter JWT token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// Exception handler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Auto-migrate and seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
    await WinterStats.Services.Database.DatabaseSeeder.SeedAsync(db, userManager, roleManager);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
