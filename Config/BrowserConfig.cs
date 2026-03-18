using Microsoft.Extensions.Configuration;

namespace LabirintTests.Config;

public static class BrowserConfig
{
    private static readonly IConfigurationRoot Configuration;
    
    static BrowserConfig()
    {
        Configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();
    }
    
    public static string Browser => GetValue("browser", "chromium");
    public static bool Headless => GetBoolValue("headless", false);
    public static string BaseUrl => GetValue("baseUrl", "https://www.labirint.ru");
    public static int NavigationTimeout => GetIntValue("navigationTimeout", 30000);
    public static int ElementTimeout => GetIntValue("elementTimeout", 5000);
    public static int ViewportWidth => GetIntValue("viewport:width", 1920);
    public static int ViewportHeight => GetIntValue("viewport:height", 1080);
    
    private static string GetValue(string key, string defaultValue)
    {
        return Configuration[key] ?? defaultValue;
    }
    
    private static bool GetBoolValue(string key, bool defaultValue)
    {
        var value = Configuration[key];
        return value != null ? bool.Parse(value) : defaultValue;
    }
    
    private static int GetIntValue(string key, int defaultValue)
    {
        var value = Configuration[key];
        return value != null ? int.Parse(value) : defaultValue;
    }
}