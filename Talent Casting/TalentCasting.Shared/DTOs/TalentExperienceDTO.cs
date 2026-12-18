using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.DTOs
{
    public class TalentExperienceDTO
    {
        
          public string? ProgramName { get; set; }
          public int? ProductionYear { get; set; }
          public string? RoleName { get; set; }

          public string DisplayText => $"{ProgramName} ({ProductionYear}) - {RoleName}";
        
    }
}
