using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared;

/// <summary>Данные правила скидки для отображения.</summary>
public sealed class DiscountDto : INotifyPropertyChanged
{
    private int _id;
    private int _size;
    private decimal _discountPercent;

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Идентификатор объекта.</summary>
    public int Id
    {
        get => _id;
        set => SetField(ref _id, value);
    }

    /// <summary>Размер пиццы.</summary>
    public int Size
    {
        get => _size;
        set => SetField(ref _size, value);
    }

    /// <summary>Процент скидки для указанного размера.</summary>
    public decimal DiscountPercent
    {
        get => _discountPercent;
        set => SetField(ref _discountPercent, value);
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
