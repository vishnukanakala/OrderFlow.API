namespace OrderFlow.API.Models
{
    public class Catalog
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Foreign key to Category
        public int CategoryId { get; set; }

        // Navigation properties
        public Category Category { get; set; } = null!;
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
