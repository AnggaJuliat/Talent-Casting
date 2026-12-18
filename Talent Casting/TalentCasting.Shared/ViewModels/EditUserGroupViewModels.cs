using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.ViewModels
{
    public class EditUserGroupViewModel
    {
        public Guid? GroupId { get; set; }

        public string? GroupName { get; set; }
        public string? GroupDesc { get; set; }

        public List<MenuAccessItem> MenuItems { get; set; } = new();
        public List<string> SelectedMenuIds { get; set; } = new();
    }

}
