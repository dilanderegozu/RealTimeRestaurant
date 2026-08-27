using Microsoft.EntityFrameworkCore;
using RealTimeRestaurant.WebApi.Context;
using RealTimeRestaurant.WebApi.Dtos.CategoryDtos;
using RealTimeRestaurant.WebApi.Entities;

namespace RealTimeRestaurant.WebApi.Services.CategoryServices
{
    public class CategoryService : ICategoryService
    {
        private readonly OrderContext _context;
        public CategoryService(OrderContext context)
        {
            _context = context;
        }

        public async Task<List<ResultCategoryDto>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .Select(category => new ResultCategoryDto
                {
                    CategoryId = category.CategoryId,
                    CategoryName = category.CategoryName,
                    Status = category.Status
                })
                .ToListAsync();
        }

        public async Task<GetCategoryByIdDto> GetCategoryByIdAsync(int id)
        {
            var values = await _context.Categories
                .AsNoTracking()
                .Where(category => category.CategoryId == id)
                .Select(category => new GetCategoryByIdDto
                {
                    CategoryId = category.CategoryId,
                    CategoryName = category.CategoryName,
                    Status = category.Status
                })
                .FirstOrDefaultAsync();
            return values;
        }

        public async Task CreateCategoryAsync(
            CreateCategoryDto createCategoryDto)
        {
            var category = new Category
            {
                CategoryName = createCategoryDto.CategoryName,
                Status = createCategoryDto.Status
            };

            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCategoryAsync(
            UpdateCategoryDto updateCategoryDto)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(x =>
                    x.CategoryId == updateCategoryDto.CategoryId);

            if (category is null)
            {
                throw new KeyNotFoundException(
                    "Güncellenecek kategori bulunamadı.");
            }

            category.CategoryName = updateCategoryDto.CategoryName;
            category.Status = updateCategoryDto.Status;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(x => x.CategoryId == id);

            if (category is null)
            {
                throw new KeyNotFoundException(
                    "Silinecek kategori bulunamadı.");
            }

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();
        }
    }
}
