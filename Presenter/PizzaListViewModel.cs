using System.ComponentModel;
using System.Globalization;
using PizzaLogic;
using Presenter;
using Shared;

namespace Presenter.ViewModels;

/// <summary>ViewModel главного окна: список, фильтрация и операции с пиццами.</summary>
public sealed class PizzaListViewModel : ViewModel
{
    private readonly ILogic _logic;
    private PizzaDto? _selectedPizza;
    private string _minPriceText = string.Empty;
    private string _maxPriceText = string.Empty;
    private string _statusMessage = string.Empty;
    private string _statisticsText = string.Empty;

    public BindingList<PizzaDto> Pizzas { get; } = new();

    public PizzaDto? SelectedPizza
    {
        get => _selectedPizza;
        set
        {
            if (SetField(ref _selectedPizza, value))
            {
                EditPizzaCommand.RaiseCanExecuteChanged();
                DeletePizzaCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string MinPriceText
    {
        get => _minPriceText;
        set => SetField(ref _minPriceText, value);
    }

    public string MaxPriceText
    {
        get => _maxPriceText;
        set => SetField(ref _maxPriceText, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetField(ref _statusMessage, value);
    }

    public string StatisticsText
    {
        get => _statisticsText;
        set => SetField(ref _statisticsText, value);
    }

    public RelayCommand AddPizzaCommand { get; }
    public RelayCommand EditPizzaCommand { get; }
    public RelayCommand DeletePizzaCommand { get; }
    public RelayCommand RefreshCommand { get; }
    public RelayCommand FilterCommand { get; }
    public RelayCommand ResetFilterCommand { get; }
    public RelayCommand StatisticsCommand { get; }
    public RelayCommand OpenDiscountsCommand { get; }

    public event Action<PizzaDto?>? PizzaEditorRequested;
    public event Action? DiscountsWindowRequested;

    public PizzaListViewModel(ILogic logic)
    {
        _logic = logic ?? throw new ArgumentNullException(nameof(logic));
        AddPizzaCommand = new RelayCommand(() => PizzaEditorRequested?.Invoke(null));
        EditPizzaCommand = new RelayCommand(RequestEdit, () => SelectedPizza is not null);
        DeletePizzaCommand = new RelayCommand(DeleteSelected, () => SelectedPizza is not null);
        RefreshCommand = new RelayCommand(Refresh);
        FilterCommand = new RelayCommand(FilterByPrice);
        ResetFilterCommand = new RelayCommand(ResetFilter);
        StatisticsCommand = new RelayCommand(ShowStatistics);
        OpenDiscountsCommand = new RelayCommand(() => DiscountsWindowRequested?.Invoke());
    }

    public override void Initialize()
    {
        Refresh();
        NotifyReady();
    }

    public void RefreshData()
    {
        Refresh();
    }

    private void ApplyPizzas(List<PizzaDto> dtos)
    {
        int? selectedId = SelectedPizza?.Id;

        Pizzas.RaiseListChangedEvents = false;
        Pizzas.Clear();
        foreach (PizzaDto pizza in dtos)
            Pizzas.Add(pizza);
        Pizzas.RaiseListChangedEvents = true;
        Pizzas.ResetBindings();

        SelectedPizza = selectedId.HasValue
            ? Pizzas.FirstOrDefault(pizza => pizza.Id == selectedId.Value)
            : null;
    }

    private void RequestEdit()
    {
        if (SelectedPizza is not null)
            PizzaEditorRequested?.Invoke(SelectedPizza);
    }

    private void DeleteSelected()
    {
        if (SelectedPizza is null)
            return;

        try
        {
            bool deleted = _logic.Delete(SelectedPizza.Id);
            StatusMessage = deleted ? "Пицца удалена." : "Пицца не найдена.";
            if (deleted)
                Refresh();
        }
        catch (Exception exception)
        {
            StatusMessage = exception.Message;
        }
    }

    private void Refresh()
    {
        try
        {
            ApplyPizzas(DtoMapper.ToDto(_logic.ReadAll(), _logic.GetDiscountedPrice));
            StatusMessage = "Список пицц обновлён.";
        }
        catch (Exception exception)
        {
            StatusMessage = exception.Message;
        }
    }

    private void FilterByPrice()
    {
        if (!decimal.TryParse(MinPriceText, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal minPrice) ||
            !decimal.TryParse(MaxPriceText, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal maxPrice))
        {
            StatusMessage = "Введите корректные минимальную и максимальную цены.";
            return;
        }

        if (minPrice < 0 || maxPrice < minPrice)
        {
            StatusMessage = "Проверьте границы диапазона цен.";
            return;
        }

        try
        {
            ApplyPizzas(DtoMapper.ToDto(_logic.FilterByPrice(minPrice, maxPrice), _logic.GetDiscountedPrice));
            StatusMessage = $"Показаны пиццы в диапазоне от {minPrice} до {maxPrice} руб.";
        }
        catch (Exception exception)
        {
            StatusMessage = exception.Message;
        }
    }

    private void ResetFilter()
    {
        MinPriceText = string.Empty;
        MaxPriceText = string.Empty;
        Refresh();
    }

    private void ShowStatistics()
    {
        try
        {
            StatisticsText = _logic.GetStatistics();
            StatusMessage = "Статистика рассчитана.";
        }
        catch (Exception exception)
        {
            StatusMessage = exception.Message;
        }
    }
}
