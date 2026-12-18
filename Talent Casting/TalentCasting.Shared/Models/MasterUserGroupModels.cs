using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    [Table("Mst_UserGroup")]
    public class MasterUserGroupModels
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("group_id")]
        public Guid? GroupId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("group_name")]
        public string GroupName { get; set; } = string.Empty;

        [StringLength(200)]
        [Column("group_desc")]
        public string? GroupDesc { get; set; }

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

        [Column("is_delete")]
        public bool IsDelete { get; set; } = false;

        public ICollection<MasterUserModels> Users { get; set; }
    }
}
