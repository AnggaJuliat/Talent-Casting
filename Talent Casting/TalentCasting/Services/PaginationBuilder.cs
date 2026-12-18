using TalentCasting.Shared.Models; 


namespace TalentCasting.Services
{
    public static class PaginationBuilder
    {
        public static PaginationModels  Build(int totalItems, int currentPage, int pageSize, int maxPagesToShow = 5)
        {
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var model = new PaginationModels
            {
                CurrentPage = currentPage,
                TotalPages = totalPages,
                PageSize = pageSize,
                MaxPagesToShow = maxPagesToShow
            };

            int half = maxPagesToShow / 2;

            if (totalPages <= maxPagesToShow)
            {
                model.StartPage = 1;
                model.EndPage = totalPages;
            }
            else if (currentPage <= half)
            {
                model.StartPage = 1;
                model.EndPage = maxPagesToShow;
            }
            else if (currentPage + half >= totalPages)
            {
                model.StartPage = totalPages - maxPagesToShow + 1;
                model.EndPage = totalPages;
            }
            else
            {
                model.StartPage = currentPage - half;
                model.EndPage = currentPage + half;
            }

            return model;
        }
    }
}
