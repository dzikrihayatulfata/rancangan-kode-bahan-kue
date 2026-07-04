using Microsoft.EntityFrameworkCore;              // TAMBAHAN
using WebApplication1.Data;                        // TAMBAHAN
using WebApplication1.Interface;                   // TAMBAHAN (Sesuai folder Anda)
using WebApplication1.Services;                    // TAMBAHAN (Sesuai folder Anda)

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


// TAMBAHAN - daftarkan koneksi database PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ==================== TARO DI SINI ====================
// Daftarkan Service agar bisa di-Inject ke Controller
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
// ======================================================

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// 2. TAMBAHKAN INI: Mengaktifkan middleware Swagger di lingkungan Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();   // Menghasilkan dokumen JSON (swagger.json)
    app.UseSwaggerUI(); // Memunculkan halaman visual interaktifnya
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();