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
    [Table("Mst_FileCategory")]
    public class MasterFileTypeModels
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("type_id")]
        public Guid? TypeId { get; set; }

        [Required(ErrorMessage =  "Type name is required.")]
        [StringLength(200, ErrorMessage = "Type name cannot exceed 500 characters.")]
        [Column("type_name")]
        [SanitizeInput]
        [Display(Name = "Type Name")]
        public string? TypeName { get; set; }

        [Required(ErrorMessage = "File type is required.")]
        [StringLength(200, ErrorMessage = "File type cannot exceed 500 characters.")]
        [Column("file_type")]
        [SanitizeInput]
        [Display(Name = "Type File")]
        public string? FileType { get; set; }

        [Required(ErrorMessage = "File type is required.")]
        [Column("file_size")]
        [Display(Name = "File Size")]
        public long FileSize { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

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
        public bool IsDelete { get; set; }

        // Relasi ke Trx_TalentUpload
        //public ICollection<TrxTalentUploadModels>? TalentUploads { get; set; }
    }
}
