namespace OrderFlow.API.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }

        // Navigation property - one order has many items
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
