using System.Security.Claims;

namespace TalentCasting.Helpers
{
    public class ActionPermissionHelper
    {
        private static readonly Dictionary<string, Dictionary<string, List<string>>> Permissions =
            new Dictionary<string, Dictionary<string, List<string>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Super Admin"] = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
                {
                    [MenuCode.HOME] = new List<string> { ActionCode.View },

                    [MenuCode.MASTER_AGENCY] = new List<string> { ActionCode.View, ActionCode.Add, ActionCode.Edit, ActionCode.Delete, ActionCode.Export },
                    [MenuCode.MASTER_MANAGER_TALENT] = new List<string> { ActionCode.View, ActionCode.Add, ActionCode.Edit, ActionCode.Delete, ActionCode.Export },
                    [MenuCode.MASTER_AGE_CATEGORY] = new List<string> { ActionCode.View, ActionCode.Add, ActionCode.Edit, ActionCode.Delete },
                    [MenuCode.MASTER_EVENT_PROGRAM] = new List<string> { ActionCode.View, ActionCode.Add, ActionCode.Edit, ActionCode.Delete },
                    [MenuCode.TYPE_FILE] = new List<string> { ActionCode.View, ActionCode.Add, ActionCode.Edit, ActionCode.Delete },

                    [MenuCode.MANAGEMENT_USER] = new List<string> { ActionCode.View, ActionCode.Add, ActionCode.Edit, ActionCode.Delete },
                    [MenuCode.GROUP_USER] = new List<string> { ActionCode.View, ActionCode.Add, ActionCode.Edit, ActionCode.Delete },
                    [MenuCode.LOG_ACTIVITY_USER] = new List<string> { ActionCode.View },

                    [MenuCode.DATA_TALENT] = new List<string> { ActionCode.View, ActionCode.Add, ActionCode.Edit, ActionCode.Delete },
                    [MenuCode.HISTORY_PROGRAM_TALENT] = new List<string> { ActionCode.View, ActionCode.Export, ActionCode.Add, ActionCode.Edit, ActionCode.Delete },
                    [MenuCode.DATA_BUDGET_TALENT] = new List<string> { ActionCode.View, ActionCode.Add, ActionCode.Edit, ActionCode.Delete, ActionCode.Export },

                    [MenuCode.POSTER_ARCHIVE] = new List<string> { ActionCode.View, ActionCode.Export },
                    [MenuCode.PHOTO_ARCHIVE] = new List<string> { ActionCode.View, ActionCode.Export },
                    [MenuCode.VIDEO_ARCHIVE] = new List<string> { ActionCode.View, ActionCode.Export }
                },

                ["User Management Administrator"] = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
                {
                    [MenuCode.HOME] = new List<string> { ActionCode.View },

                    [MenuCode.MANAGEMENT_USER] = new List<string> { ActionCode.View, ActionCode.Add, ActionCode.Edit, ActionCode.Delete },
                    [MenuCode.GROUP_USER] = new List<string> { ActionCode.View, ActionCode.Add, ActionCode.Edit, ActionCode.Delete },

                    [MenuCode.DATA_TALENT] = new List<string> { ActionCode.View, ActionCode.Add, ActionCode.Edit, ActionCode.Delete },
                    

                },

                ["Guest"] = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
                {
                    [MenuCode.HOME] = new List<string> { ActionCode.View },

                    [MenuCode.MASTER_AGENCY] = new List<string> { ActionCode.View },
                    [MenuCode.MASTER_MANAGER_TALENT] = new List<string> { ActionCode.View, ActionCode.Add, ActionCode.Edit, ActionCode.Delete, ActionCode.Export  },
                    [MenuCode.MASTER_AGE_CATEGORY] = new List<string> { ActionCode.View  },
                    [MenuCode.MASTER_EVENT_PROGRAM] = new List<string> { ActionCode.View, ActionCode.Add, ActionCode.Edit, ActionCode.Delete },
                    [MenuCode.TYPE_FILE] = new List<string> { ActionCode.View },


                    [MenuCode.DATA_TALENT] = new List<string> { ActionCode.View },
                    [MenuCode.HISTORY_PROGRAM_TALENT] = new List<string> { ActionCode.View },

                    [MenuCode.POSTER_ARCHIVE] = new List<string> { ActionCode.View },
                    [MenuCode.PHOTO_ARCHIVE] = new List<string> { ActionCode.View },
                    [MenuCode.VIDEO_ARCHIVE] = new List<string> { ActionCode.View }
                },

                ["Talent Administrator"] = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
                {
                    [MenuCode.HOME] = new List<string> { ActionCode.View },

                    [MenuCode.MASTER_AGENCY] = new List<string> { ActionCode.View },
                    [MenuCode.MASTER_MANAGER_TALENT] = new List<string> { ActionCode.View },
                    [MenuCode.MASTER_AGE_CATEGORY] = new List<string> { ActionCode.View },
                    [MenuCode.MASTER_EVENT_PROGRAM] = new List<string> { ActionCode.View },
                    [MenuCode.TYPE_FILE] = new List<string> { ActionCode.View },

                    [MenuCode.DATA_TALENT] = new List<string> { ActionCode.View, ActionCode.Add, ActionCode.Edit, ActionCode.Delete },
                    [MenuCode.HISTORY_PROGRAM_TALENT] = new List<string> { ActionCode.View, ActionCode.Export, ActionCode.Add, ActionCode.Edit, ActionCode.Delete },
                    [MenuCode.DATA_BUDGET_TALENT] = new List<string> { ActionCode.View, ActionCode.Add, ActionCode.Edit, ActionCode.Delete, ActionCode.Export },

                    [MenuCode.POSTER_ARCHIVE] = new List<string> { ActionCode.View, ActionCode.Export },
                    [MenuCode.PHOTO_ARCHIVE] = new List<string> { ActionCode.View, ActionCode.Export },
                    [MenuCode.VIDEO_ARCHIVE] = new List<string> { ActionCode.View, ActionCode.Export }
                },

                ["Auditor"] = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
                {
                    [MenuCode.HOME] = new List<string> { ActionCode.View },

                    [MenuCode.MASTER_AGENCY] = new List<string> { ActionCode.View },
                    [MenuCode.MASTER_MANAGER_TALENT] = new List<string> { ActionCode.View },
                    [MenuCode.MASTER_AGE_CATEGORY] = new List<string> { ActionCode.View},
                    [MenuCode.MASTER_EVENT_PROGRAM] = new List<string> { ActionCode.View },
                    [MenuCode.TYPE_FILE] = new List<string> { ActionCode.View },

                    [MenuCode.MANAGEMENT_USER] = new List<string> { ActionCode.View },
                    [MenuCode.GROUP_USER] = new List<string> { ActionCode.View },
                    [MenuCode.LOG_ACTIVITY_USER] = new List<string> { ActionCode.View },

                    [MenuCode.DATA_TALENT] = new List<string> { ActionCode.View },
                    [MenuCode.HISTORY_PROGRAM_TALENT] = new List<string> { ActionCode.View },
                    [MenuCode.DATA_BUDGET_TALENT] = new List<string> { ActionCode.View },

                    [MenuCode.POSTER_ARCHIVE] = new List<string> { ActionCode.View },
                    [MenuCode.PHOTO_ARCHIVE] = new List<string> { ActionCode.View },
                    [MenuCode.VIDEO_ARCHIVE] = new List<string> { ActionCode.View }
                },

                ["Administrator"] = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
                {
                    [MenuCode.HOME] = new List<string> { ActionCode.View },

                    [MenuCode.MASTER_AGENCY] = new List<string> { ActionCode.View, ActionCode.Edit },
                    [MenuCode.MASTER_MANAGER_TALENT] = new List<string> { ActionCode.View, ActionCode.Edit, },
                    [MenuCode.MASTER_AGE_CATEGORY] = new List<string> { ActionCode.View, ActionCode.Edit },
                    [MenuCode.MASTER_EVENT_PROGRAM] = new List<string> { ActionCode.View, ActionCode.Edit },
                    [MenuCode.TYPE_FILE] = new List<string> { ActionCode.View, ActionCode.Edit},

                    [MenuCode.LOG_ACTIVITY_USER] = new List<string> { ActionCode.View },

                    [MenuCode.DATA_TALENT] = new List<string> { ActionCode.View, ActionCode.Edit },
                    [MenuCode.HISTORY_PROGRAM_TALENT] = new List<string> { ActionCode.View },
  
                    [MenuCode.POSTER_ARCHIVE] = new List<string> { ActionCode.View, ActionCode.Export },
                    [MenuCode.PHOTO_ARCHIVE] = new List<string> { ActionCode.View, ActionCode.Export },
                    [MenuCode.VIDEO_ARCHIVE] = new List<string> { ActionCode.View, ActionCode.Export }
                },
            };

        public static string GetGroupName(ClaimsPrincipal user)
        {
            return user?.Claims?.FirstOrDefault(c => c.Type == "GroupName")?.Value ?? string.Empty;
        }

        public static bool HasActionAccess(ClaimsPrincipal user, string menuCode, string actionCode)
        {
            var groupName = GetGroupName(user);

            if (string.IsNullOrWhiteSpace(groupName))
                return false;

            if (!Permissions.ContainsKey(groupName))
                return false;

            if (!Permissions[groupName].ContainsKey(menuCode))
                return false;

            return Permissions[groupName][menuCode]
                .Contains(actionCode, StringComparer.OrdinalIgnoreCase);
        }

        public static bool CanView(ClaimsPrincipal user, string menuCode)
        {
            return HasActionAccess(user, menuCode, "VIEW");
        }

        public static bool CanAdd(ClaimsPrincipal user, string menuCode)
        {
            return HasActionAccess(user, menuCode, "ADD");
        }

        public static bool CanEdit(ClaimsPrincipal user, string menuCode)
        {
            return HasActionAccess(user, menuCode, "EDIT");
        }

        public static bool CanDelete(ClaimsPrincipal user, string menuCode)
        {
            return HasActionAccess(user, menuCode, "DELETE");
        }

        public static bool CanExport(ClaimsPrincipal user, string menuCode)
        {
            return HasActionAccess(user, menuCode, "EXPORT");
        }
    
   }
}
