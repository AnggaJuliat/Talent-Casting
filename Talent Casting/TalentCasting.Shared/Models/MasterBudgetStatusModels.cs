using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    [Table("Mst_BudgetStatus")]
    public class MasterBudgetStatusModels
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("status_id")]
        public int StatusId { get; set; }

        [Required]
        [StringLength(10)]
        [Column("status_code")]
        public string StatusCode { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        [Column("status_name")]
        public string StatusName { get; set; } = string.Empty;

        [StringLength(200)]
        [Column("status_desc")]
        public string? StatusDesc { get; set; }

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
