using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dclinic__system.Models
{
    [Table("PatientTbl")]
    public class Patient
    {
        [Key]
        [Column("PatId")]
        public int PatId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("PatName")]
        public string PatName { get; set; }

        [Required]
        [StringLength(10)]
        [Column("PatGEN")]
        public string PatGender { get; set; }

        [Required]
        [StringLength(20)]
        [Column("PatPHONE")]
        public string PatPhone { get; set; }

        [StringLength(200)]
        [Column("PatAdd")]
        public string PatAddress { get; set; }

        [Column("PatDOB")]
        public DateTime PatDOB { get; set; }

        [StringLength(20)]
        [Column("PatCNIC")]
        public string PatCnic { get; set; }

        [Column("PatAllergies")]
        public string PatAllergies { get; set; }
    }
}
