using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    [Table("Log_LoginSecurityIP")]
    public class LoginSecurityIPModels
    {
        public Guid? Id { get; set; }
        public string? IPAddress { get; set; }
        public int FailedCount { get; set; }
        public DateTime? LockedUntil { get; set; }
        public DateTime? LastFailedAttempt { get; set; }
    }
}
