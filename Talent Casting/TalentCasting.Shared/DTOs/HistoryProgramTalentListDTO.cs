using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.DTOs
{
    public class HistoryProgramTalentListDTO
    {
        public Guid Id { get; set; }
        public Guid TalentId { get; set; }
        public string? FullName { get; set; }
        public string? ProgramName { get; set; }
        public string? RoleName { get; set; }
        public int? ProgramYear { get; set; }
    }
}
