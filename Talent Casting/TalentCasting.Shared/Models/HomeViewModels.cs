using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TalentCasting.Shared.DTOs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TalentCasting.Shared.Models
{
    public class HomeViewModels
    {
      
            public List<TalentListDTO>? TalentList { get; set; }
            public List<MasterEventProgramModels>? ProgramList { get; set; }

        [Display(Name = "Gender")]
        public int? GenderId { get; set; }

            // Optional: Page info
            public int Page { get; set; }
            public int PageSize { get; set; }
            public int TotalItems { get; set; }
            public string Sort { get; set; }
       
    }
}

