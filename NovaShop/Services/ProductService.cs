using Microsoft.EntityFrameworkCore;
using NovaShop.Data;
using NovaShop.ViewModels;

namespace NovaShop.Services
{
    public class ProductService
    {
        private readonly ApplicationDbContext _context;
        public ProductService(ApplicationDbContext context)
        { 
            _context = context;
        }

        public async Task<List<ProductViewModel>> GetAllProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Select(p => new ProductViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl,
                    CategoryName = p.Category != null
                    ? p.Category.Name : string.Empty
                })
                .ToListAsync();
        }


    }
}
