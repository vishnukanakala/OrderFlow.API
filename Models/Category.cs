namespace OrderFlow.API.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigation property - one category has many catalogs
        public ICollection<Catalog> Catalogs { get; set; } = new List<Catalog>();
    }
}
