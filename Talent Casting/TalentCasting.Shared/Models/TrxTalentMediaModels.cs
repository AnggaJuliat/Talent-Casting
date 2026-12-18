using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    [Table("Trx_TalentMediaUpload")]
    public class TrxTalentMediaModels
    {
        
        [Column("media_id")]
        [Key]
        public Guid? MediaId { get; set; }
        [Column("talent_id")]
        public Guid? TalentId { get; set; }
        [Column("media_type")]
        public string? MediaType { get; set; }
        [Column("file_name")]
        public string? FileName { get; set; }
        [Column("original_file_name")]
        public string? OriginalFileName { get; set; }
        [Column("file_path")]
        public string? FilePath { get; set; }
        [Column("video_url")]
        public string? VideoUrl { get; set; }
        [Column("file_size")]
        public long? FileSize { get; set; }
        [Column("file_extension")]
        public string? FileExtension { get; set; }
        [Column("mime_type")]
        public string? MimeType { get; set; }
        [Column("uploaded_date")]
        public DateTime? UploadedAt { get; set; }
        [Column("uploaded_by")]
        public Guid? UploadedBy { get; set; }
        [Column("is_active")]
        public bool? IsActive { get; set; }
    }
}
