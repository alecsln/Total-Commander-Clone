using System.IO;
using System.Text.Json;

namespace TotalCommander.App.Services;

public class SessionStateService : ISessionStateService
{
    private readonly string _sessionFilePath;

    public SessionStateService()
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TotalCommander");
        
        Directory.CreateDirectory(appDataPath);
        _sessionFilePath = Path.Combine(appDataPath, "session.json");
    }

    public async Task<AppSessionState?> LoadAsync()
    {
        try
        {
            if (!File.Exists(_sessionFilePath))
                return null;

            var json = await File.ReadAllTextAsync(_sessionFilePath);
            return JsonSerializer.Deserialize<AppSessionState>(json);
        }
        catch
        {
            // If load fails, return null (will use defaults)
            return null;
        }
    }

    public async Task SaveAsync(AppSessionState state)
    {
        try
        {
            var json = JsonSerializer.Serialize(state, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            
            await File.WriteAllTextAsync(_sessionFilePath, json);
        }
        catch
        {
            // Silently fail - don't block shutdown
        }
    }
}
