using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace forsa_jadiduh.Models
{
    public partial class SystemAdmin
    {
        [Column("Id")]
        public int Id { get; set; }

        [Column("email")]
        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        [StringLength(200)]
        public string Email { get; set; }

        [Column("password")]
        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }

        [Column("name")]
        [Required(ErrorMessage = "الاسم مطلوب")]
        [StringLength(100)]
        public string Name { get; set; }

        [Column("phone")]
        [Phone(ErrorMessage = "رقم الهاتف غير صحيح")]
        [StringLength(20)]
        public string Phone { get; set; }

        public string? A_profile { get; set; }


        [Column("CID")]
        public int? CID { get; set; }

        [Column("EID")]
        public int? EID { get; set; }

        [Column("UserID")]
        public int? UserID { get; set; }

        [ForeignKey("CID")]
        public virtual Collage College { get; set; }

        [ForeignKey("EID")]
        public virtual Employment Employment { get; set; }

        [ForeignKey("UserID")]


        public virtual User User { get; set; }
    }
}