using WebApplication2.Model;

namespace WebApplication2.ViewModel
{
    public class ShoppingCartViewModel

    {
        public IShoppingCart ShoppingCart { get;  }
        public decimal ShoppingCartTotal {  get;  }
        public ShoppingCartViewModel(IShoppingCart shoppingCart, decimal shoppingCartTotal)
        {
            ShoppingCart = shoppingCart;
            ShoppingCartTotal = shoppingCartTotal;
        }
    }
}
