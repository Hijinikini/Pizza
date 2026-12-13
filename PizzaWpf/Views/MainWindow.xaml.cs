using Presenter.ViewModels;

namespace PizzaWpf.Views;

public partial class MainWindow : View
{
    public MainWindow(PizzaListViewModel viewModel) : base(viewModel)
    {
        InitializeComponent();
    }
}
