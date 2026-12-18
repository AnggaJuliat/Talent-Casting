using TalentCasting.Shared.Models;

namespace TalentCasting.Services
{
    public static class SqlFilterBuilder
    {
        // GLOBAL FILTER WHERE CLAUSE
        public static string BuildWhere(TalentQueryRequest req)
        {
            string where = " WHERE t.is_delete = 0 ";

            // ===============================
            // 🔹 FILTER GENERAL
            // ===============================

            if (req.GenderId.HasValue)
                where += $" AND t.gender_id = '{req.GenderId.Value}' ";

            if (req.ReligionId.HasValue)
                where += $" AND t.religion_id = '{req.ReligionId.Value}' ";

            if (req.ClothesId.HasValue)
                where += $" AND t.clothes_id = '{req.ClothesId.Value}' ";

            if (req.AgencyId.HasValue)
                where += $" AND t.agency_id = '{req.AgencyId.Value}' ";

            if (req.AgeCategoryId.HasValue)
                where += $" AND t.age_category_id = '{req.AgeCategoryId.Value}' ";

            if (req.LanguageId.HasValue)
                where += $" AND (';' + t.language_id + ';') LIKE '%;{req.LanguageId};%' ";

            if (req.MinHeight.HasValue)
                where += $" AND t.height >= {req.MinHeight} ";

            if (req.MaxHeight.HasValue)
                where += $" AND t.height <= {req.MaxHeight} ";

            if (req.MinWeight.HasValue)
                where += $" AND t.weight >= {req.MinWeight} ";

            if (req.MaxWeight.HasValue)
                where += $" AND t.weight <= {req.MaxWeight} ";

            if (req.PantSize.HasValue)
                where += $" AND t.pant_size = {req.PantSize} ";

            // ===============================
            // 🔹 SEARCH BY NAME
            // ===============================
            if (!string.IsNullOrWhiteSpace(req.SearchName))
            {
                var sanitized = req.SearchName.Trim().Replace("'", "''");
                where += $" AND t.talent_full_name LIKE '%{sanitized}%' ";
            }

            return where;
        }


        // GLOBAL ORDER BY SORT
        public static string BuildOrderBy(string? sort)
        {
            return sort?.ToLower() switch
            {
                "az" => " ORDER BY t.talent_full_name ASC ",
                "za" => " ORDER BY t.talent_full_name DESC ",
                "oldest" => " ORDER BY t.created_date ASC ",
                _ => " ORDER BY t.created_date DESC "  // latest
            };
        }
    }
}
