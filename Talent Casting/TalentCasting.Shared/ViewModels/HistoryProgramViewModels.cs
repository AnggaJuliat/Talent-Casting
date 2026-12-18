using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TalentCasting.Shared.DTOs;
using TalentCasting.Shared.Models;

namespace TalentCasting.Shared.ViewModels
{
    public class HistoryProgramModalVM
    {
       
            public Guid? TalentId { get; set; }
            public string FullName { get; set; }

            public List<HistoryProgramTalentListDTO> Programs { get; set; }
            public PaginationModels Pagination { get; set; }
    }
}
