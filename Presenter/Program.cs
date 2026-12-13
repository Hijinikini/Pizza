using Pizza;
using PizzaWinForms;
using Shared;
using System.Windows.Forms;

namespace Presenter;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        IView? view = SelectView();

        if (view == null)
            return;

        ShowPresenter presenter = CompositionRoot.CreatePresenter(view);

        try
        {
            view.Run();
        }
        finally
        {
            CompositionRoot.Dispose();
        }
    }

    private static IView? SelectView()
    {
        while (true)
        {
            Console.WriteLine("Выберите способ запуска:");
            Console.WriteLine("1. Консоль");
            Console.WriteLine("2. Windows Forms");
            Console.WriteLine("0. Выход");
            Console.Write("Ваш выбор: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    return new ConsoleView();

                case "2":
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);

                    return WinFormsViewFactory.Create();

                case "0":
                    return null;

                default:
                    Console.WriteLine("Неверный выбор. Попробуйте ещё раз.\n");
                    break;
            }
        }
    }
}