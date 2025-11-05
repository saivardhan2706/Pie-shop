namespace WebApplication2.Model
{
    public class ShoppingCartItem
    {
        public int ShoppingCartItemId {  get; set; }
        public Pie Pie { get; set; }
        public int Amount {  get; set; }
        public string? ShoppingCardId { get; set; }
    }
}
