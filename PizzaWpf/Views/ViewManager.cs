using System.Windows;
using PizzaLogic;
using Presenter.ViewModels;

namespace PizzaWpf.Views;

/// <summary>Создаёт окна для готовых ViewModel и управляет временем их жизни.</summary>
public sealed class ViewManager
{
    private readonly ViewModelManager _viewModelManager;
    private readonly Dictionary<ViewModel, View> _views = new();

    public ViewManager(ILogic logic)
    {
        _viewModelManager = new ViewModelManager(logic);
        _viewModelManager.ViewModelReady += ShowView;
        _viewModelManager.ViewModelCloseRequested += CloseView;
    }

    public void Start()
    {
        _viewModelManager.Start();
    }

    public void Dispose()
    {
        _viewModelManager.ViewModelReady -= ShowView;
        _viewModelManager.ViewModelCloseRequested -= CloseView;
    }

    private void ShowView(ViewModel viewModel)
    {
        View view = CreateView(viewModel);

        _views.Add(viewModel, view);
        view.ViewClosed += OnViewClosed;

        if (view is MainWindow mainWindow)
        {
            Application.Current.MainWindow = mainWindow;
        }
        else if (Application.Current.MainWindow is not null)
        {
            view.Owner = Application.Current.MainWindow;
        }

        view.Show();
    }


    private static View CreateView(ViewModel viewModel)
    {
        if (viewModel is PizzaListViewModel pizzaListViewModel)
        {
            MainWindow window = new(pizzaListViewModel);
            window.DiscountsButton.ActionCommand = pizzaListViewModel.OpenDiscountsCommand;
            window.FilterButton.ActionCommand = pizzaListViewModel.FilterCommand;
            window.ResetFilterButton.ActionCommand = pizzaListViewModel.ResetFilterCommand;
            window.AddPizzaButton.ActionCommand = pizzaListViewModel.AddPizzaCommand;
            window.EditPizzaButton.ActionCommand = pizzaListViewModel.EditPizzaCommand;
            window.DeletePizzaButton.ActionCommand = pizzaListViewModel.DeletePizzaCommand;
            window.RefreshButton.ActionCommand = pizzaListViewModel.RefreshCommand;
            window.StatisticsButton.ActionCommand = pizzaListViewModel.StatisticsCommand;
            return window;
        }

        if (viewModel is PizzaEditViewModel pizzaEditViewModel)
        {
            PizzaEditWindow window = new(pizzaEditViewModel);
            window.SaveButton.ActionCommand = pizzaEditViewModel.SaveCommand;
            window.CancelButton.ActionCommand = pizzaEditViewModel.CancelCommand;
            return window;
        }

        if (viewModel is DiscountsViewModel discountsViewModel)
        {
            DiscountsWindow window = new(discountsViewModel);
            window.SaveDiscountButton.ActionCommand = discountsViewModel.SaveCommand;
            window.DeleteDiscountButton.ActionCommand = discountsViewModel.DeleteCommand;
            window.RefreshDiscountsButton.ActionCommand = discountsViewModel.RefreshCommand;
            window.CloseDiscountsButton.ActionCommand = discountsViewModel.CloseCommand;
            return window;
        }

        throw new InvalidOperationException("Для этой ViewModel не зарегистрировано представление.");
    }

    private void CloseView(ViewModel viewModel)
    {
        if (_views.TryGetValue(viewModel, out View view))
            view.Close();
    }

    private void OnViewClosed(View view)
    {
        view.ViewClosed -= OnViewClosed;
        _views.Remove(view.ViewModel);
        _viewModelManager.NotifyViewClosed(view.ViewModel);

        if (view is MainWindow)
        {
            foreach (View childView in _views.Values.ToArray())
                childView.Close();

            Application.Current.Shutdown();
        }
    }
}
