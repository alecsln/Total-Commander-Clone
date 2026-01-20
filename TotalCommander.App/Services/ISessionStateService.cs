namespace TotalCommander.App.Services;

public interface ISessionStateService
{
    Task<AppSessionState?> LoadAsync();
    Task SaveAsync(AppSessionState state);
}
