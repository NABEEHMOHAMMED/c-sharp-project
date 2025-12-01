using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dclinic__system.Models
{
    [Table("PrescriptionTbl")]
    public class Prescription
    {
        [Key]
        [Column("PrescId")]
        public int PrescId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("PatName")]
        public string PatName { get; set; }

        [Required]
        [StringLength(50)]
        [Column("TreatName")]
        public string TreatName { get; set; }

        [Column("PrescCost")]
        public decimal PrescCost { get; set; }

        [Required]
        [StringLength(500)]
        [Column("Medicines")]
        public string Medicines { get; set; }

        [Column("PrescQty")]
        public int PrescQty { get; set; }
    }
}
