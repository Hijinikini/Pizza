using Presenter.ViewModels;

namespace PizzaWpf.Views;

public partial class DiscountsWindow : View
{
    public DiscountsWindow(DiscountsViewModel viewModel) : base(viewModel)
    {
        InitializeComponent();
    }
}
