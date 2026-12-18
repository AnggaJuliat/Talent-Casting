using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.DTOs
{
    public class TalentListDTO
    {
        public Guid? TalentId { get; set; }
        public string? FullName { get; set; }
        public string? GenderName { get; set; }
        public string? ReligionName { get; set; } 
        public string? ClothesSize { get; set; }
        public string? LanguageName { get; set; }
        public int? Pant { get; set; }
        public decimal? Weight { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? Desc { get; set; }
        public int? Age { get; set; }
        public decimal? Height { get; set; }
        public string? ImageFilePath { get; set; }
        public string? FacebookUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public string? TiktokUrl { get; set; }
        public string? YoutubeUrl { get; set; }
        public string? AgencyName { get; set; }

    }
}
