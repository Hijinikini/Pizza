using System.ComponentModel;
using System.Globalization;
using PizzaLogic;
using Presenter;
using Shared;

namespace Presenter.ViewModels;

/// <summary>ViewModel окна управления правилами скидок.</summary>
public sealed class DiscountsViewModel : ViewModel
{
    private readonly ILogic _logic;
    private readonly Action _refreshPizzas;

    private DiscountDto? _selectedDiscount;
    private string _sizeText = string.Empty;
    private string _discountPercentText = string.Empty;
    private string _statusMessage = string.Empty;

    public BindingList<DiscountDto> Discounts { get; } = new();

    public DiscountDto? SelectedDiscount
    {
        get => _selectedDiscount;
        set
        {
            if (SetField(ref _selectedDiscount, value))
            {
                DeleteCommand.RaiseCanExecuteChanged();
                if (value is not null)
                {
                    SizeText = value.Size.ToString(CultureInfo.CurrentCulture);
                    DiscountPercentText = value.DiscountPercent.ToString(CultureInfo.CurrentCulture);
                }
            }
        }
    }

    public string SizeText
    {
        get => _sizeText;
        set => SetField(ref _sizeText, value);
    }

    public string DiscountPercentText
    {
        get => _discountPercentText;
        set => SetField(ref _discountPercentText, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetField(ref _statusMessage, value);
    }

    public RelayCommand SaveCommand { get; }
    public RelayCommand DeleteCommand { get; }
    public RelayCommand RefreshCommand { get; }
    public RelayCommand CloseCommand { get; }

    public DiscountsViewModel(ILogic logic, Action refreshPizzas)
    {
        _logic = logic ?? throw new ArgumentNullException(nameof(logic));
        _refreshPizzas = refreshPizzas ?? throw new ArgumentNullException(nameof(refreshPizzas));

        SaveCommand = new RelayCommand(Save);
        DeleteCommand = new RelayCommand(DeleteSelected, () => SelectedDiscount is not null);
        RefreshCommand = new RelayCommand(Refresh);
        CloseCommand = new RelayCommand(RequestClose);
    }

    public override void Initialize()
    {
        Refresh();
        NotifyReady();
    }

    private void ApplyDiscounts(List<DiscountDto> dtos)
    {
        int? selectedId = SelectedDiscount?.Id;

        Discounts.RaiseListChangedEvents = false;
        Discounts.Clear();
        foreach (DiscountDto discount in dtos)
            Discounts.Add(discount);
        Discounts.RaiseListChangedEvents = true;
        Discounts.ResetBindings();

        SelectedDiscount = selectedId.HasValue
            ? Discounts.FirstOrDefault(discount => discount.Id == selectedId.Value)
            : null;
    }

    private void Refresh()
    {
        try
        {
            ApplyDiscounts(DtoMapper.ToDto(_logic.ReadDiscounts()));
            StatusMessage = "Список скидок обновлён.";
        }
        catch (Exception exception)
        {
            StatusMessage = exception.Message;
        }
    }

    private void Save()
    {
        if (!int.TryParse(SizeText, NumberStyles.Integer, CultureInfo.CurrentCulture, out int size) || size <= 0)
        {
            StatusMessage = "Размер должен быть положительным целым числом.";
            return;
        }

        if (!decimal.TryParse(DiscountPercentText, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal percent) ||
            percent < 0 || percent > 100)
        {
            StatusMessage = "Скидка должна быть числом от 0 до 100.";
            return;
        }

        try
        {
            _logic.SaveSizeDiscount(size, percent);
            Refresh();
            _refreshPizzas();
            StatusMessage = $"Для размера {size} см установлена скидка {percent:0.##}%.";
        }
        catch (Exception exception)
        {
            StatusMessage = exception.Message;
        }
    }

    private void DeleteSelected()
    {
        if (SelectedDiscount is null)
            return;

        try
        {
            bool deleted = _logic.DeleteSizeDiscount(SelectedDiscount.Id);
            StatusMessage = deleted ? "Правило скидки удалено." : "Правило скидки не найдено.";
            if (deleted)
            {
                Refresh();
                _refreshPizzas();
            }
        }
        catch (Exception exception)
        {
            StatusMessage = exception.Message;
        }
    }
}
