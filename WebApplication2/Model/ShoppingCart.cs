
using Microsoft.EntityFrameworkCore;

namespace WebApplication2.Model
{
    public class ShoppingCart : IShoppingCart
    {
        private readonly VardhanPieShopDbContext _vaardhanPieShopDbContext; 
                    //This is used to connect to and interact with the database

        public string? ShoppingCartId { get; set; }
                     //Property to store the unique ID of the shopping cart.
        public List<ShoppingCartItem> ShoppingCartItems { get; set; } = default;
                 //Holds a list of ShoppingCartItem objects — all the items currently in the cart
        public ShoppingCart(VardhanPieShopDbContext vaardhanPieShopDbContext)
        {
            _vaardhanPieShopDbContext = vaardhanPieShopDbContext;
           
        }

        public static ShoppingCart GetCart(IServiceProvider services)
        {
            ISession? session = services.GetRequiredService<IHttpContextAccessor>()
                .HttpContext?.Session;

            VardhanPieShopDbContext context = services.GetService<VardhanPieShopDbContext>()
                ?? throw new Exception("Error initializing");
            //Tries to get the DbContext from the service provider;
                 //      if it’s not available, throws an error.

            string cartId = session?.GetString("CartId") ?? Guid.NewGuid().ToString();
            session?.SetString("CartId", cartId);

            return new ShoppingCart(context) { ShoppingCartId = cartId };
        }


        public void AddToCart(Pie pie)
        {
            var shoppingCartItem= 
                        _vaardhanPieShopDbContext.shoppingCartItems.SingleOrDefault(
                            s=>s.Pie.PieId == pie.PieId && s.ShoppingCardId ==
                            ShoppingCartId);
            if (shoppingCartItem == null)
            {
                shoppingCartItem = new ShoppingCartItem
                {
                    ShoppingCardId = ShoppingCartId,
                    Pie = pie,
                    Amount = 1

                };
                _vaardhanPieShopDbContext.shoppingCartItems.Add(shoppingCartItem);
            }
            else {
                shoppingCartItem.Amount++;
            }
            _vaardhanPieShopDbContext.SaveChanges();

        }

        public void ClearCart()
        {
            var cartItems = _vaardhanPieShopDbContext.shoppingCartItems.
                Where(cart => cart.ShoppingCardId == ShoppingCartId);
            _vaardhanPieShopDbContext.shoppingCartItems.RemoveRange(cartItems);
            _vaardhanPieShopDbContext.SaveChanges();
        }

        public List<ShoppingCartItem> GetShoppingCartItems()
        {
            return ShoppingCartItems ??=
                _vaardhanPieShopDbContext.shoppingCartItems.Where(c =>
                c.ShoppingCardId == ShoppingCartId).Include(s => s.Pie).ToList();
           
        }

        public decimal GetShoppingCartTotal()
        {
            var total = _vaardhanPieShopDbContext.shoppingCartItems.Where(
                c=>c.ShoppingCardId == ShoppingCartId)
                .Select(c=>c.Pie.Price * c.Amount).Sum();
            return total;
        }

        public int RemoveFromCart(Pie pie)
        {
            var shoppingCartItem =
                    _vaardhanPieShopDbContext.shoppingCartItems.SingleOrDefault(
                        s => s.Pie.PieId == pie.PieId && s.ShoppingCardId ==
                        ShoppingCartId);
            var localAmount = 0;
            if (shoppingCartItem != null)
            {
                if (shoppingCartItem.Amount > 1)
                {
                    shoppingCartItem.Amount--;
                    localAmount = shoppingCartItem.Amount;
                }
                else
                {
                    _vaardhanPieShopDbContext.shoppingCartItems.Remove(shoppingCartItem);
                }
            }
            _vaardhanPieShopDbContext.SaveChanges();
            return localAmount;

        }
    }
}
