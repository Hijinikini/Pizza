using Presenter.ViewModels;

namespace PizzaWpf.Views;

public partial class PizzaEditWindow : View
{
    public PizzaEditWindow(PizzaEditViewModel viewModel) : base(viewModel)
    {
        InitializeComponent();
    }
}
