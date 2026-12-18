using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentCasting.Shared.Models
{
    public class PaginationModels
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int MaxPagesToShow { get; set; } = 5;

        public int StartPage { get; set; }
        public int EndPage { get; set; }
    }
}
