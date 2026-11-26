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

        public async Task<ProductViewModel?> GetProductByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Id == id)
                .Select(p => new ProductViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl,
                    Description = p.Description,
                    CategoryName = p.Category != null
                    ? p.Category.Name
                    : string.Empty
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<ProductViewModel>> SearchProductsAsync(string searchTerm)
        {
            var query = _context.Products
    .Include(p => p.Category)
    .AsQueryable();
            query = query.Where(p =>
            p.Name.Contains(searchTerm) ||
            (p.Description != null &&
            p.Description.Contains(searchTerm)));

            return await query
                .Select(p => new ProductViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl,
                    CategoryName = p.Category != null
            ? p.Category.Name
            : string.Empty,
                    Description = p.Description
                })
            .ToListAsync();

        }

        public async Task<List<CategoryViewModel>> GetCategoriesAsync()
        {
            return await _context.Categories
                .OrderBy(c => c.Name)
                .Select(c => new CategoryViewModel
                {
                    Id = c.Id,
                    Name = c.Name
                }).ToListAsync();
        }

        public async Task<List<ProductViewModel>>
            GetFilteredProductsAsync(
            string? searchTerm,
            int? categoryId,
            string? sortBy,
            decimal? minPrice,
            decimal? maxPrice,
            int page,
            int pageSize)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(p =>
                p.Name.Contains(searchTerm) ||
                (p.Description != null &&
                p.Description.Contains(searchTerm)));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(
                    p =>
                    p.CategoryId == categoryId.Value);
            }

            if (minPrice.HasValue)
            {
                query = query.Where(p=>p.Price >= minPrice.Value);
            }

            if(maxPrice.HasValue)
            {
                query = query.Where(p=>p.Price <= maxPrice.Value);
            }

            query = sortBy switch
            {
                "name-az" => query.OrderBy(p => p.Name),
                "name-za" => query.OrderByDescending(p => p.Name),
                "price-low" => query.OrderBy(p => p.Price),
                "price-high" => query.OrderByDescending(p => p.Price),
                _ => query.OrderBy(p => p.Name)
            };

            query = query.Skip((page-1)*pageSize).Take(pageSize);

            return await query
                .Select(p => new ProductViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl,
                    CategoryName = p.Category != null
            ? p.Category.Name
            : string.Empty,
                    Description = p.Description

                }).ToListAsync();
        }

        public async Task<int> GetProductCountAsync(
            string? searchTerm,
            int? categoryId,
            decimal? minPrice,
            decimal? maxPrice)
        {
            var query = _context.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(p => p.Name.Contains(searchTerm) ||
                (p.Description != null && p.Description.Contains(searchTerm)));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

            return await query.CountAsync();
        }


    }
}