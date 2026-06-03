using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShopDienTu.Models;
using ShopDienTu.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace ShopDienTu.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IWebHostEnvironment _webHostEnvironment; // Khai báo biến môi trường hệ thống

        public ProductController(IProductRepository productRepository, ICategoryRepository categoryRepository, IWebHostEnvironment webHostEnvironment)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _webHostEnvironment = webHostEnvironment; // Tiêm bộ quản lý thư mục vào Controller
        }

        // GET: Admin/Product
        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllAsync();
            return View(products);
        }

        // GET: Admin/Product/Create (Hiển thị Form)
        public async Task<IActionResult> Create()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        // POST: Admin/Product/Create (Xử lý khi bấm nút "Lưu lại")
        [HttpPost]
        [ValidateAntiForgeryToken]
        // ĐÃ CẬP NHẬT: Thêm dấu ? vào IFormFile? để cho phép không tải ảnh mà vẫn lưu được sản phẩm
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
        {
            // Loại bỏ kiểm tra hợp lệ của các class liên kết để tránh lỗi kẹt ModelState trên .NET 8.0
            ModelState.Remove("Category");
            ModelState.Remove("ProductImages");

            if (ModelState.IsValid)
            {
                // Xử lý upload ảnh
                if (imageFile != null && imageFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fileStream);
                    }

                    // Gán thông tin ảnh vào danh sách ProductImages của Product
                    product.ProductImages = new List<ProductImage>
                    {
                        new ProductImage { Url = "/images/" + uniqueFileName }
                    };
                }

                // Gọi Repository để thêm mới sản phẩm vào database
                await _productRepository.AddAsync(product);
                return RedirectToAction(nameof(Index));
            }

            // Nếu form không hợp lệ, load lại danh mục để người dùng chọn lại trên giao diện
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // GET: Admin/Product/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // POST: Admin/Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken] // ĐÃ BỔ SUNG: Bảo mật chống giả mạo request cho trang Edit
        // ĐÃ CẬP NHẬT: Thêm dấu ? vào IFormFile? để tránh lỗi khi người dùng giữ nguyên ảnh cũ không chỉnh sửa
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? imageFile)
        {
            if (id != product.Id) return NotFound();

            // ĐÃ BỔ SUNG: Loại bỏ kiểm tra thực thể liên kết ở hàm Edit để thông suốt quá trình cập nhật
            ModelState.Remove("Category");
            ModelState.Remove("ProductImages");

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await fileStream.CopyToAsync(fileStream);
                    }

                    product.ProductImages = new List<ProductImage>
                    {
                        new ProductImage { Url = "/images/" + uniqueFileName }
                    };
                }

                // Thực hiện gọi hàm update xuống DB
                await _productRepository.UpdateAsync(product);
                return RedirectToAction(nameof(Index));
            }
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // GET: Admin/Product/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // GET: Admin/Product/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // POST: Admin/Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _productRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}