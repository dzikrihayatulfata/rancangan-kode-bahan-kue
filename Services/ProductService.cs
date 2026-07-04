using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Interface;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Membawa data relasi Kategori menggunakan Eager Loading (.Include)
    public async Task<IEnumerable<Product>> GetAllProductsWithCategoryAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .OrderBy(p => p.Nama)
            .ToListAsync();
    }

    public async Task<bool> CreateProductAsync(Product product)
    {
        if (product == null) return false;

        // Mencegah pelanggaran aturan CHECK (harga >= 0) dan (stok >= 0) di level aplikasi
        if (product.Harga < 0 || product.Stok < 0) return false;

        product.CreatedAt = DateTime.UtcNow;

        await _context.Products.AddAsync(product);
        var rowsAffected = await _context.SaveChangesAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> UpdateProductAsync(Product product)
    {
        if (product == null || product.Harga < 0 || product.Stok < 0) return false;

        _context.Products.Update(product);
        var rowsAffected = await _context.SaveChangesAsync();

        return rowsAffected > 0;
    }

    // Logika Input Logistik: Tambah stok barang datang
    public async Task<bool> AddStockAsync(int productId, decimal amount)
    {
        if (amount <= 0) return false;

        var product = await _context.Products.FindAsync(productId);
        if (product == null) return false;

        // Menggunakan kalkulasi assignment +=
        product.Stok += amount;

        var rowsAffected = await _context.SaveChangesAsync();
        return rowsAffected > 0;
    }

    // Logika Operasional Penjualan: Mencegah stok minus sebelum dikurangi
    public async Task<bool> ReduceStockAsync(int productId, decimal amount)
    {
        if (amount <= 0) return false;

        var product = await _context.Products.FindAsync(productId);
        if (product == null) return false;

        // Mencegah pelanggaran aturan CHECK (stok >= 0)
        if (product.Stok - amount < 0)
        {
            // Mengembalikan false jika stok toko tidak cukup untuk melayani pembelian
            return false; 
        }

        product.Stok -= amount;

        var rowsAffected = await _context.SaveChangesAsync();
        return rowsAffected > 0;
    }
}