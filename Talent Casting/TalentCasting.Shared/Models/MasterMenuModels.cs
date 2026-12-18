using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TalentCasting.Shared.Models
{
    [Table("Mst_Menu")]
    public class MenuModel
    {
        [Key]
        [Column("Menu_id")]
        public int? MenuId { get; set; }

        [Column("Menu_code")]
        [StringLength(50)]
        public string MenuCode { get; set; } = string.Empty;

        [Column("Menu_name")]
        [StringLength(200)]
        public string MenuName { get; set; } = string.Empty;

        [Column("Link_action")]
        [StringLength(200)]
        public string? LinkAction { get; set; }

        [Column("Controller")]
        [StringLength(200)]
        public string? Controller { get; set; }

        [Column("Menu_order")]
        public int MenuOrder { get; set; }

        [Column("Parent_id")]
        [StringLength(50)]
        public string? ParentId { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("is_delete")]
        public bool IsDelete { get; set; } = false;
    }
}