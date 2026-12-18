using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    [Table("Mst_User")]
    public class MasterUserModels
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("user_id")]
        public Guid? UserId { get; set; }

        [Required]
        [StringLength(250, ErrorMessage = "Username cannot exceed 250 characters.")]
        [Column("user_name")]
        [Display(Name = "Username")]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [StringLength(500, ErrorMessage = "Full Name cannot exceed 500 characters.")]
        [Column("user_fullname")]
        [Display(Name = "Full Name")]
        public string? UserFullName { get; set; }

        [Required]
        [StringLength(255, ErrorMessage = "Full Name cannot exceed 255 characters.")]
        [Display(Name = "Email")]
        [Column("user_email")]
        public string? UserEmail { get; set; }

        [StringLength(255, ErrorMessage = "Password cannot exceed 255 characters.")]
        [Display(Name = "Password")]
        [Column("user_password")]
        public string? UserPassword { get; set; }

        [Column("user_unit")]
        public string? UserUnit { get; set; }

        [ForeignKey("UserGroup")]
        [Required(ErrorMessage = "User Group must be selected.")]
        [Column("group_id")]
        public Guid? GroupId { get; set; }

        [Column("last_login_date")]
        public DateTime? LastLoginDate { get; set; }

        [Column("is_locked")]
        public bool IsLocked { get; set; } = false;

        [Column("is_ldap")]
        [Display(Name = "Is LDAP")]
        public bool IsLdap { get; set; } = false;

        [Column("is_active")]
        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        [Column("is_delete")]
        public bool IsDelete { get; set; } = false;

        [Column("created_by")]
        public Guid? CreatedBy { get; set; }

        [Column("created_date")]
        public DateTime? CreatedDate { get; set; }

        [Column("updated_by")]
        public Guid? UpdatedBy { get; set; }

        [Column("updated_date")]
        public DateTime? UpdatedDate { get; set; }

        [Column("deleted_by")]
        public Guid? DeletedBy { get; set; }

        [Column("deleted_date")]
        public DateTime? DeletedDate { get; set; }
        //public string? NewPassword { get; set; }
        public string? PasswordHash { get; set; }     // untuk login lokal
        public MasterUserGroupModels? Group { get; set; }
    }
}
