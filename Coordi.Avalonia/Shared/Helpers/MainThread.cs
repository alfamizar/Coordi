using Avalonia.Threading;

namespace Coordi.Shared.Helpers;

public static class MainThread
{
    public static Task InvokeOnMainThreadAsync(Action action)
    {
        if (Dispatcher.UIThread.CheckAccess())
        {
            action();
            return Task.CompletedTask;
        }

        return Dispatcher.UIThread.InvokeAsync(action).GetTask();
    }

    public static Task<T> InvokeOnMainThreadAsync<T>(Func<T> func)
    {
        if (Dispatcher.UIThread.CheckAccess())
        {
            return Task.FromResult(func());
        }

        return Dispatcher.UIThread.InvokeAsync(func).GetTask();
    }

    public static Task InvokeOnMainThreadAsync(Func<Task> asyncFunc)
    {
        if (Dispatcher.UIThread.CheckAccess())
        {
            return asyncFunc();
        }

        return Dispatcher.UIThread.InvokeAsync(asyncFunc);
    }
}
