
using PizzaWinForms;
using Shared;
using static System.Net.Mime.MediaTypeNames;

namespace Presenter;

/// <summary>
/// Точка входа приложения.
/// Создаёт представление и связывает его с бизнес-логикой через Presenter.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Запускает приложение.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        System.Windows.Forms.Application.EnableVisualStyles();
        System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

        IView view = WinFormsViewFactory.Create();

        CompositionRoot.CreatePresenter(view);

        view.Run();

        CompositionRoot.Dispose();
    }
}
