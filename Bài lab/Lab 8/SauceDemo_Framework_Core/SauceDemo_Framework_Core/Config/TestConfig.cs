namespace SauceDemo_Framework_Core.Config;

public static class TestConfig
{
    private static readonly IConfigurationRoot Configuration =
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("Config/appsettings.json", optional: false, reloadOnChange: false)
            .Build();

    private static IConfigurationSection Settings => Configuration.GetSection("SauceDemo");

    public static string Url => Settings["Url"] ?? throw new InvalidOperationException("Thiếu SauceDemo:Url");
    public static string Browser => Settings["Browser"] ?? "Chrome";
    public static int TimeoutSeconds => int.TryParse(Settings["TimeoutSeconds"], out var value) ? value : 10;
    public static bool Headless =>
     Environment.GetEnvironmentVariable("HEADLESS") is { Length: > 0 } env
         ? env.Equals("true", StringComparison.OrdinalIgnoreCase)
         : bool.TryParse(Settings["Headless"], out var value) && value;
}
