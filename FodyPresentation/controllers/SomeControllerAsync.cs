using System.Threading.Tasks;

public class SomeControllerAsync : ControllerBase
{
    private SomeView _view;

    protected override async Task OnStartAsync()
    {
        _view = new();
        Log.Info("Before DoSomething");
        await DoSomethingAsync();
        Log.Info("After DoSomething");
        _view.HideButton();
    }

    private async Task DoSomethingAsync()
    {
        Game.Instance.MarshalAsync(HandleViewClosed);
        await SendAnalyticsAsync();
        Log.Info("Finished DoSomething");
    }

    private void HandleViewClosed()
    {
        _view.Dispose();
        _view = null;
        Log.Info("Disposed view on the next frame");
    }

    private async Task SendAnalyticsAsync()
    {
        await Task.Delay(20);
    }
}
