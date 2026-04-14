using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace exam_1.Models
{
    [Table("Products")]
    public class Product
    {
        [Key]
        [Column("article")]
        public string Article { get; set; } = null!;

        [Required]
        [Column("name")]
        public string Name { get; set; } = null!;

        [Required]
        [Column("unit")]
        public string Unit { get; set; } = null!;

        [Required]
        [Column("price", TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column("category_id")]
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; } = null!;

        [Column("manufacturer_id")]
        public int ManufacturerId { get; set; }
        [ForeignKey("ManufacturerId")]
        public virtual Manufacturer Manufacturer { get; set; } = null!;

        [Column("supplier_id")]
        public int SupplierId { get; set; }
        [ForeignKey("SupplierId")]
        public virtual Supplier Supplier { get; set; } = null!;

        [Column("discount_percent")]
        public int DiscountPercent { get; set; }

        [Column("stock_quantity")]
        public int StockQuantity { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("photo_path")]
        public string? PhotoPath { get; set; }
    }
}