namespace WebApplication2.Model
{
    public class OrderReposity :IOrderRepository
    {
        private readonly VardhanPieShopDbContext _vardhanPieShopDbContext;
        private readonly IShoppingCart _shoppingCart;

        public OrderReposity(VardhanPieShopDbContext vardhanPieShopDbContext, IShoppingCart shoppingCart)
        {
            _shoppingCart = shoppingCart;
            _vardhanPieShopDbContext = vardhanPieShopDbContext;
        }

        public void CreateOrder(Order order)
        {
            order.OrderPlaced = DateTime.Now;
            List<ShoppingCartItem>? shoppingCartItems = _shoppingCart.ShoppingCartItems;
            order.OrderTotal = _shoppingCart.GetShoppingCartTotal();

            order.OrderDetails = new List<OrderDetail>();

            // adding the order with its details

            foreach (ShoppingCartItem? shoppingCartItem in shoppingCartItems)
            {
                var orderDetails = new OrderDetail
                {
                    Amount = shoppingCartItem.Amount,
                    PieId = shoppingCartItem.Pie.PieId,
                    Price = shoppingCartItem.Pie.Price
                };
                order.OrderDetails.Add(orderDetails);
            }
            _vardhanPieShopDbContext.Orders.Add(order);
            _vardhanPieShopDbContext.SaveChanges();

        }
    }
}
