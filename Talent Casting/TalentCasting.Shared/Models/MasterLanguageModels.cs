using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    [Table("Mst_language")]
    public class MasterLanguageModels
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int? LanguageId { get; set; }

        [Column("language_name")]
        public string? Language { get; set; }
    }
}
