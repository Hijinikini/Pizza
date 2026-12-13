using System.Windows;
using PizzaLogic;
using Presenter;
using PizzaWpf.Views;

namespace PizzaWpf;

public partial class App : Application
{
    private ViewManager? _viewManager;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        ILogic logic = CompositionRoot.CreateLogic();
        _viewManager = new ViewManager(logic);
        _viewManager.Start();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _viewManager?.Dispose();
        CompositionRoot.Dispose();
        base.OnExit(e);
    }
}
