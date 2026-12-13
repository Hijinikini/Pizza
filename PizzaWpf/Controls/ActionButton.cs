using System.Windows.Controls;
using Presenter.ViewModels;

namespace PizzaWpf.Controls;

/// <summary>Кнопка для вызова типизированной команды без нетипизированных параметров.</summary>
public sealed class ActionButton : Button
{
    private IUiCommand? _actionCommand;

    /// <summary>Команда, которую кнопка выполняет при нажатии.</summary>
    public IUiCommand? ActionCommand
    {
        get => _actionCommand;
        set
        {
            // Сначала отключаемся от старой команды.
            if (_actionCommand is not null)
                _actionCommand.CanExecuteChanged -= UpdateCanExecute;

            // Назначаем новую команду и подписываемся на её изменение.
            _actionCommand = value;

            if (_actionCommand is not null)
                _actionCommand.CanExecuteChanged += UpdateCanExecute;

            UpdateCanExecute();
        }
    }

    protected override void OnClick()
    {
        if (_actionCommand?.CanExecute() == true)
            _actionCommand.Execute();

        base.OnClick();
    }

    private void UpdateCanExecute()
    {
        IsEnabled = _actionCommand?.CanExecute() ?? true;
    }
}
