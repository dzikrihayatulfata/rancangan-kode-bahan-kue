using WebApplication1.Models;

namespace WebApplication1.Interface;

public interface IProductService
{
    // READ: Mengambil semua produk beserta data kategorinya
    Task<IEnumerable<Product>> GetAllProductsWithCategoryAsync();

    // CREATE: Input produk baru (Wajib validasi harga & stok >= 0)
    Task<bool> CreateProductAsync(Product product);

    // UPDATE: Mengubah data produk (harga/nama/kategori)
    Task<bool> UpdateProductAsync(Product product);

    // UPDATE LOGISTIK: Menambah stok (bahan kue baru datang)
    Task<bool> AddStockAsync(int productId, decimal amount);

    // UPDATE LOGISTIK: Mengurangi stok (proses bisnis penjualan bahan kue)
    Task<bool> ReduceStockAsync(int productId, decimal amount);
}