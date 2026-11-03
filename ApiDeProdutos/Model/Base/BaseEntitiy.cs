using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiDeProdutos.Model.Base
{
    public class BaseEntitiy
    {
        [Column("id")]
        [Key]
        [Required]
        public long Id { get; set; }
    }
}
