using PizzaModel;

namespace PizzaLogic;

/// <summary>
/// Событие с актуальным списком пицц.
/// </summary>
public class PizzasUpdatedEventArgs : EventArgs
{
    public List<Pizza> Pizzas { get; }

    public PizzasUpdatedEventArgs(List<Pizza> pizzas)
    {
        Pizzas = pizzas;
    }
}

/// <summary>
/// Событие с актуальным списком скидок.
/// </summary>
public class DiscountsUpdatedEventArgs : EventArgs
{
    public List<SizeDiscount> Discounts { get; }

    public DiscountsUpdatedEventArgs(List<SizeDiscount> discounts)
    {
        Discounts = discounts;
    }
}
