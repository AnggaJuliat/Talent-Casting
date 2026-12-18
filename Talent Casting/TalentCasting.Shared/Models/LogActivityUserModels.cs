using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    [Table("Log_ActivityUser")]
    public class LogActivityUserModels
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("log_id")]
        public Guid? LogId { get; set; }

        [ForeignKey("User")]
        [Column("user_id")]
        public Guid? UserId { get; set; }

        public MasterUserModels? User { get; set; } 

        [StringLength(250)]
        [Column("user_name")]
        public string? UserName { get; set; }

        [StringLength(200)]
        [Column("menu_name")]
        public string? MenuName { get; set; }

        [StringLength(50)]
        [Column("action_type")]
        public string? ActionType { get; set; }

        [Column("record_id")]
        public int? RecordId { get; set; }

        [StringLength(50)]
        [Column("record_code")]
        public string? RecordCode { get; set; }

        [StringLength(250)]
        [Column("description")]
        public string? Description { get; set; } 

        [StringLength(250)]
        [Column("ip_address")]
        public string? IpAddress { get; set; }

        [Column("created_date")]
        public DateTime? CreatedDate { get; set; }
    }
}
