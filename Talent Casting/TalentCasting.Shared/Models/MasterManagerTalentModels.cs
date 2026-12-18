using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TalentCasting.Helpers;
using Microsoft.AspNetCore.Mvc.Rendering;
using TalentCasting.Shared.Models;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    [Table("Mst_ManagerTalent")]
    public class MasterManagerTalentModels
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("manager_id")]
        public Guid? ManagerId { get; set; }

        [Required(ErrorMessage = "Manager name is required.")]
        [StringLength(500, ErrorMessage = "Manager name cannot exceed 500 characters.")]
        [Column("manager_name")]
        [SanitizeInput]
        [Display(Name = "Manager Name")]
        public string? ManagerName { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
        [Column("manager_telp")]
        [Display(Name = "Phone Number")]
        public string? ManagerTelp { get; set; }

        [Required(ErrorMessage = "Please select an agency.")]
        [Column("agency_id")]
        [Display(Name = "Agency")]
        public Guid? AgencyId { get; set; }
        [NotMapped]
        public string? AgencyNameDisplay { get; set; }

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
