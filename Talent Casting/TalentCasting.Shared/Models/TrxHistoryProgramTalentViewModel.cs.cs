using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using TalentCasting.Shared.Models;

namespace TalentCasting.Shared.ViewModels
{
    public class TrxHistoryProgramTalentViewModel
    {
        public TrxHistoryProgramTalentModels Data { get; set; } = new();

        public IEnumerable<SelectListItem>? TalentList { get; set; }
        public IEnumerable<SelectListItem>? ProgramList { get; set; }
    }
}
