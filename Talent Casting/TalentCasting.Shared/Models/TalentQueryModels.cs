namespace TalentCasting.Shared.Models
{
    public class TalentQueryRequest
    {
        // ===========================
        // 🔹 FILTER PARAMETER
        // ===========================

        // Gender filter (null = All)
        public int? GenderId { get; set; }
        public int? ReligionId { get; set; }
        public Guid? AgencyId { get; set; }
        public int? ClothesId { get; set; }
        public int? LanguageId { get; set; }
        public Guid? AgeCategoryId { get; set; }
        public int? PantSize { get; set; }
        public decimal? MinHeight { get; set; }
        public decimal? MaxHeight { get; set; }
        public decimal? MinWeight { get; set; }
        public decimal? MaxWeight { get; set; }

        // Search keyword
        public string? SearchName { get; set; }


        // ===========================
        // 🔹 SORTING
        // ===========================
        // latest, az, za, oldest
        public string SortBy { get; set; } = "latest";


        // ===========================
        // 🔹 PAGINATION
        // ===========================
        private int _page = 1;
        public int Page
        {
            get => _page <= 0 ? 1 : _page;
            set => _page = value;
        }

        public int PageSize { get; set; } = 9;


        // ===========================
        // 🔹 EXTEND FILTER NEXT TIME
        // ===========================
        /*
        public int? MinHeight { get; set; }
        public int? MaxHeight { get; set; }

        public int? MinWeight { get; set; }
        public int? MaxWeight { get; set; }

        public int? AgencyId { get; set; }
        public int? ClothesSizeId { get; set; }
        public int? ReligionId { get; set; }
        */
    }
}
