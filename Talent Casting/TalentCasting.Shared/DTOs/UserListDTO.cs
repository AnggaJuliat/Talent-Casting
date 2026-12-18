using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.DTOs
{
    public class UserListDTO
    {
        public Guid? UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserPassword { get; set; }
        public string? UserEmail { get; set; }
        public string? UserFullName { get; set; }
        public Guid? GroupId { get; set; }
        public string? GroupName { get; set; }
        public bool IsDelete { get; set; }
        public bool IsActive { get; set; }
        public bool IsLdap { get; set; }
        public string? PasswordHash { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
