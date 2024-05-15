using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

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
    }
}
