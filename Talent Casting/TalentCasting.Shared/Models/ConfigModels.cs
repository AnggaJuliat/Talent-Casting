using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    [Table("Config_MaxCount_FileUpload")]
    public class ConfigModels
    {
        [Column("upload_id")]
        public int? Id { get; set; }
        [Column("upload_type")]
        public string? UploadType { get; set; }
        [Column("max_upload")]
        public int? Count { get; set; }
    }
}
