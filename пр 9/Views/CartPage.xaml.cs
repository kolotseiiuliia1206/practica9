using np_9.ViewModels;
using System.Windows.Controls;

namespace np_9.Views
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();

            var vm = new CartViewModel();
            vm.GoToCheckoutRequested += () => NavigationService?.Navigate(new CheckoutPage());

            DataContext = vm;
        }
    }
}