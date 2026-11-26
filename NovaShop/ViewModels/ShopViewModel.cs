using NovaShop.Models;

namespace NovaShop.ViewModels
{
    public class ShopViewModel
    {
        public List<ProductViewModel>
            Products
        { get; set; } = new();

        public List<CategoryViewModel>
            Categories { get; set; } = new();

        public string? SearchTerm { get; set; }

        public int? CategoryId { get; set; }

        public string? SortBy { get; set; }

        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}
