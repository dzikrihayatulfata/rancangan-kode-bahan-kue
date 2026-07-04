using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("product")]
public class Product
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("category_id")]
    public int CategoryId { get; set; }

    [Required]
    [Column("nama", TypeName = "varchar(150)")]
    public string Nama { get; set; } = null!;

    [Column("harga")]
    public decimal Harga { get; set; }

    [Column("stok")]
    public decimal Stok { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relasi ke Category
    [ForeignKey("CategoryId")]
    public virtual Category Category { get; set; } = null!;
}