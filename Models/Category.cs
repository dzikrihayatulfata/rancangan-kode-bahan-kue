using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("category")]
public class Category
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("nama", TypeName = "varchar(150)")]
    public string Nama { get; set; } = null!;

    [Column("parent_id")]
    public int? ParentId { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relasi Self-Referencing (Hierarki Parent-Child)
    [ForeignKey("ParentId")]
    public virtual Category? Parent { get; set; }
    public virtual ICollection<Category> Children { get; set; } = new List<Category>();

    // Relasi ke Product
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}