using BCrypt.Net;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Razor.Hosting;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TalentCasting.Core;
using TalentCasting.Filters;
using TalentCasting.Helpers;
using TalentCasting.Services;
using TalentCasting.Shared;
using TalentCasting.Shared.DTOs;
using TalentCasting.Shared.Models;
using TalentCasting.Shared.ViewModels;

namespace TalentCasting.Controllers
{
    [Authorize]
    public class MasterUserController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ActivityLogService _logService;
        private readonly ICompanyService _companyService;
        private const int PageSize = 10;

        public MasterUserController(AppDbContext context, ActivityLogService logService, ICompanyService companyService)
        {
            _context = context;
            _logService = logService;
            _companyService = companyService;
        }

        #region List of User
        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, string? search = null, string sort = "latest")
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanView(user, MenuCode.MANAGEMENT_USER))
            {
                TempData["WarningMessage"] = "You dont have access to User Management Menu.";
                return RedirectToAction("Unauthorized", "Error");
            }

            int offset = (page - 1) * PageSize;

            string orderBy = sort.ToLower() switch
            {
                "az" => "ORDER BY u.user_name ASC",
                "za" => "ORDER BY u.user_name DESC",
                "oldest" => "ORDER BY u.created_date ASC",
                _ => "ORDER BY u.created_date DESC"
            };

            string sql = @"
                SELECT 
                    u.user_id AS UserId,
                    u.user_name AS UserName,
                    u.user_fullname AS UserFullName,
                    u.user_password AS UserPassword,
                    u.user_email AS UserEmail,
                    u.group_id AS GroupId,
                    ug.group_name AS GroupName,
                    u.created_date AS CreatedDate,
                    u.is_delete AS IsDelete,
                    u.is_active AS IsActive,
                    u.PasswordHash AS PasswordHash,
                    u.is_ldap AS IsLdap
                FROM Mst_User u
                LEFT JOIN Mst_UserGroup ug ON ug.group_id = u.group_id
                WHERE u.is_delete = 0
            ";

            List<object> listParams = new();

            if (!string.IsNullOrEmpty(search))
            {
                sql += @"
                AND (
                    u.user_name LIKE @p0
                    OR ug.group_name LIKE @p0
                )";

                listParams.Add($"%{search}%");
            }

            sql += $@"
                    {orderBy}
                    OFFSET @p{listParams.Count} ROWS 
                    FETCH NEXT @p{listParams.Count + 1} ROWS ONLY;
                ";

            listParams.Add(offset);
            listParams.Add(PageSize);

            var list = await _context.Set<UserListDTO>()
                .FromSqlRaw(sql, listParams.ToArray())
                .ToListAsync();

            // === FIX COUNT TANPA RAW SQL / RAW CONNECTION ===
            var countQuery =
                from u in _context.MstUser
                join ug in _context.MstUserGroup on u.GroupId equals ug.GroupId into gug
                from groupData in gug.DefaultIfEmpty()
                where u.IsDelete == false
                select new { u, groupData };

            if (!string.IsNullOrEmpty(search))
            {
                countQuery = countQuery.Where(x =>
                    (x.u.UserName ?? "").Contains(search) ||
                    (x.groupData.GroupName ?? "").Contains(search)
                );
            }

            var totalCount = await countQuery.CountAsync();

            var pagination = PaginationBuilder.Build(
                totalItems: totalCount,
                currentPage: page,
                pageSize: PageSize
            );

            ViewBag.Search = search;
            ViewBag.Sort = sort;


            ViewBag.Pagination = pagination;

            return View(list);
        }
        #endregion

        #region View Create data User
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Create()
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.MANAGEMENT_USER))
            {
                TempData["WarningMessage"] = "You dont have access to Add data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            ViewBag.UserGroup = new SelectList(
                await _context.MstUserGroup
                    .Where(a => !a.IsDelete)
                    .OrderBy(a => a.GroupName)
                    .ToListAsync(),
                "GroupId",
                "GroupName"
            );

            return View();
        }
        #endregion

        #region POST Create data User
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Create(MasterUserModels model)
        {
            var userClaim = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(userClaim, MenuCode.MANAGEMENT_USER))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to add data.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.UserGroup = new SelectList(
                await _context.MstUserGroup.Where(a => !a.IsDelete).OrderBy(a => a.GroupName).ToListAsync(),
                "GroupId", "GroupName"
            );

            var userNameClean = (model.UserName ?? "").Trim();
            var userEmailClean = (model.UserEmail ?? "").Trim().ToLower();

            if (!ModelState.IsValid)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Invalid input data. Please check again.";
                return View(model);
            }

            var isReplay = await _context.MstUser
                .AnyAsync(x => (x.UserName.ToLower() == userNameClean.ToLower() ||
                                x.UserEmail.ToLower() == userEmailClean) &&
                               x.CreatedDate > DateTime.Now.AddSeconds(-30) &&
                               !x.IsDelete);

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate registration request detected. Please wait a moment.";
                return View(model);
            }

            if (!model.IsLdap)
            {
                if (!PassHelper.IsPasswordValid(model.UserPassword ?? ""))
                {
                    TempData["SwalType"] = "error";
                    TempData["SwalMessage"] = "Password must be at least 15 characters and contain lowercase letters, numbers, and special characters.";
                    return View(model);
                }
            }

            bool exists = await _context.MstUser
                .AnyAsync(x => (x.UserName.ToLower() == userNameClean.ToLower() ||
                                x.UserEmail.ToLower() == userEmailClean) && !x.IsDelete);

            if (exists)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Username or Email already exists.";
                return View(model);
            }

            try
            {
                var username = User.Identity?.Name ?? "System";
                Guid? userId = await _context.MstUser
                    .Where(u => u.UserName == username)
                    .Select(u => (Guid?)u.UserId)
                    .FirstOrDefaultAsync();

                if (userId == null)
                    userId = Guid.Parse("00000000-0000-0000-0000-000000000000");

                var newUser = new MasterUserModels
                {
                    UserId = Guid.NewGuid(),
                    UserName = userNameClean,
                    UserFullName = (model.UserFullName ?? "").Trim(),
                    UserEmail = userEmailClean,
                    IsLdap = model.IsLdap,
                    UserPassword = model.IsLdap
                        ? null
                        : BCrypt.Net.BCrypt.HashPassword(model.UserPassword ?? ""), // Hash aman
                    GroupId = model.GroupId,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    IsDelete = false
                };

                _context.MstUser.Add(newUser);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync("Create", "User Management",
                    $"Added new User : {newUser.UserName}", newUser.CreatedBy ?? Guid.Empty);

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = "User added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Failed to add User. " + ex.Message;
                return View(model);
            }
        }
        #endregion

        #region View Update data User
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var userClaim = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(userClaim, MenuCode.MANAGEMENT_USER))
            {
                TempData["WarningMessage"] = "You dont have access to Edit data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            var user = await _context.MstUser
                .FirstOrDefaultAsync(x => x.UserId == id && !x.IsDelete);

            if (user == null)
                return NotFound();

            var model = new EditUserModels
            {
                UserId = user.UserId,
                UserFullName = user.UserFullName,
                UserName = user.UserName,
                GroupId = user.GroupId,
                UserEmail = user.UserEmail,
                IsLdap = user.IsLdap,
                IsActive = user.IsActive,
                NewPassword = null
            };

            ViewBag.UserGroup = new SelectList(
                await _context.MstUserGroup
                    .Where(a => !a.IsDelete)
                    .OrderBy(a => a.GroupName)
                    .ToListAsync(),
                "GroupId",
                "GroupName",
                user.GroupId
            );

            return View(model);
        }
        #endregion

        #region POST Update data User
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Edit(EditUserModels model)
        {
            var userClaim = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(userClaim, MenuCode.MANAGEMENT_USER))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to edit data.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                ViewBag.UserGroup = new SelectList(
                    await _context.MstUserGroup.Where(a => !a.IsDelete).OrderBy(a => a.GroupName).ToListAsync(),
                    "GroupId", "GroupName");
                return View(model);
            }

            var userNameClean = (model.UserName ?? "").Trim();

            var isReplay = await _context.MstUser
                .AnyAsync(x => x.UserId == model.UserId &&
                               x.UserName.ToLower() == userNameClean.ToLower() &&
                               x.UserEmail.ToLower() == (model.UserEmail ?? "").ToLower().Trim() &&
                               x.GroupId == model.GroupId &&
                               x.UpdatedDate > DateTime.Now.AddSeconds(-30));

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate update request detected. Please wait a moment.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _context.MstUser
                .FirstOrDefaultAsync(x => x.UserId == model.UserId && !x.IsDelete);

            if (user == null)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "User not found.";
                return RedirectToAction(nameof(Index));
            }

            try
            {

                user.UserName = userNameClean;
                user.UserFullName = (model.UserFullName ?? "").Trim();
                user.UserEmail = (model.UserEmail ?? "").Trim().ToLower();
                user.IsLdap = model.IsLdap;
                user.IsActive = model.IsActive;

                if (!string.IsNullOrEmpty(model.NewPassword))
                {
                    user.UserPassword = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
                }

                user.GroupId = model.GroupId;
                user.UpdatedDate = DateTime.Now;
                user.UpdatedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");

                _context.MstUser.Update(user);
                await _context.SaveChangesAsync(); // Simpan ke DB

                await _logService.InsertAsync(
                    "Update",
                    "User Management",
                    $"Update data User: {model.UserName}",
                    user.UpdatedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"User '{user.UserName}' updated successfully!";
                TempData.Keep();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Failed to update. " + ex.Message;
                return View(model);
            }
        }
        #endregion

        #region Delete data User
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userClaim = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanDelete(userClaim, MenuCode.MANAGEMENT_USER))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to delete data.";
                return RedirectToAction(nameof(Index));
            }

            try
            {

                var user = await _context.MstUser
                    .FirstOrDefaultAsync(x => x.UserId == id && !x.IsDelete);

                if (user == null)
                {
                    TempData["SwalType"] = "error";
                    TempData["SwalMessage"] = "User not found or already deleted.";
                    return RedirectToAction(nameof(Index));
                }

                user.IsDelete = true;
                user.DeletedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");
                user.DeletedDate = DateTime.Now;

                _context.MstUser.Update(user);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Delete",
                    "User Management", // Nama modul diperjelas
                    $"Deleted data User : {user.UserName}",
                    user.DeletedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"User '{user.UserName}' deleted successfully!";
                TempData.Keep();
            }
            catch (Exception ex)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = $"Error deleting data: {ex.Message}";
                TempData.Keep();
            }

            return RedirectToAction(nameof(Index));
        }
        #endregion

    }
}
