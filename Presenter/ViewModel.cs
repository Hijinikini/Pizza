using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Presenter.ViewModels;

/// <summary>Базовая модель представления.</summary>
public abstract class ViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    public event Action<ViewModel>? Ready;
    public event Action<ViewModel>? CloseRequested;

    public abstract void Initialize();

    

    protected bool SetField<TValue>(
        ref TValue field,
        TValue value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<TValue>.Default.Equals(field, value))
            return false;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected void NotifyReady()
    {
        Ready?.Invoke(this);
    }

    protected void RequestClose()
    {
        CloseRequested?.Invoke(this);
    }
}
