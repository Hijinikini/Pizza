namespace Presenter.ViewModels;

/// <summary>Сильно типизированный контракт команды без параметров.</summary>
public interface IUiCommand
{
    event Action? CanExecuteChanged;
    bool CanExecute();
    void Execute();
}

/// <summary>Представляет действие ViewModel в виде объекта-команды.</summary>
public sealed class RelayCommand : IUiCommand
{
    private readonly Action _execute;
    private readonly Func<bool> _canExecute;

    public event Action? CanExecuteChanged;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute ?? (() => true);
    }

    public bool CanExecute()
    {
        return _canExecute();
    }

    public void Execute()
    {
        if (CanExecute())
            _execute();
    }

    public void RaiseCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke();
    }
}
