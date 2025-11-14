namespace FurniApp.Models
{
    public class CartItem
    {
        public int Id { get; set; }  
        public int ProductId { get; set; }
        public string Title { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; }


        public int? UserAccountId { get; set; }
        public UserAccount? UserAccount { get; set; }
        public string ProductImage { get; set; } = "";

    }
}
