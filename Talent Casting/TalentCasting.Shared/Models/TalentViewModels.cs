using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TalentCasting.Shared.DTOs;

namespace TalentCasting.Shared.Models
{
    public class TalentViewModels
    {
        public TalentListDTO? Basic { get; set; }
        public List<TalentGalleryDTO>? Galleries { get; set; }
        public List<TalentVideoDTO>? Links { get; set; }
        public List<TalentExperienceDTO>? Experiences { get; set; }
    }
}
