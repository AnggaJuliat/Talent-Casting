using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.ViewModels
{
    public class GroupListViewModels
    {
        public Guid? GroupId { get; set; }
        public string? GroupName { get; set; }
        public string? Description { get; set; }
        public List<ParentAccessVM> AccessParents { get; set; }
    }

    public class ParentAccessVM
    {
        public string? ParentCode { get; set; }
        public string? ParentName { get; set; }
        public bool HasAccess { get; set; }
    }
}
