using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TalentCasting.Helpers;

namespace TalentCasting.Shared.Models
{
    [Table("Trx_HistoryProgram")]
    public class TrxHistoryProgramTalentModels
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "Please select an Talent.")]
        [Column("talent_id")]
        [Display(Name = "Talent Name")]
        public Guid? TalentId { get; set; }

        [Required(ErrorMessage = "Please select an Program.")]
        [Column("program_id")]
        [Display(Name = "Program Name")]
        public Guid? ProgramId { get; set; }

        [StringLength(255, ErrorMessage = "Program description cannot exceed 255 characters")]
        [Column("program_desc")]
        [Display(Name = "Program Description")]
        public string? ProgramDesc { get; set; }

        [Required(ErrorMessage = "Please fill Role Name Field.")]
        [StringLength(500, ErrorMessage = "Role Name cannot exceed 500 characters")]
        [Column("role_name")]
        [SanitizeInput]
        [Display(Name = "Role Name")]
        public string? RoleName { get; set; }

        [Column("program_year")]
        [Display(Name = "Event Program Year")]
        public int? ProgramYear { get; set; }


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
