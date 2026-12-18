using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TalentCasting.Shared.Models
{
    [Table("Mst_Talent")]
    public class MasterTalentModels
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("talent_id")]
        public int TalentId { get; set; }

        [Required]
        [StringLength(20)]
        [Column("talent_code")]
        public string TalentCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("full_name")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(100)]
        [Column("birth_place")]
        public string? BirthPlace { get; set; }

        [Column("birth_date")]
        public DateTime? BirthDate { get; set; }

        [StringLength(10)]
        [Column("gender")]
        public string? Gender { get; set; }

        [StringLength(255)]
        [Column("physical_traits")]
        public string? PhysicalTraits { get; set; }

        [StringLength(20)]
        [Column("phone_number")]
        public string? PhoneNumber { get; set; }

        [Column("religion_id")]
        public int? ReligionId { get; set; }

        [StringLength(50)]
        [Column("relationship_status")]
        public string? RelationshipStatus { get; set; }

        [StringLength(50)]
        [Column("blood_type")]
        public string? BloodType { get; set; }

        [Column("height_cm", TypeName = "decimal(5,2)")]
        public decimal? HeightCm { get; set; }

        [Column("weight_kg", TypeName = "decimal(5,2)")]
        public decimal? WeightKg { get; set; }

        [StringLength(10)]
        [Column("shoes_size")]
        public string? ShoesSize { get; set; }

        [StringLength(10)]
        [Column("pants_size")]
        public string? PantsSize { get; set; }

        [StringLength(10)]
        [Column("shirt_size")]
        public string? ShirtSize { get; set; }

        [StringLength(100)]
        [Column("manager_id")]
        public string? ManagerId { get; set; }

        [StringLength(255)]
        [Column("address")]
        public string? Address { get; set; }

        [StringLength(255)]
        [Column("education")]
        public string? Education { get; set; }

        [StringLength(255)]
        [Column("experience")]
        public string? Experience { get; set; }

        [StringLength(255)]
        [Column("languages")]
        public string? Languages { get; set; }

        [StringLength(255)]
        [Column("youtube_url")]
        public string? YoutubeUrl { get; set; }

        [StringLength(255)]
        [Column("instagram_url")]
        public string? InstagramUrl { get; set; }

        [StringLength(255)]
        [Column("facebook_url")]
        public string? FacebookUrl { get; set; }

        [StringLength(255)]
        [Column("twitter_url")]
        public string? TwitterUrl { get; set; }

        [StringLength(255)]
        [Column("photo_file_name")]
        public string? PhotoFileName { get; set; }

        [StringLength(255)]
        [Column("photo_file_path")]
        public string? PhotoFilePath { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("is_delete")]
        public bool IsDelete { get; set; } = false;

        [Column("created_by")]
        public int? CreatedBy { get; set; }

        [Column("created_date")]
        public DateTime? CreatedDate { get; set; } = DateTime.Now;

        [Column("updated_by")]
        public int? UpdatedBy { get; set; }

        [Column("updated_date")]
        public DateTime? UpdatedDate { get; set; }

        [Column("deleted_by")]
        public int? DeletedBy { get; set; }

        [Column("deleted_date")]
        public DateTime? DeletedDate { get; set; }
        //public ICollection<TrxTalentUploadModels>? TalentUploads { get; set; }
    }
}
