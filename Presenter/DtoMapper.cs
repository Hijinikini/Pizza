
using PizzaModel;
using Shared;

namespace Presenter;

/// <summary>
/// Преобразует доменные объекты в DTO,
/// чтобы View не получала объекты модели.
/// </summary>
internal static class DtoMapper
{
    /// <summary>
    /// Преобразует одну пиццу в PizzaDto.
    /// </summary>
    public static PizzaDto ToDto(PizzaModel.Pizza pizza, decimal discountedPrice)
    {
        return new PizzaDto
        {
            Id = pizza.Id,
            Name = pizza.Name,
            Price = pizza.Price,
            DiscountedPrice = discountedPrice,
            IsHealthy = pizza.Type,
            Size = pizza.Size
        };
    }

    /// <summary>
    /// Преобразует список пицц в список PizzaDto.
    /// </summary>
    public static List<PizzaDto> ToDto(
        IEnumerable<PizzaModel.Pizza> pizzas,
        Func<PizzaModel.Pizza, decimal> getDiscountedPrice)
    {
        return pizzas
            .Select(pizza => ToDto(
                pizza,
                getDiscountedPrice(pizza)
            ))
            .ToList();
    }

    /// <summary>
    /// Преобразует одну скидку в DiscountDto.
    /// </summary>
    public static DiscountDto ToDto(SizeDiscount discount)
    {
        return new DiscountDto
        {
            Id = discount.Id,
            Size = discount.Size,
            DiscountPercent = discount.DiscountPercent
        };
    }

    /// <summary>
    /// Преобразует список скидок в список DiscountDto.
    /// </summary>
    public static List<DiscountDto> ToDto(
        IEnumerable<SizeDiscount> discounts)
    {
        return discounts
            .Select(discount => ToDto(discount))
            .ToList();
    }
}
