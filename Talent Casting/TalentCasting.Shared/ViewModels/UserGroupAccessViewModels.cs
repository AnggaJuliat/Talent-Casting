using System;
using System.Collections.Generic;

namespace TalentCasting.Shared.ViewModels
{
        public class CreateUserGroupViewModel
        {
            public string GroupName { get; set; } = string.Empty;
            public string? GroupDesc { get; set; }
            public Guid? GroupId { get; set; }

            public List<string> SelectedMenuIds { get; set; } = new();
            public List<MenuAccessItem> MenuItems { get; set; } = new();
        }

        public class MenuAccessItem
        {
            public int? MenuId { get; set; }
            public Guid? GroupId { get; set; }
            public int? MenuOrder { get; set; }
            public string MenuName { get; set; } = string.Empty;
            public string MenuCode { get; set; } = string.Empty;
            public string? ParentId { get; set; }
            public bool IsChecked { get; set; }
        }
}
