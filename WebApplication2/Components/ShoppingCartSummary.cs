using Microsoft.AspNetCore.Mvc;
using WebApplication2.Model;
using WebApplication2.ViewModel;

namespace WebApplication2.Components
{
    public class ShoppingCartSummary : ViewComponent
    {
        private readonly IShoppingCart _shoppingCart;

        public ShoppingCartSummary(IShoppingCart shoppingCart)
        {
            _shoppingCart = shoppingCart;
        }

        public IViewComponentResult Invoke()
        {
            // ✅ Correct variable name
            var items = _shoppingCart.GetShoppingCartItems();
            _shoppingCart.ShoppingCartItems = items;

            // ✅ Correct ViewModel name
            var shoppingCartViewModel = new ShoppingCartViewModel(
                _shoppingCart,
                _shoppingCart.GetShoppingCartTotal()
            );

            return View(shoppingCartViewModel);
        }
    }
}
