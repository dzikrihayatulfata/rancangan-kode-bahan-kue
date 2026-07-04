using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Interface;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;

    // Inject DbContext ke dalam Service
    public CategoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        return await _context.Categories.OrderBy(c => c.Nama).ToListAsync();
    }

    // Mengoptimalkan indeks 'idx_category_parent_id' yang Anda buat di Postgres
    public async Task<IEnumerable<Category>> GetChildrenByParentIdAsync(int parentId)
    {
        return await _context.Categories
            .Where(c => c.ParentId == parentId)
            .OrderBy(c => c.Nama)
            .ToListAsync();
    }

    public async Task<bool> CreateCategoryAsync(Category category)
    {
        if (category == null) return false;

        // Aturan Waktu: Menghindari datetime default C# bentrok dengan TIMESTAMPTZ Postgres
        category.CreatedAt = DateTime.UtcNow;

        await _context.Categories.AddAsync(category);
        var rowsAffected = await _context.SaveChangesAsync();
        
        return rowsAffected > 0;
    }

    // Menangani aturan ketat ON DELETE RESTRICT dari tabel product
    public async Task<string> DeleteCategoryAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return "Kategori tidak ditemukan.";

        // Cek apakah ada product yang mengikat category_id ini sebelum dihapus
        var hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == id);
        if (hasProducts)
        {
            // Mencegah crash database akibat aturan RESTRICT
            return "Gagal menghapus! Kategori ini masih digunakan oleh beberapa produk bahan kue.";
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        // Jika lolos dan berhasil dihapus (Jika punya anak, otomatis CASCADE di Postgres berjalan)
        return "Sukses";
    }
}