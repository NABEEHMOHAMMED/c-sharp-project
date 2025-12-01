using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dclinic__system.Models
{
    [Table("DoctorTbl")]
    public class Doctor
    {
        [Key]
        [Column("DocId")]
        public int DocId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("DocName")]
        public string DocName { get; set; }

        [Required]
        [StringLength(10)]
        [Column("DocGEN")]
        public string DocGender { get; set; }

        [Required]
        [StringLength(20)]
        [Column("DocPHONE")]
        public string DocPhone { get; set; }

        [StringLength(200)]
        [Column("DocAdd")]
        public string DocAddress { get; set; }

        [StringLength(100)]
        [Column("Docemail")]
        public string DocEmail { get; set; }
    }
}
