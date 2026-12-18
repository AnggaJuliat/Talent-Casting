using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    [Table("Sys_FileUploadConfig")]
    public class ConfigFileUploadModels
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("config_id")]
        public int ConfigId { get; set; }

        [Required]
        [StringLength(10)]
        [Column("config_file_code")]
        public string ConfigFileCode { get; set; } = string.Empty;

        [StringLength(100)]
        [Column("file_type")]
        public string? FileType { get; set; }

        [StringLength(100)]
        [Column("file_extention")]
        public string? FileExtention { get; set; }

        [Column("max_file_size_mb")]
        public int? MaxFileSizeMb { get; set; }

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
