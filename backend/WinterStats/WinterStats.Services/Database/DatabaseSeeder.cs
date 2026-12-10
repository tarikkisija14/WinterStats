using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WinterStats.Services.Database.Entities;

namespace WinterStats.Services.Database;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context,
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole<int>> roleManager)
    {
        await SeedRolesAsync(roleManager);
        await SeedUsersAsync(userManager);
        await SeedReferenceDataAsync(context);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole<int>> roleManager)
    {
        foreach (var role in new[] { "Admin", "Editor" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole<int>(role));
        }
    }

    private static async Task SeedUsersAsync(UserManager<AppUser> userManager)
    {
        async Task EnsureUserAsync(string firstName, string lastName, string username, string email, string password, string role)
        {
            var user = await userManager.FindByNameAsync(username);
            if (user == null)
            {
                user = new AppUser
                {
                    UserName = username,
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    CreatedAt = DateTime.UtcNow
                };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded) return;
            }
            if (!await userManager.IsInRoleAsync(user, role))
                await userManager.AddToRoleAsync(user, role);
        }

        await EnsureUserAsync("Admin", "WinterStats", "admin", "admin@winterstats.com", "Admin123!", "Admin");
        await EnsureUserAsync("Editor", "WinterStats", "editor", "editor@winterstats.com", "Editor123!", "Editor");
    }

    private static async Task SeedReferenceDataAsync(ApplicationDbContext context)
    {
        // Disciplines
        async Task EnsureDiscipline(string name, string code)
        {
            if (!await context.Disciplines.AnyAsync(x => x.Code == code))
                context.Disciplines.Add(new Discipline { Name = name, Code = code });
        }

        await EnsureDiscipline("Alpine Skiing", "ALP");
        await EnsureDiscipline("Cross-Country Skiing", "XC");
        await EnsureDiscipline("Ski Jumping", "SJ");
        await EnsureDiscipline("Nordic Combined", "NC");
        await EnsureDiscipline("Biathlon", "BIA");
        await context.SaveChangesAsync();

        // Age categories
        async Task EnsureAgeCategory(string name, string code, int? minAge, int? maxAge)
        {
            if (!await context.AgeCategories.AnyAsync(x => x.Code == code))
                context.AgeCategories.Add(new AgeCategory { Name = name, Code = code, MinAge = minAge, MaxAge = maxAge });
        }

        await EnsureAgeCategory("Senior", "SR", 20, null);
        await EnsureAgeCategory("Junior", "JR", 16, 20);
        await EnsureAgeCategory("Youth", "YTH", null, 16);
        await context.SaveChangesAsync();

        // Governing bodies
        async Task EnsureGoverningBody(string name, string code, string? website)
        {
            if (!await context.GoverningBodies.AnyAsync(x => x.Code == code))
                context.GoverningBodies.Add(new GoverningBody { Name = name, Code = code, Website = website });
        }

        await EnsureGoverningBody("International Ski and Snowboard Federation", "FIS", "https://www.fis-ski.com");
        await EnsureGoverningBody("International Biathlon Union", "IBU", "https://www.biathlonworld.com");
        await EnsureGoverningBody("International Olympic Committee", "IOC", "https://olympics.com");
        await context.SaveChangesAsync();

        // Data sources
        async Task EnsureDataSource(string name, string baseUrl)
        {
            if (!await context.DataSources.AnyAsync(x => x.Name == name))
                context.DataSources.Add(new DataSource { Name = name, BaseUrl = baseUrl, IsActive = true });
        }

        await EnsureDataSource("FIS Official Results", "https://www.fis-ski.com");
        await EnsureDataSource("IBU Official Results", "https://www.biathlonworld.com");
        await context.SaveChangesAsync();

        // WC seasons
        async Task EnsureSeason(string name, int startYear, int endYear, DateOnly startDate, DateOnly endDate)
        {
            if (!await context.Seasons.AnyAsync(x => x.StartYear == startYear && x.EndYear == endYear))
                context.Seasons.Add(new WsSeason { Name = name, StartYear = startYear, EndYear = endYear, StartDate = startDate, EndDate = endDate });
        }

        await EnsureSeason("2022/23", 2022, 2023, new DateOnly(2022, 10, 1), new DateOnly(2023, 3, 31));
        await EnsureSeason("2023/24", 2023, 2024, new DateOnly(2023, 10, 1), new DateOnly(2024, 3, 31));
        await EnsureSeason("2024/25", 2024, 2025, new DateOnly(2024, 10, 1), new DateOnly(2025, 3, 31));
        await context.SaveChangesAsync();
    }
}
