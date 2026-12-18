using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.ViewModels
{
    public class EditUserModels
    {
        public Guid? UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserFullName { get; set; }
        public string? UserEmail { get; set; }
        public Guid? GroupId { get; set; }
        public bool IsLdap { get; set; }
        public bool IsActive { get; set; }

        // Khusus untuk input password baru
        public string? NewPassword { get; set; }
    }
}
