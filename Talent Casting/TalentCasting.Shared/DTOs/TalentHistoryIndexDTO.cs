using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.DTOs
{
    public class TalentHistoryIndexDTO
    {
        public Guid Id { get; set; }
            public Guid TalentId { get; set; }
            public string? FullName { get; set; }
            public string? Gender { get; set; }
            public string? FirstProgramName { get; set; }
            public int ProgramCount { get; set; }
        public string? Desc { get; set; }
        public string? DescAge { get; set; }

        public DateTime CreatedDate { get; set; }

    }
}
