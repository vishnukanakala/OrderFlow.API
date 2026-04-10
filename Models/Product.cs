namespace OrderFlow.API.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }

        // Foreign key to Catalog
        public int CatalogId { get; set; }

        // Navigation property
        public Catalog Catalog { get; set; } = null!;
    }
}
