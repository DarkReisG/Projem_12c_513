using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projem_12c_513.Models
{
    [Table("Daire")]
    public class Daire
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(45)]
        public int DaireNumarasi { get; set; }

        [Required]
        [MaxLength(45)]
        public string OturanAdi { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime KayıtTarih {  get; set; }
    }
}
