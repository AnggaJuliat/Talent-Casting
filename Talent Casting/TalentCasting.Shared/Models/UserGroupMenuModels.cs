using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TalentCasting.Shared.Models
{
    [Table("Trx_UserGroupMenu")]
    public class UserGroupMenuModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public Guid Id { get; set; }

        [Column("group_id")]
        public Guid? GroupId { get; set; }

        [Column("menu_id")]
        public int? MenuId { get; set; }

        [Column("is_allowed")]
        public bool IsAllowed { get; set; } = true;

        [Column("created_by")]
        public Guid? CreatedBy { get; set; }

        [Column("created_date")]
        public DateTime? CreatedDate { get; set; }

        [Column("updated_by")]
        public Guid? UpdatedBy { get; set; }

        [Column("updated_date")]
        public DateTime? UpdatedDate { get; set; }

        [Column("is_delete")]
        public bool IsDelete { get; set; } = false;

        [Column("deleted_by")]
        public Guid? DeletedBy { get; set; }

        [Column("deleted_date")]
        public DateTime? DeletedDate { get; set; }
    }
}
