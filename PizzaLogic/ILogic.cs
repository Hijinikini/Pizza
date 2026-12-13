
namespace PizzaLogic;

/// <summary>
/// Общий интерфейс бизнес-логики.
/// Объединяет работу с пиццами и скидками.
/// </summary>
public interface ILogic : IPizzaLogic, IDiscountLogic
{
    /// <summary>
    /// Событие передачи актуального списка пицц.
    /// </summary>
    event EventHandler<PizzasUpdatedEventArgs>? PizzasUpdated;

    /// <summary>
    /// Событие передачи актуального списка скидок.
    /// </summary>
    event EventHandler<DiscountsUpdatedEventArgs>? DiscountsUpdated;

    /// <summary>
    /// Запрашивает актуальный список пицц.
    /// </summary>
    void RequestPizzas();

    /// <summary>
    /// Запрашивает актуальный список скидок.
    /// </summary>
    void RequestDiscounts();
}
