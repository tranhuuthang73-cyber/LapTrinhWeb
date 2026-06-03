using Microsoft.EntityFrameworkCore;
using ShopDienTu.Models;

namespace ShopDienTu.Repositories
{
    public class EFProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;
        public EFProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            // Bổ sung Include ProductImages để lấy dữ liệu ảnh ảnh
            return await _context.Products.Include(p => p.Category).Include(p => p.ProductImages).ToListAsync();
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            // Bổ sung Include ProductImages khi xem chi tiết hoặc sửa
            return await _context.Products.Include(p => p.Category).Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}