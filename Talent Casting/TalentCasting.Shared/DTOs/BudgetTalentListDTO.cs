using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.DTOs
{
    public class BudgetTalentListDTO
    {
        public Guid? BudgetId { get; set; }
        public Guid? TalentId { get; set; }
        public string? FullName { get; set; }
        public string? AgencyName { get; set; }
        public string? ProgramName { get; set; }
        public DateTime BudgetDate { get; set; }
        public string? ProgramDesc { get; set; }

        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        public decimal BudgetAmount { get; set; }
        public string? Remarks { get; set; }
        public bool IsDelete { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
