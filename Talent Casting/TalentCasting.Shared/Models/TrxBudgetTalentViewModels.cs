using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    public class TrxBudgetTalentViewModels
    {
        public TrxBudgetTalentModels Data { get; set; } = new();

        public IEnumerable<SelectListItem>? TalentList { get; set; }
    }
}
