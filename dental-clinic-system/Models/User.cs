using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dclinic__system.Models
{
    [Table("UserTbl")]
    public class User
    {
        [Key]
        [Column("UserId")]
        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("UserName")]
        public string UserName { get; set; }

        [Required]
        [StringLength(100)]
        [Column("UserPassword")]
        public string UserPassword { get; set; }

        [StringLength(50)]
        [Column("UserRole")]
        public string UserRole { get; set; }

        [StringLength(50)]
        [Column("Phone")]
        public string Phone { get; set; }
    }
}
