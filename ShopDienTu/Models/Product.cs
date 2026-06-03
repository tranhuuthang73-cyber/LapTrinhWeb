using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopDienTu.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } // Bắt buộc phải nhập tên sản phẩm

        // Đã cập nhật: Định nghĩa rõ ràng kiểu dữ liệu và độ chính xác trong SQL Server
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // ĐÃ CẬP NHẬT: Thêm dấu ? để .NET 8.0 chấp nhận trường này có thể để trống (Nullable)
        public string? Description { get; set; }

        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        public List<ProductImage>? ProductImages { get; set; }
    }
}