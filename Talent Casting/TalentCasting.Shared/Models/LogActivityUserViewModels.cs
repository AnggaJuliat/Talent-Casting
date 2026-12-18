using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    public class LogActivityUserViewModels
    {
        public Guid Id { get; set; }
        public string? MenuName { get; set; }
        public string? ActionType { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? DisplayDescription { get; set; }
    }
}
