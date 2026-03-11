namespace WebApp.Models
{
    public class Inventory
    {
        public int Id { get; set; }          // PK
        public int ProductId { get; set; }   // FK to Product
        public int Quantity { get; set; }

        public Product? Product { get; set; }
    }
}