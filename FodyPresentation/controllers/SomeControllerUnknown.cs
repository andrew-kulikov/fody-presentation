using System.Threading.Tasks;

public class SomeControllerUnknown : ControllerBase
{
    private SomeView _view;
    private FeatureFlags _featureFlags = new();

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

        if (_featureFlags.IsEnabled("SendAnalytics"))
        {
            await SendAnalyticsAsync();
        }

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
