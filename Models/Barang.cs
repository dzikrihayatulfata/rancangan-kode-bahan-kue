namespace WebApplication1.Models
{
    public class Barang
    {
        public int Id { get; set; }
        public string Nama { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public decimal Harga { get; set; }
        public int Stok { get; set; }
        public string? FotoPath { get; set; }
    }
}