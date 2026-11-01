namespace Coordi.Shared.Abstractions.Navigation;

public interface INavigationService
{
    Task NavigateToAsync<TViewModel>(object? parameter = null);
    Task NavigateToShellRouteAsync(string route);
    Task NavigateBackAsync(object? result = null);
    bool NavigateToDefaultShellItem();
    void QuitApp();
}

public interface IQueryParameter
{
    const string Key = "parameter";
    void ApplyQueryParameter(object? parameter);
}

public interface IResultHandler
{
    void ApplyResult(object? result);
}
