namespace WebApplication1.Models;

public class CategoryTreeDto
{
    public string Nama { get; set; } = null!;
    public decimal? Harga { get; set; } // Nullable, diisi hanya jika ini adalah produk akhir
    public List<CategoryTreeDto> SubKategori { get; set; } = new List<CategoryTreeDto>();
}