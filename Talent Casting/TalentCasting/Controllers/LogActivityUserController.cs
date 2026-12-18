using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.Hosting;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TalentCasting.Core;
using TalentCasting.Helpers;
using TalentCasting.Services;
using TalentCasting.Shared;
using TalentCasting.Shared.Models;

namespace TalentCasting.Controllers
{
    [Authorize]
    public class LogActivityUserController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ActivityLogService _logService;

        private const int PageSize = 10;

        public LogActivityUserController(AppDbContext context, ActivityLogService logService)
        {
            _context = context;
            _logService = logService;
        }

        #region List of Log Activity User
        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, string? search = null, string sort = "latest")
        {
            var userClaim = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanView(userClaim, MenuCode.LOG_ACTIVITY_USER))
            {
                TempData["WarningMessage"] = "You dont have access to Log Activity User Menu.";
                return RedirectToAction("Unauthorized", "Error");
            }

            var userName = User.Identity?.Name ?? "System";
            var groupName = User.Claims.FirstOrDefault(c => c.Type == "GroupName")?.Value;

            var user = await _context.MstUser
                .Include(x => x.Group)
                .FirstOrDefaultAsync(x => x.UserName == userName && x.IsActive && x.IsDelete == false);

            if (user == null)
            {
                return Forbid();
            }

            bool isSuperAdmin = string.Equals(groupName, "Super Admin", StringComparison.OrdinalIgnoreCase);
       
            int offset = (page - 1) * PageSize;

            string orderBy = sort switch
            {
                "oldest" => "ORDER BY created_date ASC",
                _ => "ORDER BY created_date DESC"
            };

            string sql;
            List<object> sqlParams = new();

            if (!string.IsNullOrEmpty(search))
            {
                sql = $@"
                    SELECT *
                    FROM Log_ActivityUser
                    WHERE (menu_name LIKE @p0 
                       OR action_type LIKE @p0)
                    {orderBy}
                    OFFSET @p1 ROWS FETCH NEXT @p2 ROWS ONLY;";

                sqlParams.Add($"%{search}%");
                sqlParams.Add(offset);
                sqlParams.Add(PageSize);
            }
            else
            {
                sql = $@"
                    SELECT *
                    FROM Log_ActivityUser
                    {orderBy}
                    OFFSET @p0 ROWS FETCH NEXT @p1 ROWS ONLY;";

                sqlParams.Add(offset);
                sqlParams.Add(PageSize);
            }

            var list = await _context.LogActivityUser
                .FromSqlRaw(sql, sqlParams.ToArray())
                .ToListAsync();

            int totalCount = await _context.LogActivityUser
                .Where(x =>
                    string.IsNullOrEmpty(search)
                    || (x.MenuName ?? "").Contains(search)
                    || (x.ActionType ?? "").Contains(search))
                .CountAsync();

            var pagination = PaginationBuilder.Build(
                totalItems: totalCount,
                currentPage: page,
                pageSize: PageSize
            );

            var viewModel = list.Select(x => new LogActivityUserViewModels
            {
                Id = x.LogId ?? Guid.Empty,
                MenuName = x.MenuName,
                ActionType = x.ActionType,
                CreatedDate = x.CreatedDate,
                DisplayDescription = LogActivitySanitizerHelper.GetDisplayDescription(
                    x.MenuName,
                    x.ActionType,
                    x.Description,
                    isSuperAdmin)
            }).ToList();

            ViewBag.Search = search;
            ViewBag.Sort = sort;
            ViewBag.Pagination = pagination;
            ViewBag.GroupName = groupName;

            return View(viewModel);
        }
        #endregion
    }
}
