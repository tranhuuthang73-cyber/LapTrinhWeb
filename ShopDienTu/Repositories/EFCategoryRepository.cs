using Microsoft.EntityFrameworkCore;
using ShopDienTu.Models;

namespace ShopDienTu.Repositories
{
    public class EFCategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;
        public EFCategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category> GetByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

        public async Task AddAsync(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                // Tìm tất cả các sản phẩm thuộc chủ đề/danh mục này
                var relatedProducts = _context.Products.Where(p => p.CategoryId == id);

                // Tiến hành xóa toàn bộ sản phẩm cùng chủ đề trước
                _context.Products.RemoveRange(relatedProducts);

                // Sau đó mới xóa danh mục này
                _context.Categories.Remove(category);

                // Lưu thay đổi vào CSDL QLBanHang
                await _context.SaveChangesAsync();
            }
        }
    }
}
