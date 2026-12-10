using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WinterStats.Services.Database.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AgeCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MinAge = table.Column<int>(type: "int", nullable: true),
                    MaxAge = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgeCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefreshTokenHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IocCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Iso2Code = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    Iso3Code = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FlagUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DataSources",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SourceType = table.Column<int>(type: "int", nullable: false),
                    BaseUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataSources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Disciplines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Variant = table.Column<int>(type: "int", nullable: false),
                    GoverningBodyCode = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Disciplines", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GoverningBodies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Website = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryIso3 = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoverningBodies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Seasons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SeasonType = table.Column<int>(type: "int", nullable: false),
                    StartYear = table.Column<int>(type: "int", nullable: false),
                    EndYear = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seasons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NationalFederations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Website = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NationalFederations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NationalFederations_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Venues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Altitude = table.Column<int>(type: "int", nullable: true),
                    Website = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Venues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Venues_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Competitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DisciplineId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    Abbreviation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRecurring = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Competitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Competitions_Disciplines_DisciplineId",
                        column: x => x.DisciplineId,
                        principalTable: "Disciplines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CompetitionSeries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DisciplineId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SeriesType = table.Column<int>(type: "int", nullable: false),
                    Abbreviation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRecurring = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompetitionSeries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompetitionSeries_Disciplines_DisciplineId",
                        column: x => x.DisciplineId,
                        principalTable: "Disciplines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Teams",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    DisciplineId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Abbreviation = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    SponsorName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsNationalTeam = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Teams_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Teams_Disciplines_DisciplineId",
                        column: x => x.DisciplineId,
                        principalTable: "Disciplines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WcPointsScales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SeasonId = table.Column<int>(type: "int", nullable: false),
                    DisciplineId = table.Column<int>(type: "int", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rank = table.Column<int>(type: "int", nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WcPointsScales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WcPointsScales_Disciplines_DisciplineId",
                        column: x => x.DisciplineId,
                        principalTable: "Disciplines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WcPointsScales_Seasons_SeasonId",
                        column: x => x.SeasonId,
                        principalTable: "Seasons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Athletes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    NationalFederationId = table.Column<int>(type: "int", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    ProfileImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Athletes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Athletes_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Athletes_NationalFederations_NationalFederationId",
                        column: x => x.NationalFederationId,
                        principalTable: "NationalFederations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CourseProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VenueId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LengthM = table.Column<int>(type: "int", nullable: true),
                    TotalClimbM = table.Column<int>(type: "int", nullable: true),
                    MaxClimbM = table.Column<int>(type: "int", nullable: true),
                    HeightDifferenceM = table.Column<int>(type: "int", nullable: true),
                    SurfaceType = table.Column<int>(type: "int", nullable: false),
                    FisHomologationNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HomologationDate = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseProfiles_Venues_VenueId",
                        column: x => x.VenueId,
                        principalTable: "Venues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Hills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VenueId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    HillSize = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    KPoint = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MeterValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GateFactorK = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WindFactorK = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FisHomologationNumber = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hills_Venues_VenueId",
                        column: x => x.VenueId,
                        principalTable: "Venues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CompetitionEditions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompetitionId = table.Column<int>(type: "int", nullable: false),
                    SeasonId = table.Column<int>(type: "int", nullable: false),
                    VenueId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    OrganizerUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataSourceId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompetitionEditions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompetitionEditions_Competitions_CompetitionId",
                        column: x => x.CompetitionId,
                        principalTable: "Competitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CompetitionEditions_DataSources_DataSourceId",
                        column: x => x.DataSourceId,
                        principalTable: "DataSources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CompetitionEditions_Seasons_SeasonId",
                        column: x => x.SeasonId,
                        principalTable: "Seasons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CompetitionEditions_Venues_VenueId",
                        column: x => x.VenueId,
                        principalTable: "Venues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CompetitionNameHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompetitionId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ValidFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    ValidTo = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompetitionNameHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompetitionNameHistories_Competitions_CompetitionId",
                        column: x => x.CompetitionId,
                        principalTable: "Competitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CompetitionSeriesEditions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompetitionSeriesId = table.Column<int>(type: "int", nullable: false),
                    SeasonId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ScoringType = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompetitionSeriesEditions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompetitionSeriesEditions_CompetitionSeries_CompetitionSeriesId",
                        column: x => x.CompetitionSeriesId,
                        principalTable: "CompetitionSeries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CompetitionSeriesEditions_Seasons_SeasonId",
                        column: x => x.SeasonId,
                        principalTable: "Seasons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AthleteDisciplines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AthleteId = table.Column<int>(type: "int", nullable: false),
                    DisciplineId = table.Column<int>(type: "int", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    ActiveFrom = table.Column<DateOnly>(type: "date", nullable: true),
                    ActiveTo = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AthleteDisciplines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AthleteDisciplines_Athletes_AthleteId",
                        column: x => x.AthleteId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AthleteDisciplines_Disciplines_DisciplineId",
                        column: x => x.DisciplineId,
                        principalTable: "Disciplines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AthleteExternalIds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AthleteId = table.Column<int>(type: "int", nullable: false),
                    Provider = table.Column<int>(type: "int", nullable: false),
                    ExternalId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ValidFrom = table.Column<DateOnly>(type: "date", nullable: true),
                    ValidTo = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AthleteExternalIds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AthleteExternalIds_Athletes_AthleteId",
                        column: x => x.AthleteId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AthleteNationalities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AthleteId = table.Column<int>(type: "int", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    ValidFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    ValidTo = table.Column<DateOnly>(type: "date", nullable: true),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AthleteNationalities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AthleteNationalities_Athletes_AthleteId",
                        column: x => x.AthleteId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AthleteNationalities_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AthletePointsRankings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AthleteId = table.Column<int>(type: "int", nullable: false),
                    SeasonId = table.Column<int>(type: "int", nullable: false),
                    DisciplineId = table.Column<int>(type: "int", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rank = table.Column<int>(type: "int", nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false),
                    IsFinal = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AthletePointsRankings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AthletePointsRankings_Athletes_AthleteId",
                        column: x => x.AthleteId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AthletePointsRankings_Disciplines_DisciplineId",
                        column: x => x.DisciplineId,
                        principalTable: "Disciplines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AthletePointsRankings_Seasons_SeasonId",
                        column: x => x.SeasonId,
                        principalTable: "Seasons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NationsCupStandings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SeasonId = table.Column<int>(type: "int", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    DisciplineId = table.Column<int>(type: "int", nullable: false),
                    Rank = table.Column<int>(type: "int", nullable: false),
                    TotalPoints = table.Column<int>(type: "int", nullable: false),
                    IsFinal = table.Column<bool>(type: "bit", nullable: false),
                    AthleteId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NationsCupStandings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NationsCupStandings_Athletes_AthleteId",
                        column: x => x.AthleteId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NationsCupStandings_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NationsCupStandings_Disciplines_DisciplineId",
                        column: x => x.DisciplineId,
                        principalTable: "Disciplines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NationsCupStandings_Seasons_SeasonId",
                        column: x => x.SeasonId,
                        principalTable: "Seasons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TeamMembers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeamId = table.Column<int>(type: "int", nullable: false),
                    AthleteId = table.Column<int>(type: "int", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    JoinedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    LeftOn = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeamMembers_Athletes_AthleteId",
                        column: x => x.AthleteId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeamMembers_Teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorldCupStandings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SeasonId = table.Column<int>(type: "int", nullable: false),
                    AthleteId = table.Column<int>(type: "int", nullable: false),
                    DisciplineId = table.Column<int>(type: "int", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    Rank = table.Column<int>(type: "int", nullable: false),
                    TotalPoints = table.Column<int>(type: "int", nullable: false),
                    RacesScored = table.Column<int>(type: "int", nullable: false),
                    IsFinal = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorldCupStandings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorldCupStandings_Athletes_AthleteId",
                        column: x => x.AthleteId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorldCupStandings_Disciplines_DisciplineId",
                        column: x => x.DisciplineId,
                        principalTable: "Disciplines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorldCupStandings_Seasons_SeasonId",
                        column: x => x.SeasonId,
                        principalTable: "Seasons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SplitPoints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseProfileId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DistanceFromStartM = table.Column<int>(type: "int", nullable: false),
                    OrderIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SplitPoints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SplitPoints_CourseProfiles_CourseProfileId",
                        column: x => x.CourseProfileId,
                        principalTable: "CourseProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HillProfileHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HillId = table.Column<int>(type: "int", nullable: false),
                    ValidFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    ValidTo = table.Column<DateOnly>(type: "date", nullable: true),
                    HillSize = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    KPoint = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MeterValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GateFactorK = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WindFactorK = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    HomologationNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HillProfileHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HillProfileHistories_Hills_HillId",
                        column: x => x.HillId,
                        principalTable: "Hills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Races",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompetitionEditionId = table.Column<int>(type: "int", nullable: false),
                    AgeCategoryId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    ScheduledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FinishedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SurfaceType = table.Column<int>(type: "int", nullable: false),
                    DataSourceId = table.Column<int>(type: "int", nullable: true),
                    DataQuality = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Races", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Races_AgeCategories_AgeCategoryId",
                        column: x => x.AgeCategoryId,
                        principalTable: "AgeCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Races_CompetitionEditions_CompetitionEditionId",
                        column: x => x.CompetitionEditionId,
                        principalTable: "CompetitionEditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Races_DataSources_DataSourceId",
                        column: x => x.DataSourceId,
                        principalTable: "DataSources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SeriesClassifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompetitionSeriesEditionId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeriesClassifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeriesClassifications_CompetitionSeriesEditions_CompetitionSeriesEditionId",
                        column: x => x.CompetitionSeriesEditionId,
                        principalTable: "CompetitionSeriesEditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SeriesStages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompetitionSeriesEditionId = table.Column<int>(type: "int", nullable: false),
                    CompetitionEditionId = table.Column<int>(type: "int", nullable: false),
                    StageNumber = table.Column<int>(type: "int", nullable: false),
                    StageName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeriesStages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeriesStages_CompetitionEditions_CompetitionEditionId",
                        column: x => x.CompetitionEditionId,
                        principalTable: "CompetitionEditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SeriesStages_CompetitionSeriesEditions_CompetitionSeriesEditionId",
                        column: x => x.CompetitionSeriesEditionId,
                        principalTable: "CompetitionSeriesEditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OfficialRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DisciplineId = table.Column<int>(type: "int", nullable: false),
                    AthleteId = table.Column<int>(type: "int", nullable: false),
                    RecordType = table.Column<int>(type: "int", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RecordValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RaceId = table.Column<int>(type: "int", nullable: true),
                    AchievedOn = table.Column<DateOnly>(type: "date", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfficialRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfficialRecords_Athletes_AthleteId",
                        column: x => x.AthleteId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OfficialRecords_Disciplines_DisciplineId",
                        column: x => x.DisciplineId,
                        principalTable: "Disciplines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OfficialRecords_Races_RaceId",
                        column: x => x.RaceId,
                        principalTable: "Races",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RaceAlpineMetadatas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceId = table.Column<int>(type: "int", nullable: false),
                    EventType = table.Column<int>(type: "int", nullable: false),
                    StartGate = table.Column<int>(type: "int", nullable: true),
                    FinishGate = table.Column<int>(type: "int", nullable: true),
                    NumberOfGates = table.Column<int>(type: "int", nullable: true),
                    NumberOfDirectionChanges = table.Column<int>(type: "int", nullable: true),
                    VerticalDropM = table.Column<int>(type: "int", nullable: true),
                    CourseLengthM = table.Column<int>(type: "int", nullable: true),
                    StartAltitude = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FinishAltitude = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaceAlpineMetadatas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RaceAlpineMetadatas_Races_RaceId",
                        column: x => x.RaceId,
                        principalTable: "Races",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RaceBiathlonMetadatas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceId = table.Column<int>(type: "int", nullable: false),
                    Format = table.Column<int>(type: "int", nullable: false),
                    DistanceM = table.Column<int>(type: "int", nullable: true),
                    NumberOfShootingStages = table.Column<int>(type: "int", nullable: true),
                    NumberOfLaps = table.Column<int>(type: "int", nullable: true),
                    PenaltyLoopLengthM = table.Column<int>(type: "int", nullable: true),
                    PursuitSourceRaceId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaceBiathlonMetadatas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RaceBiathlonMetadatas_Races_PursuitSourceRaceId",
                        column: x => x.PursuitSourceRaceId,
                        principalTable: "Races",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RaceBiathlonMetadatas_Races_RaceId",
                        column: x => x.RaceId,
                        principalTable: "Races",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RaceNcMetadatas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceId = table.Column<int>(type: "int", nullable: false),
                    Format = table.Column<int>(type: "int", nullable: false),
                    XcDistanceM = table.Column<int>(type: "int", nullable: true),
                    XcTechnique = table.Column<int>(type: "int", nullable: false),
                    NumberOfJumpRounds = table.Column<int>(type: "int", nullable: true),
                    JumpHillId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaceNcMetadatas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RaceNcMetadatas_Hills_JumpHillId",
                        column: x => x.JumpHillId,
                        principalTable: "Hills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RaceNcMetadatas_Races_RaceId",
                        column: x => x.RaceId,
                        principalTable: "Races",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RaceResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceId = table.Column<int>(type: "int", nullable: false),
                    AthleteId = table.Column<int>(type: "int", nullable: false),
                    StartNumber = table.Column<int>(type: "int", nullable: true),
                    Rank = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TotalTimeMs = table.Column<int>(type: "int", nullable: true),
                    TimeBehindMs = table.Column<int>(type: "int", nullable: true),
                    Points = table.Column<decimal>(type: "decimal(8,3)", precision: 8, scale: 3, nullable: true),
                    DataQuality = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaceResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RaceResults_Athletes_AthleteId",
                        column: x => x.AthleteId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RaceResults_Races_RaceId",
                        column: x => x.RaceId,
                        principalTable: "Races",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RaceRounds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceId = table.Column<int>(type: "int", nullable: false),
                    RoundType = table.Column<int>(type: "int", nullable: false),
                    RoundNumber = table.Column<int>(type: "int", nullable: false),
                    ScheduledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaceRounds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RaceRounds_Races_RaceId",
                        column: x => x.RaceId,
                        principalTable: "Races",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RaceSjMetadatas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceId = table.Column<int>(type: "int", nullable: false),
                    HillId = table.Column<int>(type: "int", nullable: false),
                    EventType = table.Column<int>(type: "int", nullable: false),
                    NumberOfJumps = table.Column<int>(type: "int", nullable: true),
                    StartGate = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaceSjMetadatas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RaceSjMetadatas_Hills_HillId",
                        column: x => x.HillId,
                        principalTable: "Hills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RaceSjMetadatas_Races_RaceId",
                        column: x => x.RaceId,
                        principalTable: "Races",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RaceWeathers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceId = table.Column<int>(type: "int", nullable: false),
                    AirTempC = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SnowTempC = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WindDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WindSpeedMs = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SnowCondition = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WeatherCondition = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaceWeathers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RaceWeathers_Races_RaceId",
                        column: x => x.RaceId,
                        principalTable: "Races",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RaceXcMetadatas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceId = table.Column<int>(type: "int", nullable: false),
                    Format = table.Column<int>(type: "int", nullable: false),
                    Technique = table.Column<int>(type: "int", nullable: false),
                    DistanceM = table.Column<int>(type: "int", nullable: true),
                    NumberOfLaps = table.Column<int>(type: "int", nullable: true),
                    CourseProfileId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaceXcMetadatas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RaceXcMetadatas_CourseProfiles_CourseProfileId",
                        column: x => x.CourseProfileId,
                        principalTable: "CourseProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RaceXcMetadatas_Races_RaceId",
                        column: x => x.RaceId,
                        principalTable: "Races",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RelayRaceResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceId = table.Column<int>(type: "int", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    TeamId = table.Column<int>(type: "int", nullable: true),
                    Rank = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TotalTimeMs = table.Column<int>(type: "int", nullable: true),
                    TimeBehindMs = table.Column<int>(type: "int", nullable: true),
                    Points = table.Column<decimal>(type: "decimal(8,3)", precision: 8, scale: 3, nullable: true),
                    DataQuality = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RelayRaceResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RelayRaceResults_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RelayRaceResults_Races_RaceId",
                        column: x => x.RaceId,
                        principalTable: "Races",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RelayRaceResults_Teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StartLists",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StartLists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StartLists_Races_RaceId",
                        column: x => x.RaceId,
                        principalTable: "Races",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SeriesStandings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SeriesClassificationId = table.Column<int>(type: "int", nullable: false),
                    AthleteId = table.Column<int>(type: "int", nullable: false),
                    Rank = table.Column<int>(type: "int", nullable: false),
                    TotalPoints = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalTimeSeconds = table.Column<int>(type: "int", nullable: true),
                    RacesScored = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeriesStandings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeriesStandings_Athletes_AthleteId",
                        column: x => x.AthleteId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SeriesStandings_SeriesClassifications_SeriesClassificationId",
                        column: x => x.SeriesClassificationId,
                        principalTable: "SeriesClassifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AlpineCourseProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceAlpineMetadataId = table.Column<int>(type: "int", nullable: false),
                    RoundType = table.Column<int>(type: "int", nullable: false),
                    StartGate = table.Column<int>(type: "int", nullable: true),
                    NumberOfGates = table.Column<int>(type: "int", nullable: true),
                    NumberOfDirectionChanges = table.Column<int>(type: "int", nullable: true),
                    VerticalDropM = table.Column<int>(type: "int", nullable: true),
                    CourseLengthM = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlpineCourseProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AlpineCourseProfiles_RaceAlpineMetadatas_RaceAlpineMetadataId",
                        column: x => x.RaceAlpineMetadataId,
                        principalTable: "RaceAlpineMetadatas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AlpineCombinedResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceResultId = table.Column<int>(type: "int", nullable: false),
                    DownhillRaceResultId = table.Column<int>(type: "int", nullable: true),
                    SlalomRaceResultId = table.Column<int>(type: "int", nullable: true),
                    TotalTimeMs = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlpineCombinedResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AlpineCombinedResults_RaceResults_DownhillRaceResultId",
                        column: x => x.DownhillRaceResultId,
                        principalTable: "RaceResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AlpineCombinedResults_RaceResults_RaceResultId",
                        column: x => x.RaceResultId,
                        principalTable: "RaceResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AlpineCombinedResults_RaceResults_SlalomRaceResultId",
                        column: x => x.SlalomRaceResultId,
                        principalTable: "RaceResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BiathlonRaceResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceResultId = table.Column<int>(type: "int", nullable: false),
                    ShootingTimeMs = table.Column<int>(type: "int", nullable: true),
                    PenaltyTimeMs = table.Column<int>(type: "int", nullable: true),
                    RunningTimeMs = table.Column<int>(type: "int", nullable: true),
                    TotalMisses = table.Column<int>(type: "int", nullable: false),
                    PenaltyLoops = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BiathlonRaceResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BiathlonRaceResults_RaceResults_RaceResultId",
                        column: x => x.RaceResultId,
                        principalTable: "RaceResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NordicCombinedRaceResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceResultId = table.Column<int>(type: "int", nullable: false),
                    TotalJumpPoints = table.Column<decimal>(type: "decimal(8,1)", precision: 8, scale: 1, nullable: true),
                    XcTimeMs = table.Column<int>(type: "int", nullable: true),
                    GundersonTimeDifferenceMs = table.Column<int>(type: "int", nullable: true),
                    XcRank = table.Column<int>(type: "int", nullable: true),
                    JumpRank = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NordicCombinedRaceResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NordicCombinedRaceResults_RaceResults_RaceResultId",
                        column: x => x.RaceResultId,
                        principalTable: "RaceResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RaceResultCorrections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceResultId = table.Column<int>(type: "int", nullable: false),
                    CorrectionType = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OldValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppliedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataSourceId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaceResultCorrections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RaceResultCorrections_DataSources_DataSourceId",
                        column: x => x.DataSourceId,
                        principalTable: "DataSources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RaceResultCorrections_RaceResults_RaceResultId",
                        column: x => x.RaceResultId,
                        principalTable: "RaceResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RaceResultRuns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceResultId = table.Column<int>(type: "int", nullable: false),
                    RoundType = table.Column<int>(type: "int", nullable: false),
                    RunNumber = table.Column<int>(type: "int", nullable: false),
                    TimeMs = table.Column<int>(type: "int", nullable: true),
                    TimeBehindMs = table.Column<int>(type: "int", nullable: true),
                    RankInRun = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaceResultRuns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RaceResultRuns_RaceResults_RaceResultId",
                        column: x => x.RaceResultId,
                        principalTable: "RaceResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SkiFlyingRaceResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceResultId = table.Column<int>(type: "int", nullable: false),
                    TotalPoints = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BestDistanceM = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkiFlyingRaceResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SkiFlyingRaceResults_RaceResults_RaceResultId",
                        column: x => x.RaceResultId,
                        principalTable: "RaceResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SkiJumpingRaceResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceResultId = table.Column<int>(type: "int", nullable: false),
                    TotalPoints = table.Column<decimal>(type: "decimal(8,1)", precision: 8, scale: 1, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkiJumpingRaceResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SkiJumpingRaceResults_RaceResults_RaceResultId",
                        column: x => x.RaceResultId,
                        principalTable: "RaceResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ParallelDuelResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceRoundId = table.Column<int>(type: "int", nullable: false),
                    AthleteAId = table.Column<int>(type: "int", nullable: false),
                    AthleteBId = table.Column<int>(type: "int", nullable: false),
                    AthleteATimeMs = table.Column<int>(type: "int", nullable: true),
                    AthleteBTimeMs = table.Column<int>(type: "int", nullable: true),
                    WinnerId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParallelDuelResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParallelDuelResults_Athletes_AthleteAId",
                        column: x => x.AthleteAId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParallelDuelResults_Athletes_AthleteBId",
                        column: x => x.AthleteBId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParallelDuelResults_Athletes_WinnerId",
                        column: x => x.WinnerId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParallelDuelResults_RaceRounds_RaceRoundId",
                        column: x => x.RaceRoundId,
                        principalTable: "RaceRounds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RaceRoundResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceRoundId = table.Column<int>(type: "int", nullable: false),
                    RaceResultId = table.Column<int>(type: "int", nullable: false),
                    TimeMs = table.Column<int>(type: "int", nullable: true),
                    RankInRound = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaceRoundResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RaceRoundResults_RaceResults_RaceResultId",
                        column: x => x.RaceResultId,
                        principalTable: "RaceResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RaceRoundResults_RaceRounds_RaceRoundId",
                        column: x => x.RaceRoundId,
                        principalTable: "RaceRounds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RelayLegResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RelayRaceResultId = table.Column<int>(type: "int", nullable: false),
                    AthleteId = table.Column<int>(type: "int", nullable: false),
                    LegNumber = table.Column<int>(type: "int", nullable: false),
                    LegTimeMs = table.Column<int>(type: "int", nullable: true),
                    CumulativeTimeMs = table.Column<int>(type: "int", nullable: true),
                    RankAfterLeg = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RelayLegResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RelayLegResults_Athletes_AthleteId",
                        column: x => x.AthleteId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RelayLegResults_RelayRaceResults_RelayRaceResultId",
                        column: x => x.RelayRaceResultId,
                        principalTable: "RelayRaceResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StartListEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartListId = table.Column<int>(type: "int", nullable: false),
                    AthleteId = table.Column<int>(type: "int", nullable: false),
                    StartNumber = table.Column<int>(type: "int", nullable: true),
                    EntryStatus = table.Column<int>(type: "int", nullable: false),
                    WorldCupPoints = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StartListEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StartListEntries_Athletes_AthleteId",
                        column: x => x.AthleteId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StartListEntries_StartLists_StartListId",
                        column: x => x.StartListId,
                        principalTable: "StartLists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BiathlonLapTimes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BiathlonRaceResultId = table.Column<int>(type: "int", nullable: false),
                    LapNumber = table.Column<int>(type: "int", nullable: false),
                    LapTimeMs = table.Column<int>(type: "int", nullable: false),
                    CumulativeTimeMs = table.Column<int>(type: "int", nullable: false),
                    RankAfterLap = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BiathlonLapTimes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BiathlonLapTimes_BiathlonRaceResults_BiathlonRaceResultId",
                        column: x => x.BiathlonRaceResultId,
                        principalTable: "BiathlonRaceResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BiathlonShootingStages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BiathlonRaceResultId = table.Column<int>(type: "int", nullable: false),
                    StageNumber = table.Column<int>(type: "int", nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    ShootingTimeMs = table.Column<int>(type: "int", nullable: true),
                    HitCount = table.Column<int>(type: "int", nullable: false),
                    MissCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BiathlonShootingStages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BiathlonShootingStages_BiathlonRaceResults_BiathlonRaceResultId",
                        column: x => x.BiathlonRaceResultId,
                        principalTable: "BiathlonRaceResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AlpineSectorTimes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceResultRunId = table.Column<int>(type: "int", nullable: false),
                    SectorNumber = table.Column<int>(type: "int", nullable: false),
                    TimeMs = table.Column<int>(type: "int", nullable: false),
                    RankInSector = table.Column<int>(type: "int", nullable: true),
                    TimeBehindMs = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlpineSectorTimes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AlpineSectorTimes_RaceResultRuns_RaceResultRunId",
                        column: x => x.RaceResultRunId,
                        principalTable: "RaceResultRuns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SkiathlonSegmentResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceResultRunId = table.Column<int>(type: "int", nullable: false),
                    SegmentNumber = table.Column<int>(type: "int", nullable: false),
                    Technique = table.Column<int>(type: "int", nullable: false),
                    DistanceM = table.Column<int>(type: "int", nullable: false),
                    TimeMs = table.Column<int>(type: "int", nullable: true),
                    RankInSegment = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkiathlonSegmentResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SkiathlonSegmentResults_RaceResultRuns_RaceResultRunId",
                        column: x => x.RaceResultRunId,
                        principalTable: "RaceResultRuns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "XcLapTimes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceResultRunId = table.Column<int>(type: "int", nullable: false),
                    LapNumber = table.Column<int>(type: "int", nullable: false),
                    LapTimeMs = table.Column<int>(type: "int", nullable: false),
                    CumulativeTimeMs = table.Column<int>(type: "int", nullable: false),
                    RankAfterLap = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_XcLapTimes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_XcLapTimes_RaceResultRuns_RaceResultRunId",
                        column: x => x.RaceResultRunId,
                        principalTable: "RaceResultRuns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "XcSplitTimes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceResultRunId = table.Column<int>(type: "int", nullable: false),
                    SplitPointId = table.Column<int>(type: "int", nullable: false),
                    TimeMs = table.Column<int>(type: "int", nullable: false),
                    RankAtSplit = table.Column<int>(type: "int", nullable: true),
                    TimeBehindMs = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_XcSplitTimes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_XcSplitTimes_RaceResultRuns_RaceResultRunId",
                        column: x => x.RaceResultRunId,
                        principalTable: "RaceResultRuns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_XcSplitTimes_SplitPoints_SplitPointId",
                        column: x => x.SplitPointId,
                        principalTable: "SplitPoints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SkiJumpingJumpResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SkiJumpingRaceResultId = table.Column<int>(type: "int", nullable: false),
                    JumpNumber = table.Column<int>(type: "int", nullable: false),
                    DistanceM = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StartGate = table.Column<int>(type: "int", nullable: false),
                    WindMs = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    JudgeAScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    JudgeBScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    JudgeCScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    JudgeDScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    JudgeEScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StylePoints = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DistancePoints = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GateCompensation = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WindCompensation = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalJumpPoints = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RankAfterJump = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkiJumpingJumpResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SkiJumpingJumpResults_SkiJumpingRaceResults_SkiJumpingRaceResultId",
                        column: x => x.SkiJumpingRaceResultId,
                        principalTable: "SkiJumpingRaceResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BiathlonRelayLegResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RelayLegResultId = table.Column<int>(type: "int", nullable: false),
                    TotalMisses = table.Column<int>(type: "int", nullable: false),
                    ExtraCartridgesUsed = table.Column<int>(type: "int", nullable: false),
                    RunningTimeMs = table.Column<int>(type: "int", nullable: true),
                    PenaltyLoopTimeMs = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BiathlonRelayLegResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BiathlonRelayLegResults_RelayLegResults_RelayLegResultId",
                        column: x => x.RelayLegResultId,
                        principalTable: "RelayLegResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CrossCountryRelayLegResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RelayLegResultId = table.Column<int>(type: "int", nullable: false),
                    Technique = table.Column<int>(type: "int", nullable: false),
                    DistanceM = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CrossCountryRelayLegResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CrossCountryRelayLegResults_RelayLegResults_RelayLegResultId",
                        column: x => x.RelayLegResultId,
                        principalTable: "RelayLegResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NordicCombinedRelayLegResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RelayLegResultId = table.Column<int>(type: "int", nullable: false),
                    NordicCombinedRaceResultId = table.Column<int>(type: "int", nullable: false),
                    JumpPoints = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    XcTimeMs = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NordicCombinedRelayLegResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NordicCombinedRelayLegResults_NordicCombinedRaceResults_NordicCombinedRaceResultId",
                        column: x => x.NordicCombinedRaceResultId,
                        principalTable: "NordicCombinedRaceResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NordicCombinedRelayLegResults_RelayLegResults_RelayLegResultId",
                        column: x => x.RelayLegResultId,
                        principalTable: "RelayLegResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BiathlonShotDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BiathlonShootingStageId = table.Column<int>(type: "int", nullable: false),
                    ShotNumber = table.Column<int>(type: "int", nullable: false),
                    Result = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BiathlonShotDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BiathlonShotDetails_BiathlonShootingStages_BiathlonShootingStageId",
                        column: x => x.BiathlonShootingStageId,
                        principalTable: "BiathlonShootingStages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BiathlonRelayShootingStages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BiathlonRelayLegResultId = table.Column<int>(type: "int", nullable: false),
                    StageNumber = table.Column<int>(type: "int", nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    HitCount = table.Column<int>(type: "int", nullable: false),
                    MissCount = table.Column<int>(type: "int", nullable: false),
                    ExtraCartridgesUsed = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BiathlonRelayShootingStages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BiathlonRelayShootingStages_BiathlonRelayLegResults_BiathlonRelayLegResultId",
                        column: x => x.BiathlonRelayLegResultId,
                        principalTable: "BiathlonRelayLegResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AlpineCombinedResults_DownhillRaceResultId",
                table: "AlpineCombinedResults",
                column: "DownhillRaceResultId");

            migrationBuilder.CreateIndex(
                name: "IX_AlpineCombinedResults_RaceResultId",
                table: "AlpineCombinedResults",
                column: "RaceResultId");

            migrationBuilder.CreateIndex(
                name: "IX_AlpineCombinedResults_SlalomRaceResultId",
                table: "AlpineCombinedResults",
                column: "SlalomRaceResultId");

            migrationBuilder.CreateIndex(
                name: "IX_AlpineCourseProfiles_RaceAlpineMetadataId",
                table: "AlpineCourseProfiles",
                column: "RaceAlpineMetadataId");

            migrationBuilder.CreateIndex(
                name: "IX_AlpineSectorTimes_RaceResultRunId",
                table: "AlpineSectorTimes",
                column: "RaceResultRunId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AthleteDisciplines_AthleteId",
                table: "AthleteDisciplines",
                column: "AthleteId");

            migrationBuilder.CreateIndex(
                name: "IX_AthleteDisciplines_DisciplineId",
                table: "AthleteDisciplines",
                column: "DisciplineId");

            migrationBuilder.CreateIndex(
                name: "IX_AthleteExternalIds_AthleteId",
                table: "AthleteExternalIds",
                column: "AthleteId");

            migrationBuilder.CreateIndex(
                name: "IX_AthleteExternalIds_Provider_ExternalId",
                table: "AthleteExternalIds",
                columns: new[] { "Provider", "ExternalId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AthleteNationalities_AthleteId",
                table: "AthleteNationalities",
                column: "AthleteId");

            migrationBuilder.CreateIndex(
                name: "IX_AthleteNationalities_CountryId",
                table: "AthleteNationalities",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_AthletePointsRankings_AthleteId",
                table: "AthletePointsRankings",
                column: "AthleteId");

            migrationBuilder.CreateIndex(
                name: "IX_AthletePointsRankings_DisciplineId",
                table: "AthletePointsRankings",
                column: "DisciplineId");

            migrationBuilder.CreateIndex(
                name: "IX_AthletePointsRankings_SeasonId",
                table: "AthletePointsRankings",
                column: "SeasonId");

            migrationBuilder.CreateIndex(
                name: "IX_Athletes_CountryId",
                table: "Athletes",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Athletes_NationalFederationId",
                table: "Athletes",
                column: "NationalFederationId");

            migrationBuilder.CreateIndex(
                name: "IX_BiathlonLapTimes_BiathlonRaceResultId",
                table: "BiathlonLapTimes",
                column: "BiathlonRaceResultId");

            migrationBuilder.CreateIndex(
                name: "IX_BiathlonRaceResults_RaceResultId",
                table: "BiathlonRaceResults",
                column: "RaceResultId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BiathlonRelayLegResults_RelayLegResultId",
                table: "BiathlonRelayLegResults",
                column: "RelayLegResultId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BiathlonRelayShootingStages_BiathlonRelayLegResultId",
                table: "BiathlonRelayShootingStages",
                column: "BiathlonRelayLegResultId");

            migrationBuilder.CreateIndex(
                name: "IX_BiathlonShootingStages_BiathlonRaceResultId",
                table: "BiathlonShootingStages",
                column: "BiathlonRaceResultId");

            migrationBuilder.CreateIndex(
                name: "IX_BiathlonShotDetails_BiathlonShootingStageId",
                table: "BiathlonShotDetails",
                column: "BiathlonShootingStageId");

            migrationBuilder.CreateIndex(
                name: "IX_CompetitionEditions_CompetitionId",
                table: "CompetitionEditions",
                column: "CompetitionId");

            migrationBuilder.CreateIndex(
                name: "IX_CompetitionEditions_DataSourceId",
                table: "CompetitionEditions",
                column: "DataSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_CompetitionEditions_SeasonId",
                table: "CompetitionEditions",
                column: "SeasonId");

            migrationBuilder.CreateIndex(
                name: "IX_CompetitionEditions_VenueId",
                table: "CompetitionEditions",
                column: "VenueId");

            migrationBuilder.CreateIndex(
                name: "IX_CompetitionNameHistories_CompetitionId",
                table: "CompetitionNameHistories",
                column: "CompetitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Competitions_DisciplineId",
                table: "Competitions",
                column: "DisciplineId");

            migrationBuilder.CreateIndex(
                name: "IX_CompetitionSeries_DisciplineId",
                table: "CompetitionSeries",
                column: "DisciplineId");

            migrationBuilder.CreateIndex(
                name: "IX_CompetitionSeriesEditions_CompetitionSeriesId",
                table: "CompetitionSeriesEditions",
                column: "CompetitionSeriesId");

            migrationBuilder.CreateIndex(
                name: "IX_CompetitionSeriesEditions_SeasonId",
                table: "CompetitionSeriesEditions",
                column: "SeasonId");

            migrationBuilder.CreateIndex(
                name: "IX_Countries_IocCode",
                table: "Countries",
                column: "IocCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Countries_Iso2Code",
                table: "Countries",
                column: "Iso2Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Countries_Iso3Code",
                table: "Countries",
                column: "Iso3Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CourseProfiles_VenueId",
                table: "CourseProfiles",
                column: "VenueId");

            migrationBuilder.CreateIndex(
                name: "IX_CrossCountryRelayLegResults_RelayLegResultId",
                table: "CrossCountryRelayLegResults",
                column: "RelayLegResultId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HillProfileHistories_HillId",
                table: "HillProfileHistories",
                column: "HillId");

            migrationBuilder.CreateIndex(
                name: "IX_Hills_VenueId",
                table: "Hills",
                column: "VenueId");

            migrationBuilder.CreateIndex(
                name: "IX_NationalFederations_CountryId",
                table: "NationalFederations",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_NationsCupStandings_AthleteId",
                table: "NationsCupStandings",
                column: "AthleteId");

            migrationBuilder.CreateIndex(
                name: "IX_NationsCupStandings_CountryId",
                table: "NationsCupStandings",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_NationsCupStandings_DisciplineId",
                table: "NationsCupStandings",
                column: "DisciplineId");

            migrationBuilder.CreateIndex(
                name: "IX_NationsCupStandings_SeasonId",
                table: "NationsCupStandings",
                column: "SeasonId");

            migrationBuilder.CreateIndex(
                name: "IX_NordicCombinedRaceResults_RaceResultId",
                table: "NordicCombinedRaceResults",
                column: "RaceResultId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NordicCombinedRelayLegResults_NordicCombinedRaceResultId",
                table: "NordicCombinedRelayLegResults",
                column: "NordicCombinedRaceResultId");

            migrationBuilder.CreateIndex(
                name: "IX_NordicCombinedRelayLegResults_RelayLegResultId",
                table: "NordicCombinedRelayLegResults",
                column: "RelayLegResultId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OfficialRecords_AthleteId",
                table: "OfficialRecords",
                column: "AthleteId");

            migrationBuilder.CreateIndex(
                name: "IX_OfficialRecords_DisciplineId",
                table: "OfficialRecords",
                column: "DisciplineId");

            migrationBuilder.CreateIndex(
                name: "IX_OfficialRecords_RaceId",
                table: "OfficialRecords",
                column: "RaceId");

            migrationBuilder.CreateIndex(
                name: "IX_ParallelDuelResults_AthleteAId",
                table: "ParallelDuelResults",
                column: "AthleteAId");

            migrationBuilder.CreateIndex(
                name: "IX_ParallelDuelResults_AthleteBId",
                table: "ParallelDuelResults",
                column: "AthleteBId");

            migrationBuilder.CreateIndex(
                name: "IX_ParallelDuelResults_RaceRoundId",
                table: "ParallelDuelResults",
                column: "RaceRoundId");

            migrationBuilder.CreateIndex(
                name: "IX_ParallelDuelResults_WinnerId",
                table: "ParallelDuelResults",
                column: "WinnerId");

            migrationBuilder.CreateIndex(
                name: "IX_RaceAlpineMetadatas_RaceId",
                table: "RaceAlpineMetadatas",
                column: "RaceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RaceBiathlonMetadatas_PursuitSourceRaceId",
                table: "RaceBiathlonMetadatas",
                column: "PursuitSourceRaceId");

            migrationBuilder.CreateIndex(
                name: "IX_RaceBiathlonMetadatas_RaceId",
                table: "RaceBiathlonMetadatas",
                column: "RaceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RaceNcMetadatas_JumpHillId",
                table: "RaceNcMetadatas",
                column: "JumpHillId");

            migrationBuilder.CreateIndex(
                name: "IX_RaceNcMetadatas_RaceId",
                table: "RaceNcMetadatas",
                column: "RaceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RaceResultCorrections_DataSourceId",
                table: "RaceResultCorrections",
                column: "DataSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_RaceResultCorrections_RaceResultId",
                table: "RaceResultCorrections",
                column: "RaceResultId");

            migrationBuilder.CreateIndex(
                name: "IX_RaceResultRuns_RaceResultId",
                table: "RaceResultRuns",
                column: "RaceResultId");

            migrationBuilder.CreateIndex(
                name: "IX_RaceResults_AthleteId",
                table: "RaceResults",
                column: "AthleteId");

            migrationBuilder.CreateIndex(
                name: "IX_RaceResults_RaceId_AthleteId",
                table: "RaceResults",
                columns: new[] { "RaceId", "AthleteId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RaceRoundResults_RaceResultId",
                table: "RaceRoundResults",
                column: "RaceResultId");

            migrationBuilder.CreateIndex(
                name: "IX_RaceRoundResults_RaceRoundId",
                table: "RaceRoundResults",
                column: "RaceRoundId");

            migrationBuilder.CreateIndex(
                name: "IX_RaceRounds_RaceId",
                table: "RaceRounds",
                column: "RaceId");

            migrationBuilder.CreateIndex(
                name: "IX_Races_AgeCategoryId",
                table: "Races",
                column: "AgeCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Races_CompetitionEditionId",
                table: "Races",
                column: "CompetitionEditionId");

            migrationBuilder.CreateIndex(
                name: "IX_Races_DataSourceId",
                table: "Races",
                column: "DataSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_RaceSjMetadatas_HillId",
                table: "RaceSjMetadatas",
                column: "HillId");

            migrationBuilder.CreateIndex(
                name: "IX_RaceSjMetadatas_RaceId",
                table: "RaceSjMetadatas",
                column: "RaceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RaceWeathers_RaceId",
                table: "RaceWeathers",
                column: "RaceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RaceXcMetadatas_CourseProfileId",
                table: "RaceXcMetadatas",
                column: "CourseProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_RaceXcMetadatas_RaceId",
                table: "RaceXcMetadatas",
                column: "RaceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RelayLegResults_AthleteId",
                table: "RelayLegResults",
                column: "AthleteId");

            migrationBuilder.CreateIndex(
                name: "IX_RelayLegResults_RelayRaceResultId",
                table: "RelayLegResults",
                column: "RelayRaceResultId");

            migrationBuilder.CreateIndex(
                name: "IX_RelayRaceResults_CountryId",
                table: "RelayRaceResults",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_RelayRaceResults_RaceId",
                table: "RelayRaceResults",
                column: "RaceId");

            migrationBuilder.CreateIndex(
                name: "IX_RelayRaceResults_TeamId",
                table: "RelayRaceResults",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_SeriesClassifications_CompetitionSeriesEditionId",
                table: "SeriesClassifications",
                column: "CompetitionSeriesEditionId");

            migrationBuilder.CreateIndex(
                name: "IX_SeriesStages_CompetitionEditionId",
                table: "SeriesStages",
                column: "CompetitionEditionId");

            migrationBuilder.CreateIndex(
                name: "IX_SeriesStages_CompetitionSeriesEditionId",
                table: "SeriesStages",
                column: "CompetitionSeriesEditionId");

            migrationBuilder.CreateIndex(
                name: "IX_SeriesStandings_AthleteId",
                table: "SeriesStandings",
                column: "AthleteId");

            migrationBuilder.CreateIndex(
                name: "IX_SeriesStandings_SeriesClassificationId",
                table: "SeriesStandings",
                column: "SeriesClassificationId");

            migrationBuilder.CreateIndex(
                name: "IX_SkiathlonSegmentResults_RaceResultRunId",
                table: "SkiathlonSegmentResults",
                column: "RaceResultRunId");

            migrationBuilder.CreateIndex(
                name: "IX_SkiFlyingRaceResults_RaceResultId",
                table: "SkiFlyingRaceResults",
                column: "RaceResultId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SkiJumpingJumpResults_SkiJumpingRaceResultId",
                table: "SkiJumpingJumpResults",
                column: "SkiJumpingRaceResultId");

            migrationBuilder.CreateIndex(
                name: "IX_SkiJumpingRaceResults_RaceResultId",
                table: "SkiJumpingRaceResults",
                column: "RaceResultId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SplitPoints_CourseProfileId",
                table: "SplitPoints",
                column: "CourseProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_StartListEntries_AthleteId",
                table: "StartListEntries",
                column: "AthleteId");

            migrationBuilder.CreateIndex(
                name: "IX_StartListEntries_StartListId",
                table: "StartListEntries",
                column: "StartListId");

            migrationBuilder.CreateIndex(
                name: "IX_StartLists_RaceId",
                table: "StartLists",
                column: "RaceId");

            migrationBuilder.CreateIndex(
                name: "IX_TeamMembers_AthleteId",
                table: "TeamMembers",
                column: "AthleteId");

            migrationBuilder.CreateIndex(
                name: "IX_TeamMembers_TeamId",
                table: "TeamMembers",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_CountryId",
                table: "Teams",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_DisciplineId",
                table: "Teams",
                column: "DisciplineId");

            migrationBuilder.CreateIndex(
                name: "IX_Venues_CountryId",
                table: "Venues",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_WcPointsScales_DisciplineId",
                table: "WcPointsScales",
                column: "DisciplineId");

            migrationBuilder.CreateIndex(
                name: "IX_WcPointsScales_SeasonId",
                table: "WcPointsScales",
                column: "SeasonId");

            migrationBuilder.CreateIndex(
                name: "IX_WorldCupStandings_AthleteId",
                table: "WorldCupStandings",
                column: "AthleteId");

            migrationBuilder.CreateIndex(
                name: "IX_WorldCupStandings_DisciplineId",
                table: "WorldCupStandings",
                column: "DisciplineId");

            migrationBuilder.CreateIndex(
                name: "IX_WorldCupStandings_SeasonId",
                table: "WorldCupStandings",
                column: "SeasonId");

            migrationBuilder.CreateIndex(
                name: "IX_XcLapTimes_RaceResultRunId",
                table: "XcLapTimes",
                column: "RaceResultRunId");

            migrationBuilder.CreateIndex(
                name: "IX_XcSplitTimes_RaceResultRunId",
                table: "XcSplitTimes",
                column: "RaceResultRunId");

            migrationBuilder.CreateIndex(
                name: "IX_XcSplitTimes_SplitPointId",
                table: "XcSplitTimes",
                column: "SplitPointId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlpineCombinedResults");

            migrationBuilder.DropTable(
                name: "AlpineCourseProfiles");

            migrationBuilder.DropTable(
                name: "AlpineSectorTimes");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AthleteDisciplines");

            migrationBuilder.DropTable(
                name: "AthleteExternalIds");

            migrationBuilder.DropTable(
                name: "AthleteNationalities");

            migrationBuilder.DropTable(
                name: "AthletePointsRankings");

            migrationBuilder.DropTable(
                name: "BiathlonLapTimes");

            migrationBuilder.DropTable(
                name: "BiathlonRelayShootingStages");

            migrationBuilder.DropTable(
                name: "BiathlonShotDetails");

            migrationBuilder.DropTable(
                name: "CompetitionNameHistories");

            migrationBuilder.DropTable(
                name: "CrossCountryRelayLegResults");

            migrationBuilder.DropTable(
                name: "GoverningBodies");

            migrationBuilder.DropTable(
                name: "HillProfileHistories");

            migrationBuilder.DropTable(
                name: "NationsCupStandings");

            migrationBuilder.DropTable(
                name: "NordicCombinedRelayLegResults");

            migrationBuilder.DropTable(
                name: "OfficialRecords");

            migrationBuilder.DropTable(
                name: "ParallelDuelResults");

            migrationBuilder.DropTable(
                name: "RaceBiathlonMetadatas");

            migrationBuilder.DropTable(
                name: "RaceNcMetadatas");

            migrationBuilder.DropTable(
                name: "RaceResultCorrections");

            migrationBuilder.DropTable(
                name: "RaceRoundResults");

            migrationBuilder.DropTable(
                name: "RaceSjMetadatas");

            migrationBuilder.DropTable(
                name: "RaceWeathers");

            migrationBuilder.DropTable(
                name: "RaceXcMetadatas");

            migrationBuilder.DropTable(
                name: "SeriesStages");

            migrationBuilder.DropTable(
                name: "SeriesStandings");

            migrationBuilder.DropTable(
                name: "SkiathlonSegmentResults");

            migrationBuilder.DropTable(
                name: "SkiFlyingRaceResults");

            migrationBuilder.DropTable(
                name: "SkiJumpingJumpResults");

            migrationBuilder.DropTable(
                name: "StartListEntries");

            migrationBuilder.DropTable(
                name: "TeamMembers");

            migrationBuilder.DropTable(
                name: "WcPointsScales");

            migrationBuilder.DropTable(
                name: "WorldCupStandings");

            migrationBuilder.DropTable(
                name: "XcLapTimes");

            migrationBuilder.DropTable(
                name: "XcSplitTimes");

            migrationBuilder.DropTable(
                name: "RaceAlpineMetadatas");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "BiathlonRelayLegResults");

            migrationBuilder.DropTable(
                name: "BiathlonShootingStages");

            migrationBuilder.DropTable(
                name: "NordicCombinedRaceResults");

            migrationBuilder.DropTable(
                name: "RaceRounds");

            migrationBuilder.DropTable(
                name: "Hills");

            migrationBuilder.DropTable(
                name: "SeriesClassifications");

            migrationBuilder.DropTable(
                name: "SkiJumpingRaceResults");

            migrationBuilder.DropTable(
                name: "StartLists");

            migrationBuilder.DropTable(
                name: "RaceResultRuns");

            migrationBuilder.DropTable(
                name: "SplitPoints");

            migrationBuilder.DropTable(
                name: "RelayLegResults");

            migrationBuilder.DropTable(
                name: "BiathlonRaceResults");

            migrationBuilder.DropTable(
                name: "CompetitionSeriesEditions");

            migrationBuilder.DropTable(
                name: "CourseProfiles");

            migrationBuilder.DropTable(
                name: "RelayRaceResults");

            migrationBuilder.DropTable(
                name: "RaceResults");

            migrationBuilder.DropTable(
                name: "CompetitionSeries");

            migrationBuilder.DropTable(
                name: "Teams");

            migrationBuilder.DropTable(
                name: "Athletes");

            migrationBuilder.DropTable(
                name: "Races");

            migrationBuilder.DropTable(
                name: "NationalFederations");

            migrationBuilder.DropTable(
                name: "AgeCategories");

            migrationBuilder.DropTable(
                name: "CompetitionEditions");

            migrationBuilder.DropTable(
                name: "Competitions");

            migrationBuilder.DropTable(
                name: "DataSources");

            migrationBuilder.DropTable(
                name: "Seasons");

            migrationBuilder.DropTable(
                name: "Venues");

            migrationBuilder.DropTable(
                name: "Disciplines");

            migrationBuilder.DropTable(
                name: "Countries");
        }
    }
}
