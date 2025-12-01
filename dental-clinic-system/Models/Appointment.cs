using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dclinic__system.Models
{
    [Table("AppointmentTbl")]
    public class Appointment
    {
        [Key]
        [Column("ApId")]
        public int ApId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("Patient")]
        public string PatientName { get; set; }

        [Required]
        [Column("ApDate")]
        public DateTime ApDate { get; set; }

        [Required]
        [StringLength(50)]
        [Column("ApTime")]
        public string ApTime { get; set; }

        [Required]
        [StringLength(100)]
        [Column("Doctor")]
        public string DoctorName { get; set; }
    }
}
