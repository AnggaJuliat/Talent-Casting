using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TalentCasting.Helpers;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    [Table("Mst_Agency")]
    public class MasterAgencyModels
    {
        [Key]
        [Column("agency_id")]
        public Guid? AgencyId { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Agency name is required.")]
        [StringLength(500, ErrorMessage = "Agency name cannot exceed 500 characters.")]
        [Column("agency_name")]
        [SanitizeInput]
        [Display(Name = "Agency Name")]
        public string? AgencyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Agency address is required.")]
        [StringLength(500, ErrorMessage = "Agency address cannot exceed 500 characters.")]
        [Column("agency_address")]
        [SanitizeInput]
        [Display(Name = "Agency Address")]
        public string? AgencyAddress { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
        [Column("agency_telp")]
        [Display(Name = "Phone Number")]
        public string? AgencyTelp { get; set; }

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

        [Column("is_delete")]
        public bool IsDelete { get; set; } = false;
    }
}
