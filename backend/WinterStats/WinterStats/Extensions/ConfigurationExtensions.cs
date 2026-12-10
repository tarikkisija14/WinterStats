namespace WinterStats.Extensions;

public static class ConfigurationExtensions
{
    public static string GetRequiredValue(this IConfiguration config, string key)
    {
        var value = config[key];
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Required configuration key '{key}' is missing or empty.");
        return value;
    }
}
