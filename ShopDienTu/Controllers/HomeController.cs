using Microsoft.AspNetCore.Mvc;
using ShopDienTu.Repositories;
using Microsoft.EntityFrameworkCore;
using ShopDienTu.Models;

namespace ShopDienTu.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ApplicationDbContext _context;

        public HomeController(IProductRepository productRepository, ApplicationDbContext context)
        {
            _productRepository = productRepository;
            _context = context;
        }

        // Trang chủ xem toàn bộ sản phẩm hoặc lọc theo CategoryId
        // Hàm Index trang chủ hỗ trợ lọc sản phẩm theo CategoryId
        public async Task<IActionResult> Index(int? categoryId)
        {
            // 1. Lấy danh sách tất cả danh mục để hiển thị ở menu bên trái
            var categories = await _context.Categories.ToListAsync();
            ViewBag.Categories = categories;

            // 2. Lấy toàn bộ sản phẩm kèm theo thông tin Danh mục và Hình ảnh kèm theo
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .ToListAsync();

            // 3. ĐOẠN CODE LỌC QUAN TRỌNG: Nếu người dùng bấm chọn 1 danh mục cụ thể
            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryId == categoryId.Value).ToList();
            }

            // Trả danh sách (đã lọc hoặc chưa lọc) về cho giao diện View hiển thị
            return View(products);
        }

        // Xem chi tiết sản phẩm công cộng
        public async Task<IActionResult> ProductDetails(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }
    }
}