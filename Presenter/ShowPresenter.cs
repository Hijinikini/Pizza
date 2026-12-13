
using PizzaLogic;
using Shared;

namespace Presenter;

/// <summary>
/// Посредник между View и бизнес-логикой.
/// Обрабатывает события и обновляет представление.
/// </summary>
public sealed class ShowPresenter
{
    private readonly IView _view;
    private readonly ILogic _logic;

    public ShowPresenter(IView view, ILogic logic)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _logic = logic ?? throw new ArgumentNullException(nameof(logic));

        Subscribe();
    }

    /// <summary>
    /// Подписывается на события View и Model.
    /// </summary>
    private void Subscribe()
    {
        // События View
        _view.ViewLoaded += OnViewLoaded;
        _view.ViewClosed += OnViewClosed;
        _view.AddPizzaRequested += OnAddPizza;
        _view.UpdatePizzaRequested += OnUpdatePizza;
        _view.DeletePizzaRequested += OnDeletePizza;
        _view.RefreshRequested += OnRefresh;
        _view.FilterRequested += OnFilter;
        _view.StatisticsRequested += OnStatistics;
        _view.SaveDiscountRequested += OnSaveDiscount;
        _view.DeleteDiscountRequested += OnDeleteDiscount;

        // События Model
        _logic.PizzasUpdated += OnPizzasUpdated;
        _logic.DiscountsUpdated += OnDiscountsUpdated;
    }

    /// <summary>
    /// Отписывается от событий View и Model.
    /// </summary>
    private void Unsubscribe()
    {
        // События View
        _view.ViewLoaded -= OnViewLoaded;
        _view.ViewClosed -= OnViewClosed;
        _view.AddPizzaRequested -= OnAddPizza;
        _view.UpdatePizzaRequested -= OnUpdatePizza;
        _view.DeletePizzaRequested -= OnDeletePizza;
        _view.RefreshRequested -= OnRefresh;
        _view.FilterRequested -= OnFilter;
        _view.StatisticsRequested -= OnStatistics;
        _view.SaveDiscountRequested -= OnSaveDiscount;
        _view.DeleteDiscountRequested -= OnDeleteDiscount;

        // События Model
        _logic.PizzasUpdated -= OnPizzasUpdated;
        _logic.DiscountsUpdated -= OnDiscountsUpdated;
    }



    /// <summary>
    /// Обрабатывает загрузку представления.
    /// </summary>
    private void OnViewLoaded(object? sender, EventArgs e)
    {
        Execute(RefreshAll);
    }

    /// <summary>
    /// Обрабатывает закрытие представления.
    /// </summary>
    private void OnViewClosed(object? sender, EventArgs e)
    {
        Unsubscribe();
    }

    /// <summary>
    /// Обрабатывает запрос обновления данных.
    /// </summary>
    private void OnRefresh(object? sender, EventArgs e)
    {
        Execute(RefreshAll);
    }

    /// <summary>
    /// Добавляет новую пиццу.
    /// </summary>
    private void OnAddPizza(object? sender, PizzaInputEventArgs e)
    {
        Execute(() =>
        {
            _logic.Create(e.Name, e.Price, e.IsHealthy, e.Size);
            _view.ShowMessage("Пицца добавлена.");
        });
    }

    /// <summary>
    /// Изменяет существующую пиццу.
    /// </summary>
    private void OnUpdatePizza(object? sender, PizzaInputEventArgs e)
    {
        Execute(() =>
        {
            if (_logic.Update(e.Id, e.Name, e.Price, e.IsHealthy, e.Size))
                _view.ShowMessage("Пицца изменена.");
            else
                _view.ShowError("Пицца не найдена.");
        });
    }

    /// <summary>
    /// Удаляет пиццу.
    /// </summary>
    private void OnDeletePizza(object? sender, IdEventArgs e)
    {
        Execute(() =>
        {
            if (_logic.Delete(e.Id))
                _view.ShowMessage("Пицца удалена.");
            else
                _view.ShowError("Пицца не найдена.");
        });
    }

    /// <summary>
    /// Фильтрует пиццы по диапазону цен.
    /// Результат приходит через событие PizzasUpdated.
    /// </summary>
    private void OnFilter(object? sender, PriceRangeEventArgs e)
    {
        Execute(() =>
            _logic.FilterByPrice(e.MinPrice, e.MaxPrice));
    }

    /// <summary>
    /// Получает статистику по пиццам.
    /// </summary>
    private void OnStatistics(object? sender, EventArgs e)
    {
        Execute(() =>
            _view.ShowStatistics(_logic.GetStatistics()));
    }

    /// <summary>
    /// Сохраняет правило скидки.
    /// </summary>
    private void OnSaveDiscount(object? sender, DiscountInputEventArgs e)
    {
        Execute(() =>
        {
            _logic.SaveSizeDiscount(e.Size, e.Percent);

            _view.ShowMessage(
                $"Для размера {e.Size} см установлена скидка {e.Percent:0.##}%."
            );
        });
    }

    /// <summary>
    /// Удаляет правило скидки.
    /// </summary>
    private void OnDeleteDiscount(object? sender, IdEventArgs e)
    {
        Execute(() =>
        {
            if (_logic.DeleteSizeDiscount(e.Id))
                _view.ShowMessage("Правило скидки удалено.");
            else
                _view.ShowError("Правило скидки не найдено.");
        });
    }

   

    /// <summary>
    /// Получает список пицц от Model.
    /// </summary>
    private void OnPizzasUpdated(
        object? sender,
        PizzasUpdatedEventArgs e)
    {
        List<PizzaDto> pizzasDto =
            DtoMapper.ToDto(e.Pizzas, _logic.GetDiscountedPrice);

        _view.ShowPizzas(pizzasDto);
    }

    /// <summary>
    /// Получает список скидок от Model.
    /// </summary>
    private void OnDiscountsUpdated(
        object? sender,
        DiscountsUpdatedEventArgs e)
    {
        List<DiscountDto> discountsDto =
            DtoMapper.ToDto(e.Discounts);

        _view.ShowDiscounts(discountsDto);
    }


    /// <summary>
    /// Запрашивает списки пицц и скидок.
    /// </summary>
    private void RefreshAll()
    {
        RefreshPizzas();
        RefreshDiscounts();
    }

    /// <summary>
    /// Запрашивает список пицц.
    /// </summary>
    private void RefreshPizzas()
    {
        _logic.RequestPizzas();
    }

    /// <summary>
    /// Запрашивает список скидок.
    /// </summary>
    private void RefreshDiscounts()
    {
        _logic.RequestDiscounts();
    }


    /// <summary>
    /// Выполняет действие и обрабатывает исключения.
    /// </summary>
    private void Execute(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            _view.ShowError(ex.Message);
        }
    }
}
