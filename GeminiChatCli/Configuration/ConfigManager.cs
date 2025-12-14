using System.Text.Json;

namespace GeminiChatCli.Configuration;

public class ConfigManager
{
    private const string ConfigFileName = "config.json";
    private readonly string _configPath;

    public ConfigManager()
    {
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var appFolder = Path.Combine(appDataPath, "GeminiChatCli");
        Directory.CreateDirectory(appFolder);
        _configPath = Path.Combine(appFolder, ConfigFileName);
    }

    public AppSettings LoadSettings()
    {
        if (!File.Exists(_configPath))
        {
            var defaultSettings = new AppSettings();
            SaveSettings(defaultSettings);
            return defaultSettings;
        }

        try
        {
            var json = File.ReadAllText(_configPath);
            var settings = JsonSerializer.Deserialize<AppSettings>(json);
            return settings ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    public void SaveSettings(AppSettings settings)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        var json = JsonSerializer.Serialize(settings, options);
        File.WriteAllText(_configPath, json);
    }

    public bool HasApiKey()
    {
        var settings = LoadSettings();
        return !string.IsNullOrWhiteSpace(settings.ApiKey);
    }

    public void SetApiKey(string apiKey)
    {
        var settings = LoadSettings();
        settings.ApiKey = apiKey;
        SaveSettings(settings);
    }

    public string GetConfigPath()
    {
        return _configPath;
    }
}
