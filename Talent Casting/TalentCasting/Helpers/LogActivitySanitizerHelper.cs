namespace TalentCasting.Helpers
{
    public static class LogActivitySanitizerHelper
    {
        public static string GetDisplayDescription(string? menuName, string? actionType, string? rawDescription, bool isSuperAdmin)
        {
            if (isSuperAdmin)
                return rawDescription ?? string.Empty;

            return GetSafeDescription(menuName, actionType);
        }

        private static string GetSafeDescription(string? menuName, string? actionType)
        {
            string menu = menuName?.Trim() ?? string.Empty;
            string action = actionType?.Trim() ?? string.Empty;

            //======== MENU MASTER ========//
            if (menu.Equals("Master Agency", StringComparison.OrdinalIgnoreCase))
            {
                if (action.Equals("Create", StringComparison.OrdinalIgnoreCase))
                    return "Create Agency";

                if (action.Equals("Update", StringComparison.OrdinalIgnoreCase))
                    return "Update Agency";

                if (action.Equals("Delete", StringComparison.OrdinalIgnoreCase))
                    return "Delete Agency";

                if (action.Equals("Export", StringComparison.OrdinalIgnoreCase))
                    return "Export Data Agency";
            }

            if (menu.Equals("Master Manager Talent", StringComparison.OrdinalIgnoreCase))
            {
                if (action.Equals("Create", StringComparison.OrdinalIgnoreCase))
                    return "Create Manager Talent";

                if (action.Equals("Update", StringComparison.OrdinalIgnoreCase))
                    return "Update Manager Talent";

                if (action.Equals("Delete", StringComparison.OrdinalIgnoreCase))
                    return "Delete Manager Talent";

                if (action.Equals("Export", StringComparison.OrdinalIgnoreCase))
                    return "Export Manager Talent";
            }

            if (menu.Equals("Master Age Category", StringComparison.OrdinalIgnoreCase))
            {
                if (action.Equals("Create", StringComparison.OrdinalIgnoreCase))
                    return "Create Age Category";

                if (action.Equals("Update", StringComparison.OrdinalIgnoreCase))
                    return "Update Age Category";

                if (action.Equals("Delete", StringComparison.OrdinalIgnoreCase))
                    return "Delete Age Category";
            }

            if (menu.Equals("Master Event Program", StringComparison.OrdinalIgnoreCase))
            {
                if (action.Equals("Create", StringComparison.OrdinalIgnoreCase))
                    return "Create Event Program";

                if (action.Equals("Update", StringComparison.OrdinalIgnoreCase))
                    return "Update Event Prgoram";

                if (action.Equals("Delete", StringComparison.OrdinalIgnoreCase))
                    return "Delete Event Program";
            }

            if (menu.Equals("Master File Type", StringComparison.OrdinalIgnoreCase))
            {
                if (action.Equals("Create", StringComparison.OrdinalIgnoreCase))
                    return "Create File Type";

                if (action.Equals("Update", StringComparison.OrdinalIgnoreCase))
                    return "Update File Type";

                if (action.Equals("Delete", StringComparison.OrdinalIgnoreCase))
                    return "Delete File Type";
            }

            //============= USER MANAGEMENT ===================//
            if (menu.Equals("User", StringComparison.OrdinalIgnoreCase))
            {
                if (action.Equals("Create", StringComparison.OrdinalIgnoreCase))
                    return "Create User";

                if (action.Equals("Update", StringComparison.OrdinalIgnoreCase))
                    return "Update User";

                if (action.Equals("Delete", StringComparison.OrdinalIgnoreCase))
                    return "Delete User";
            }

            if (menu.Equals("Master User Group", StringComparison.OrdinalIgnoreCase))
            {
                if (action.Equals("Create", StringComparison.OrdinalIgnoreCase))
                    return "Create Group";

                if (action.Equals("Update", StringComparison.OrdinalIgnoreCase))
                    return "Update Group";

                if (action.Equals("Delete", StringComparison.OrdinalIgnoreCase))
                    return "Delete Group";
            }

            //========== TALENT MANAGEMENT =============//
            if (menu.Equals("Data Talent", StringComparison.OrdinalIgnoreCase))
            {
                if (action.Equals("Create", StringComparison.OrdinalIgnoreCase))
                    return "Create Data Talent";

                if (action.Equals("Update", StringComparison.OrdinalIgnoreCase))
                    return "Update Data Talent";

                if (action.Equals("Delete", StringComparison.OrdinalIgnoreCase))
                    return "Delete Data Talent";
            }

            if (menu.Equals("Transaction History Program Talent", StringComparison.OrdinalIgnoreCase))
            {
                if (action.Equals("Create", StringComparison.OrdinalIgnoreCase))
                    return "Create History Program Talent";

                if (action.Equals("Export", StringComparison.OrdinalIgnoreCase))
                    return "Export History Program Talent";
            }

            if (menu.Equals("Transaction Budget Talent", StringComparison.OrdinalIgnoreCase))
            {
                if (action.Equals("Create", StringComparison.OrdinalIgnoreCase))
                    return "Create History Program Talent";

                if (action.Equals("Update", StringComparison.OrdinalIgnoreCase))
                    return "Update Transaction Budget Talent";

                if (action.Equals("Delete", StringComparison.OrdinalIgnoreCase))
                    return "Update Transaction Budget Talent";

                if (action.Equals("Export", StringComparison.OrdinalIgnoreCase))
                    return "Export Transaction Budget Talent";
            }

            //========== TALENT MANAGEMENT =============//
            if (menu.Equals("Poster Archive", StringComparison.OrdinalIgnoreCase))
            {
                if (action.Equals("Download", StringComparison.OrdinalIgnoreCase))
                    return "Download Poster Archive";
            }

            if (menu.Equals("Talent Video Archive", StringComparison.OrdinalIgnoreCase))
            {
                if (action.Equals("Download", StringComparison.OrdinalIgnoreCase))
                    return "Download Talent Video Archive";

            }

            if (menu.Equals("Talent Photo Archive", StringComparison.OrdinalIgnoreCase))
            {
                if (action.Equals("Download", StringComparison.OrdinalIgnoreCase))
                    return "Download Talent Photo Archive";
            }


            if (!string.IsNullOrWhiteSpace(action) && !string.IsNullOrWhiteSpace(menu))
                return $"{action} {menu}";

            return action;
        }
    }
}
