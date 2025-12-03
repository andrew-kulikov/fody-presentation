using System.Threading.Tasks;
using FodyPresentation;

public abstract class ControllerBase
{
    public void Start()
    {
        OnStartAsync().AvoidOnobserved();
    }

    protected abstract Task OnStartAsync();
}
