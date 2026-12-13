using Ninject;
using PizzaLogic;
using Shared;

namespace Presenter;

/// <summary>Единая точка создания бизнес-логики и её зависимостей.</summary>
public static class CompositionRoot
{
    private static IKernel? _kernel;

    /// <summary>Создаёт или возвращает бизнес-логику приложения.</summary>
    public static ILogic CreateLogic()
    {
        _kernel ??= new StandardKernel(new SimpleConfigModule());
        return _kernel.Get<ILogic>();
    }

    /// <summary>Сохраняет запуск существующего MVP-представления.</summary>
    public static ShowPresenter CreatePresenter(IView view)
    {
        return new ShowPresenter(view, CreateLogic());
    }

    /// <summary>Освобождает контейнер и связанные с ним ресурсы.</summary>
    public static void Dispose()
    {
        _kernel?.Dispose();
        _kernel = null;
    }
}
