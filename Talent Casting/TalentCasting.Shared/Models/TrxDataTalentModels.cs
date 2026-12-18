using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using TalentCasting.Helpers;

namespace TalentCasting.Shared.Models
{
    [Table("Trx_DataTalent")]
    public class TrxDataTalentModels
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("talent_id")]
        public Guid TalentId { get; set; }

        [Column("talent_full_name")]
        [Display(Name = "Full Name *")]
        [Required(ErrorMessage = "Full Name is required.")]
        [SanitizeInput]
        [StringLength(500, ErrorMessage = "Full Name cannot exceed 500 characters.")]
        public string? FullName { get; set; }

        [Column("agency_id")]
        [Display(Name = "Agency Name")]
        public Guid? AgencyId { get; set; }

        [Column("manager_id")]
        [Display(Name = "Manager Name")]
        public Guid? ManagerId { get; set; }

        [Column("image_file_name")]
        public string? ImageFileName { get; set; }

        [Column("image_file_path")]
        public string? ImageFilePath { get; set; }

        [Column("image_file_ext")]
        public string? ImageFileExt { get; set; }

        [Column("image_file_size_kb")]
        public long? ImageFileSizeKb { get; set; }

        [Column("birth_date", TypeName = "date")]
        public DateTime? BirthDate { get; set; }

        [Column("religion_id")]
        public int? ReligionId { get; set; }

        [Column("gender_id")]
        [Display(Name = "Gender *")]
        [Required(ErrorMessage = "Gender Field is required.")]
        public int? GenderId { get; set; }

        // STRING di DB
        [Column("language_id")]
        [Display(Name = "Proficient Languages")]
        public string? LanguageIdDb { get; set; }

        // LIST untuk UI (NotMapped)
        [NotMapped]
        public List<string> LanguageId
        {
            get => LanguageIdDb?.Split(';').ToList() ?? new List<string>();
            set => LanguageIdDb = string.Join(";", value);
        }

        [Column("clothes_id")]
        [Display(Name = "Clothes Size")]
        public int? ClothesId { get; set; }

        [Column("pant_size")]
        public int? Pant { get; set; }

        [Column("weight")]
        [Display(Name = "Weight *")]
        [Required(ErrorMessage = "Weight field is required.")]
        public decimal? Weight { get; set; }

        [Column("height")]
        [Display(Name = "Height *")]
        [Required(ErrorMessage = "Height field is required.")]
        public decimal? Height { get; set; }

        [Column("age")]
        public int? Age { get; set; }


        [Column("age_category_id")]
        public Guid? AgeCategory { get; set; }

        [Column("talent_desc")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        [Display(Name = "Description")]
        [SanitizeInput]
        public string? Desc { get; set; }

        [Column("facebook_url")]
        [Display(Name = "Facebook URL")]
        [StringLength(250, ErrorMessage = "Facebook URL cannot exceed 250 characters.")]
        [RegularExpression(@"^(https?:\/\/)?(www\.)?(facebook\.com|fb\.com)\/[a-zA-Z0-9_\.\-]+\/?$",
            ErrorMessage = "Invalid Facebook URL format. Must be a valid facebook.com link.")]
        [SanitizeInput]
        public string? FacebookUrl { get; set; }

        [Column("twitter_url")]
        [Display(Name = "X / Twitter URL")]
        [StringLength(250, ErrorMessage = "X / Twitter URL cannot exceed 250 characters.")]
        [RegularExpression(@"^(https?:\/\/)?(www\.)?(twitter\.com|x\.com)\/[a-zA-Z0-9_\-]+\/?$",
            ErrorMessage = "Invalid X/Twitter URL format. Must be a valid twitter.com or x.com link.")]
        [SanitizeInput]
        public string? TwitterUrl { get; set; }

        [Column("tiktok_url")]
        [Display(Name = "Tiktok URL")]
        [StringLength(250, ErrorMessage = "Tiktok URL cannot exceed 250 characters.")]
        [RegularExpression(@"^(https?:\/\/)?(www\.)?tiktok\.com\/@[a-zA-Z0-9_\.\-]+\/?$",
            ErrorMessage = "Invalid TikTok URL format. Must be a valid tiktok.com/@username link.")]
        [SanitizeInput]
        public string? TiktokUrl { get; set; }

        [Column("instagram_url")]
        [Display(Name = "Instagram URL")]
        [StringLength(250, ErrorMessage = "Instagram URL cannot exceed 250 characters.")]
        [RegularExpression(@"^(https?:\/\/)?(www\.)?instagram\.com\/[a-zA-Z0-9_\.\-]+\/?$",
            ErrorMessage = "Invalid Instagram URL format. Must be a valid instagram.com link.")]
        [SanitizeInput]
        public string? InstagramUrl { get; set; }

        [Column("youtube_url")]
        [Display(Name = "Youtube URL")]
        [StringLength(250, ErrorMessage = "Youtube URL cannot exceed 250 characters.")]
        [RegularExpression(@"^(https?:\/\/)?(www\.)?(youtube\.com\/[a-zA-Z0-9_\.\-\/]+|youtu\.be\/[a-zA-Z0-9_\.\-]+)\/?$",
            ErrorMessage = "Invalid YouTube URL format. Must be a valid youtube.com or youtu.be link.")]
        [SanitizeInput]
        public string? YoutubeUrl { get; set; }

        [Column("is_delete")]
        public bool IsDelete { get; set; }

        [Column("created_by")]
        public Guid? CreatedBy { get; set; }

        [Column("created_date")]
        public DateTime? CreatedDate { get; set; }

        [Column("updated_by")]
        public Guid? UpdatedBy { get; set; }

        [Column("updated_date")]
        public DateTime? UpdatedDate { get; set; }

        [Column("deleted_by")]
        public Guid? DeletedBy { get; set; }

        [Column("deleted_date")]
        public DateTime? DeletedDate { get; set; }

        // UI Only
        [NotMapped]
        public List<string>? VideoLinks { get; set; }
        [NotMapped]
        public List<string>? Experience { get; set; }
        [NotMapped]
        [Display(Name = "Gallery Photo")]
        public List<IFormFile>? GalleryFiles { get; set; }
        [NotMapped]
        public List<TrxTalentMediaModels>? ExistingGallery { get; set; }
        [NotMapped]
        public List<string>? ExistingVideos { get; set; }
        [NotMapped]
        public string? KeepOldProfile { get; set; }    // "true" / "false"

        [NotMapped]
        public List<Guid>? ExistingGalleryIds { get; set; }

    }
}
