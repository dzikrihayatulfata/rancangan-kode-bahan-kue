using WebApplication1.Models;

namespace WebApplication1.Interface;

public interface ICategoryService
{
    // READ: Mengambil semua kategori untuk keperluan menu / dropdown input produk
    Task<IEnumerable<Category>> GetAllCategoriesAsync();

    // READ: Memanfaatkan index 'idx_category_parent_id' untuk ambil sub-kategori
    Task<IEnumerable<Category>> GetChildrenByParentIdAsync(int parentId);

    // CREATE: Input kategori baru
    Task<bool> CreateCategoryAsync(Category category);

    // DELETE: Menghapus kategori (Ingat aturan ON DELETE RESTRICT pada product)
    Task<string> DeleteCategoryAsync(int id);
}