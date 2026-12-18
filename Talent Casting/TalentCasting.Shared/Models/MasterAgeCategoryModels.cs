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
    [Table("Mst_AgeCategory")]
    public class MasterAgeCategoryModels
    {
        [Key]
        [Column("age_id")]
        public Guid? AgeId { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Minimum Age is required.")]
        [Column("age_min")]
        [Display(Name = "Age Minimum")]
        public int? AgeMin { get; set; }

        [Required(ErrorMessage = "Maximum Age is required.")]
        [Column("age_max")]
        [Display(Name = "Age Maximum")]
        public int? AgeMax { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
        [Column("description")]
        [SanitizeInput]
        [Display(Name = "Description")]
        public string? Description { get; set; } = string.Empty;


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
