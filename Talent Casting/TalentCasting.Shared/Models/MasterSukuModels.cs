using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    [Table("Mst_Suku")]
    public class MasterSukuModels
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("suku_id")]
        public int SukuId { get; set; }

        [Required]
        [StringLength(10)]
        [Column("suku_code")]
        public string SukuCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("suku_name")]
        public string SukuName { get; set; } = string.Empty;

        [Column("created_by")]
        public int? CreatedBy { get; set; }

        [Column("created_date")]
        public DateTime? CreatedDate { get; set; }

        [Column("updated_by")]
        public int? UpdatedBy { get; set; }

        [Column("updated_date")]
        public DateTime? UpdatedDate { get; set; }

        [Column("deleted_by")]
        public int? DeletedBy { get; set; }

        [Column("deleted_date")]
        public DateTime? DeletedDate { get; set; }

        [Column("is_delete")]
        public bool IsDelete { get; set; } = false;
    }
}
