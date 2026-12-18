using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    [Table("Log_LoginSecurity")]
    public class LoginSecurityModels
    {
        public Guid? Id { get; set; }
        public string? Username { get; set; }
        public int FailedCount { get; set; }
        public DateTime? LockedUntil { get; set; }
        public DateTime? LastFailedAttempt { get; set; }

    }
}
