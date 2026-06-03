using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using ShopDienTu.Data;
using ShopDienTu.Models;
using ShopDienTu.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Cấu hình kết nối SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Cấu hình Identity sử dụng lớp ApplicationUser và bổ sung quản lý Role
builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Tiêm (Inject) các Repository
builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();

var app = builder.Build();

// ĐOẠN CODE LÀM SẠCH VÀ ÉP TÀI KHOẢN ADMIN TUYỆT ĐỐI KHÔNG LỖI
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ShopDienTu.Data.ApplicationUser>>();

    // 1. Tạo các quyền nếu chưa tồn tại
    string[] roleNames = { "Admin", "Member" };
    foreach (var roleName in roleNames)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    // 2. Xử lý tài khoản ADMIN
    var adminUser = await userManager.FindByEmailAsync("admin@gmail.com");
    if (adminUser == null)
    {
        // Nếu chưa có thì tạo mới tinh
        adminUser = new ShopDienTu.Data.ApplicationUser
        {
            UserName = "admin@gmail.com",
            Email = "admin@gmail.com",
            FullName = "Quản Trị Viên",
            Address = "Hệ thống Shop",
            EmailConfirmed = true
        };

        var createAdmin = await userManager.CreateAsync(adminUser, "Admin@123");
        if (createAdmin.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
    else
    {
        // NẾU ĐÃ CÓ SẴN (Do kẹt DB cũ), ÉP LẠI USERNAME VÀ RESET LẠI MẬT KHẨU CHUẨN
        adminUser.UserName = "admin@gmail.com";
        await userManager.UpdateAsync(adminUser);

        // Xóa mật khẩu cũ và nạp lại mật khẩu Admin@123 chuẩn
        var removePasswordResult = await userManager.RemovePasswordAsync(adminUser);
        if (!removePasswordResult.Succeeded)
        {
            // Nếu tài khoản chưa có mật khẩu hoặc không thể xóa, cứ tiếp tục thêm lại
        }

        var addPasswordResult = await userManager.AddPasswordAsync(adminUser, "Admin@123");
        if (!addPasswordResult.Succeeded)
        {
            // Nếu mật khẩu đã tồn tại hoặc có lỗi khác, bỏ qua để không làm ứng dụng dừng
        }

        // Đảm bảo bắt buộc phải có quyền Admin
        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }

    // 3. Tạo tài khoản quyền MEMBER mẫu
    var memberUser = await userManager.FindByEmailAsync("member@gmail.com");
    if (memberUser == null)
    {
        var member = new ShopDienTu.Data.ApplicationUser
        {
            UserName = "member@gmail.com",
            Email = "member@gmail.com",
            FullName = "Khách Hàng Mẫu",
            Address = "Thành phố Hồ Chí Minh",
            EmailConfirmed = true
        };

        var createMember = await userManager.CreateAsync(member, "Member@123");
        if (createMember.Succeeded)
        {
            await userManager.AddToRoleAsync(member, "Member");
        }
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Cấu hình đường dẫn cho phân hệ Admin (Area)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

app.Run();