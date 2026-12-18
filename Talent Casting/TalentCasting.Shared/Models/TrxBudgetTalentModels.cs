using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TalentCasting.Helpers;

namespace TalentCasting.Shared.Models
{
    [Table("Trx_BudgetTalent")]
    public class TrxBudgetTalentModels
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("budget_id")]
        public Guid? BudgetId { get; set; }

        [Required(ErrorMessage = "Please select an Talent.")]
        [Column("talent_id")]
        [Display(Name = "Talent Name")]
        public Guid? TalentId { get; set; }

        [Required(ErrorMessage = "Please select an Program.")]
        [Column("program_id")]
        [Display(Name = "Program Name")]
        public Guid? ProgramId { get; set; }

        [Required(ErrorMessage = "Please select an Agency.")]
        [Column("agency_id")]
        [Display(Name = "Agency Name")]
        public Guid? AgencyId { get; set; }

        [Required(ErrorMessage = "Please fill Budget Date Field.")]
        [Column("budget_date", TypeName = "date")]
        [Display(Name = "Budget Date")]
        public DateTime? BudgetDate { get; set; }


        [StringLength(255, ErrorMessage = "Program description cannot exceed 255 characters")]
        [Column("program_desc")]
        [SanitizeInput]
        [Display(Name = "Program Description")]
        public string? ProgramDesc { get; set; }

        [Required(ErrorMessage = "Please fill Budget Amount Field.")]
        [Column("budget_amount", TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Budget Amount cannot be negative.")]
        [Display(Name = "Budget Amount")]
        public decimal? BudgetAmount { get; set; }

        [StringLength(255, ErrorMessage = "Note cannot exceed 255 characters")]
        [Column("remarks")]
        [SanitizeInput]
        [Display(Name = "Note")]
        public string? Remarks { get; set; }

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
    }
}
