using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ApiDeProdutos.Model.Base;

namespace ApiDeProdutos.Model
{
    [Table("Product")]
    public class Product : BaseEntitiy
    {
        
        [Column("name")]
        [Required]
        public required string Name { get; set; }
        [Column("price")]
        [Required]
        public decimal Price { get; set; }
        [Column("category")]
        [Required]
        public required string? Category { get; set; }


    }
}
