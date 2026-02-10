namespace MVC_core_prj.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }=string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Price { get; set; }
        public string ImageURL { get; set; } = string.Empty;
        public int StockQty { get; set; }
        
        public string Category { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set;}
        public bool IsActive {  get; set; }
    }
}
