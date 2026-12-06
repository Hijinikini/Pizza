
using PizzaModel;

namespace PizzaLogic;

/// <summary>
/// Общая бизнес-логика приложения.
/// Объединяет сервисы пицц и скидок
/// и отправляет Presenter события с актуальными списками.
/// </summary>
public class Logic : ILogic
{
    public event EventHandler<PizzasUpdatedEventArgs>? PizzasUpdated;
    public event EventHandler<DiscountsUpdatedEventArgs>? DiscountsUpdated;

    private readonly IPizzaLogic _pizzaLogic;
    private readonly IDiscountLogic _discountLogic;

    public Logic(IPizzaLogic pizzaLogic, IDiscountLogic discountLogic)
    {
        _pizzaLogic = pizzaLogic;
        _discountLogic = discountLogic;
    }

    /// <summary>
    /// Отправляет Presenter актуальный список пицц.
    /// </summary>
    public void RequestPizzas()
    {
        List<Pizza> pizzas = _pizzaLogic.ReadAll();

        PizzasUpdated?.Invoke(
            this,
            new PizzasUpdatedEventArgs(pizzas)
        );
    }

    /// <summary>
    /// Отправляет Presenter актуальный список скидок.
    /// </summary>
    public void RequestDiscounts()
    {
        List<SizeDiscount> discounts = _discountLogic.ReadDiscounts();

        DiscountsUpdated?.Invoke(
            this,
            new DiscountsUpdatedEventArgs(discounts)
        );
    }

    public Pizza Create(string name, decimal price, bool type, int size)
    {
        Pizza pizza = _pizzaLogic.Create(name, price, type, size);
        RequestPizzas();
        return pizza;
    }

    public Pizza Read(int id)
    {
        return _pizzaLogic.Read(id);
    }

    public List<Pizza> ReadAll()
    {
        return _pizzaLogic.ReadAll();
    }

    public bool Update(int id, string name, decimal price, bool type, int size)
    {
        bool updated = _pizzaLogic.Update(id, name, price, type, size);

        if (updated)
            RequestPizzas();

        return updated;
    }

    public bool Delete(int id)
    {
        bool deleted = _pizzaLogic.Delete(id);

        if (deleted)
            RequestPizzas();

        return deleted;
    }

    public List<Pizza> FilterByPrice(decimal minPrice, decimal maxPrice)
    {
        List<Pizza> pizzas = _pizzaLogic.FilterByPrice(minPrice, maxPrice);

        PizzasUpdated?.Invoke(
            this,
            new PizzasUpdatedEventArgs(pizzas)
        );

        return pizzas;
    }

    public string GetStatistics()
    {
        return _pizzaLogic.GetStatistics();
    }

    public List<SizeDiscount> ReadDiscounts()
    {
        return _discountLogic.ReadDiscounts();
    }

    public SizeDiscount SaveSizeDiscount(int size, decimal discountPercent)
    {
        SizeDiscount discount =
            _discountLogic.SaveSizeDiscount(size, discountPercent);

        RequestDiscounts();
        RequestPizzas();

        return discount;
    }

    public bool DeleteSizeDiscount(int id)
    {
        bool deleted = _discountLogic.DeleteSizeDiscount(id);

        if (deleted)
        {
            RequestDiscounts();
            RequestPizzas();
        }

        return deleted;
    }

    public decimal GetDiscountPercent(int size)
    {
        return _discountLogic.GetDiscountPercent(size);
    }

    public decimal GetDiscountedPrice(Pizza pizza)
    {
        return _discountLogic.GetDiscountedPrice(pizza);
    }
}
