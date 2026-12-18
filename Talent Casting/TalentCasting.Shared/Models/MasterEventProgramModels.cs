using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TalentCasting.Helpers;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    [Table("Mst_EventProgram")]
    public class MasterEventProgramModels
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("program_id")]
        public Guid? ProgramId { get; set; }

        [Required(ErrorMessage = "Event Program name is required.")]
        [StringLength(250, ErrorMessage = "Event Program name cannot exceed 250 characters.")]
        [Column("program_name")]
        [SanitizeInput]
        [Display(Name = "Event Program Name")]
        public string ProgramName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Program Year is required.")]
        [Column("program_year")]
        [Display(Name = "Event Program Year")]
        public int? ProgramYear { get; set; }

        [StringLength(200, ErrorMessage = "Event Program description cannot exceed 200 characters.")]
        [Column("program_desc")]
        [SanitizeInput]
        public string? ProgramDesc { get; set; }

        [StringLength(250)]
        [Column("image_file_name")]
        public string? ImageFileName { get; set; }

        [StringLength(150)]
        [Column("image_file_path")]
        public string? ImageFilePath { get; set; }

        [StringLength(10)]
        [Column("image_file_ext")]
        public string? ImageFileExt { get; set; }

        [Column("image_file_size_kb")]
        public long? ImageFileSizeKb { get; set; }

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
    }
}
