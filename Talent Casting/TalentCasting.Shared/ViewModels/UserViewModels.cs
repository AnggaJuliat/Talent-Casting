using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.ViewModels
{
    public class UserViewModels
    {
        public Guid? UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? UserFullName { get; set; }
        public string? UserEmail { get; set; }
        public string? UserPassword { get; set; }
        public Guid? GroupId { get; set; }
        public bool IsLdap { get; set; }
        public bool IsActive { get; set; }
        public string? NewPassword { get; set; }
        public string? PasswordHash { get; set; }
    }
}
