using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared;

/// <summary>Данные пиццы, предназначенные для передачи в представление.</summary>
public sealed class PizzaDto : INotifyPropertyChanged
{
    private int _id;
    private string _name = string.Empty;
    private decimal _price;
    private decimal _discountedPrice;
    private bool _isHealthy;
    private int _size;

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Идентификатор объекта.</summary>
    public int Id
    {
        get => _id;
        set => SetField(ref _id, value);
    }

    /// <summary>Название пиццы.</summary>
    public string Name
    {
        get => _name;
        set => SetField(ref _name, value);
    }

    /// <summary>Цена пиццы без скидки.</summary>
    public decimal Price
    {
        get => _price;
        set => SetField(ref _price, value);
    }

    /// <summary>Цена пиццы с учётом скидки.</summary>
    public decimal DiscountedPrice
    {
        get => _discountedPrice;
        set => SetField(ref _discountedPrice, value);
    }

    /// <summary>Признак того, что пицца относится к категории ПП.</summary>
    public bool IsHealthy
    {
        get => _isHealthy;
        set => SetField(ref _isHealthy, value);
    }

    /// <summary>Размер пиццы.</summary>
    public int Size
    {
        get => _size;
        set => SetField(ref _size, value);
    }

    private void SetField<TValue>(
        ref TValue field,
        TValue value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<TValue>.Default.Equals(field, value))
            return;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
