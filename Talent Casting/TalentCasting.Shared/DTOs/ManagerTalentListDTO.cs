using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.DTOs
{
    public class ManagerTalentListDTO
    {
        
        public Guid ManagerId { get; set; }
        public string? ManagerName { get; set; }
        public string? ManagerTelp { get; set; }
        public Guid? AgencyId { get; set; }
        public string? AgencyName { get; set; }
        public bool IsDelete { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
