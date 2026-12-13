using System.Windows;
using Presenter.ViewModels;

namespace PizzaWpf.Views;

/// <summary>Базовое представление. Получает свою ViewModel и назначает DataContext.</summary>
public class View : Window
{
    public ViewModel ViewModel { get; }
    public event Action<View>? ViewClosed;

    protected View(ViewModel viewModel)
    {
        ViewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        DataContext = ViewModel;
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        ViewClosed?.Invoke(this);
    }
}
