using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TalentCasting.Shared.DTOs;
using TalentCasting.Shared.Models;

namespace TalentCasting.Shared.ViewModels
{
    public class ProgramDetailViewModels
    {
        public MasterEventProgramModels? Program { get; set; }
        public List<TalentListDTO>? TalentList { get; set; }

        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int From { get; set; }
        public int To { get; set; }
        public string Sort { get; set; }
    }
}
