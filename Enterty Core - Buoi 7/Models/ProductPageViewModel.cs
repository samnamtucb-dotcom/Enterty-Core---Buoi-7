namespace Enterty_Core___Buoi_7.Models
{
    public class ProductPageViewModel
    {
        public List<Product>? Products { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public string? SearchString { get; set; }
        public string? sortOrder { get; set; } 
    }

}

