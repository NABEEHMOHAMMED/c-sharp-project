using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dclinic__system.Models
{
    [Table("TreatmentTbl")]
    public class Treatment
    {
        [Key]
        [Column("TreatId")]
        public int TreatId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("TreatName")]
        public string TreatName { get; set; }

        [Required]
        [Column("TreatCost")]
        public decimal TreatCost { get; set; }

        [StringLength(500)]
        [Column("TreatDesc")]
        public string TreatDesc { get; set; }
    }
}
