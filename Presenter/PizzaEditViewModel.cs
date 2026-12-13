using System.Globalization;
using PizzaLogic;
using Shared;

namespace Presenter.ViewModels;

/// <summary>ViewModel отдельного окна добавления или редактирования пиццы.</summary>
public sealed class PizzaEditViewModel : ViewModel
{
    private readonly ILogic _logic;
    private readonly int? _pizzaId;
    private readonly Action _refreshPizzas;
    private string _name = string.Empty;
    private string _priceText = string.Empty;
    private string _sizeText = string.Empty;
    private bool _isHealthy;
    private string _statusMessage = string.Empty;

    public string WindowTitle => _pizzaId.HasValue ? "Редактирование пиццы" : "Добавление пиццы";

    public string Name
    {
        get => _name;
        set => SetField(ref _name, value);
    }

    public string PriceText
    {
        get => _priceText;
        set => SetField(ref _priceText, value);
    }

    public string SizeText
    {
        get => _sizeText;
        set => SetField(ref _sizeText, value);
    }

    public bool IsHealthy
    {
        get => _isHealthy;
        set => SetField(ref _isHealthy, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetField(ref _statusMessage, value);
    }

    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }

    public PizzaEditViewModel(ILogic logic, PizzaDto? pizza, Action refreshPizzas)
    {
        _logic = logic ?? throw new ArgumentNullException(nameof(logic));
        _refreshPizzas = refreshPizzas ?? throw new ArgumentNullException(nameof(refreshPizzas));

        if (pizza is not null)
        {
            _pizzaId = pizza.Id;
            _name = pizza.Name;
            _priceText = pizza.Price.ToString(CultureInfo.CurrentCulture);
            _sizeText = pizza.Size.ToString(CultureInfo.CurrentCulture);
            _isHealthy = pizza.IsHealthy;
        }

        SaveCommand = new RelayCommand(Save);
        CancelCommand = new RelayCommand(RequestClose);
    }

    public override void Initialize()
    {
        NotifyReady();
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            StatusMessage = "Введите название пиццы.";
            return;
        }

        if (!decimal.TryParse(PriceText, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal price) || price <= 0)
        {
            StatusMessage = "Цена должна быть положительным числом.";
            return;
        }

        if (!int.TryParse(SizeText, NumberStyles.Integer, CultureInfo.CurrentCulture, out int size) || size <= 0)
        {
            StatusMessage = "Размер должен быть положительным целым числом.";
            return;
        }

        try
        {
            if (_pizzaId.HasValue)
            {
                bool updated = _logic.Update(_pizzaId.Value, Name.Trim(), price, IsHealthy, size);
                if (!updated)
                {
                    StatusMessage = "Пицца не найдена.";
                    return;
                }
            }
            else
            {
                _logic.Create(Name.Trim(), price, IsHealthy, size);
            }

            _refreshPizzas();
            RequestClose();
        }
        catch (Exception exception)
        {
            StatusMessage = exception.Message;
        }
    }
}
