using PizzaLogic;
using Shared;

namespace Presenter.ViewModels;

/// <summary>Создаёт ViewModel и сообщает ViewManager об их готовности и закрытии.</summary>
public sealed class ViewModelManager
{
    private readonly ILogic _logic;
    private readonly List<ViewModel> _viewModels = new();
    private PizzaListViewModel? _mainViewModel;

    public event Action<ViewModel>? ViewModelReady;
    public event Action<ViewModel>? ViewModelCloseRequested;

    public ViewModelManager(ILogic logic)
    {
        _logic = logic ?? throw new ArgumentNullException(nameof(logic));
    }

    public void Start()
    {
        if (_mainViewModel is not null)
            return;

        _mainViewModel = new PizzaListViewModel(_logic);
        _mainViewModel.PizzaEditorRequested += OpenPizzaEditor;
        _mainViewModel.DiscountsWindowRequested += OpenDiscountsWindow;
        Register(_mainViewModel);
    }

    /// <summary>Вызывается ViewManager после закрытия окна.</summary>
    public void NotifyViewClosed(ViewModel viewModel)
    {
        if (!_viewModels.Remove(viewModel))
            return;

        viewModel.Ready -= OnViewModelReady;
        viewModel.CloseRequested -= OnViewModelCloseRequested;

        if (viewModel is PizzaListViewModel mainViewModel)
        {
            mainViewModel.PizzaEditorRequested -= OpenPizzaEditor;
            mainViewModel.DiscountsWindowRequested -= OpenDiscountsWindow;
        }
    }

    private void Register(ViewModel viewModel)
    {
        _viewModels.Add(viewModel);
        viewModel.Ready += OnViewModelReady;
        viewModel.CloseRequested += OnViewModelCloseRequested;
        viewModel.Initialize();
    }

    private void OpenPizzaEditor(PizzaDto? pizza)
    {
        Register(new PizzaEditViewModel(_logic, pizza, _mainViewModel!.RefreshData));
    }

    private void OpenDiscountsWindow()
    {
        Register(new DiscountsViewModel(_logic, _mainViewModel!.RefreshData));
    }

    private void OnViewModelReady(ViewModel viewModel)
    {
        ViewModelReady?.Invoke(viewModel);
    }

    private void OnViewModelCloseRequested(ViewModel viewModel)
    {
        ViewModelCloseRequested?.Invoke(viewModel);
    }
}
