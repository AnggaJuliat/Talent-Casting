using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    public class SecuritySettings
    {
        public List<string> AllowedOrigins { get; set; } = new();
    }
}
