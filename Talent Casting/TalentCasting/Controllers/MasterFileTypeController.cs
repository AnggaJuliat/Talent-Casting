using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Razor.Hosting;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TalentCasting.Core;
using TalentCasting.Filters;
using TalentCasting.Helpers;
using TalentCasting.Services;
using TalentCasting.Shared;
using TalentCasting.Shared.Models;

namespace TalentCasting.Controllers
{
    public class MasterFileTypeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ActivityLogService _logService;

        private const int PageSize = 10;

        public MasterFileTypeController(AppDbContext context, ActivityLogService logService)
        {
            _context = context;
            _logService = logService;
        }

        #region List of Data File Type
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index(int page = 1, string? search = null, string sort = "latest")
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanView(user, MenuCode.TYPE_FILE))
            {
                TempData["WarningMessage"] = "You dont have access to Master File Type Menu.";
                return RedirectToAction("Unauthorized", "Error");
            }

            int offset = (page - 1) * PageSize;

            string orderBy = sort.ToLower() switch
            {
                "az" => "ORDER BY type_name ASC",
                "za" => "ORDER BY type_name DESC",
                "oldest" => "ORDER BY created_date ASC",
                _ => "ORDER BY created_date DESC"
            };

            string sql;
            List<object> sqlParams = new();

            if (!string.IsNullOrEmpty(search))
            {
                sql = $@"
                SELECT *
                FROM Mst_FileCategory
                WHERE is_delete = 0
                AND (type_name LIKE {{0}} OR file_type LIKE {{0}})
                {orderBy}
                OFFSET {{1}} ROWS FETCH NEXT {{2}} ROWS ONLY;";
                sqlParams.Add($"%{search}%");
                sqlParams.Add(offset);
                sqlParams.Add(PageSize);
            }
            else
            {
                sql = $@"
                        SELECT *
                        FROM Mst_FileCategory
                        WHERE is_delete = 0
                        {orderBy}
                        OFFSET {{0}} ROWS FETCH NEXT {{1}} ROWS ONLY;";
                sqlParams.Add(offset);
                sqlParams.Add(PageSize);
            }

            var list = await _context.SysFileUploadConfig
                .FromSqlRaw(sql, sqlParams.ToArray())
                .ToListAsync();

            int totalCount = await _context.SysFileUploadConfig
            .Where(x =>
                !x.IsDelete &&
                (string.IsNullOrEmpty(search)
                || (x.TypeName ?? "").Contains(search)
                || (x.FileType ?? "").Contains(search)))
            .CountAsync();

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

        #region View Insert data Configuration File Upload
        [HttpGet]
        [Authorize]
        public IActionResult Create()
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.TYPE_FILE))
            {
                TempData["WarningMessage"] = "You dont have access to Add data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            return View();
        }
        #endregion

        #region POST Insert data Configuration File Upload
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Create(MasterFileTypeModels model)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.TYPE_FILE))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to add data.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Invalid input data. Please check again.";
                return View(model);
            }

            var typeNameClean = (model.TypeName ?? "").Trim();

            var isReplay = await _context.SysFileUploadConfig
                .AnyAsync(x => x.TypeName.ToLower() == typeNameClean.ToLower() &&
                               x.FileType == model.FileType &&
                               x.CreatedDate > DateTime.Now.AddSeconds(-30) &&
                               !x.IsDelete);

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate request detected. Please wait a moment.";
                return View(model);
            }

            bool exists = await _context.SysFileUploadConfig
                .AnyAsync(x => x.TypeName.ToLower() == typeNameClean.ToLower() && !x.IsDelete);

            if (exists)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Type Name already exists.";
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

                var newType = new MasterFileTypeModels
                {
                    TypeId = Guid.NewGuid(),
                    TypeName = typeNameClean,
                    FileType = model.FileType?.Trim() ?? string.Empty,
                    FileSize = model.FileSize,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    IsDelete = false
                };

                _context.SysFileUploadConfig.Add(newType);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync("Create", "Master File Type",
                    $"Added new File Type : {model.TypeName}", newType.CreatedBy ?? Guid.Empty);

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = "File Type added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Failed to add File Type. " + ex.Message;
                return View(model);
            }
        }
        #endregion

        #region View Update data Configuration File Upload
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Edit(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.TYPE_FILE))
            {
                TempData["WarningMessage"] = "You dont have access to Edit data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            var file = await _context.SysFileUploadConfig
                .FirstOrDefaultAsync(x => x.TypeId == id && !x.IsDelete);

            if (file == null)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Data not found.";
                TempData.Keep();
                return RedirectToAction(nameof(Index));
            }

            return View(file);
        }
        #endregion 

        #region POST Update data Configuration File Upload
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Edit(MasterFileTypeModels model)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.TYPE_FILE))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to Edit data.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
                return View(model);

            var typeNameClean = (model.TypeName ?? "").Trim();

            var isReplay = await _context.SysFileUploadConfig
                .AnyAsync(x => x.TypeId == model.TypeId &&
                               x.TypeName.ToLower() == typeNameClean.ToLower() &&
                               x.FileType == model.FileType &&
                               x.FileSize == model.FileSize &&
                               x.UpdatedDate > DateTime.Now.AddSeconds(-30));

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate update request detected. Please wait a moment.";
                return View(model);
            }

            var file = await _context.SysFileUploadConfig
                .FirstOrDefaultAsync(x => x.TypeId == model.TypeId && !x.IsDelete);

            if (file == null)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Data not found.";
                TempData.Keep();
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // --- PROSES UPDATE ---
                file.TypeName = typeNameClean;
                file.FileType = model.FileType?.Trim();
                file.FileSize = model.FileSize;
                file.UpdatedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");
                file.UpdatedDate = DateTime.Now;

                _context.SysFileUploadConfig.Update(file);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Update",
                    "Master File Type",
                    $"Updated File Type : {file.TypeName}",
                    file.UpdatedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"File Type '{file.TypeName}' updated successfully!";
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

        #region Delete data Master File Type
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanDelete(user, MenuCode.TYPE_FILE))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to delete data.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                
                var file = await _context.SysFileUploadConfig
                    .FirstOrDefaultAsync(x => x.TypeId == id && !x.IsDelete);

                if (file == null)
                {
                    TempData["SwalType"] = "error";
                    TempData["SwalMessage"] = "Data not found or already deleted.";
                    return RedirectToAction(nameof(Index));
                }

                file.IsDelete = true;
                file.DeletedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");
                file.DeletedDate = DateTime.Now;

                _context.SysFileUploadConfig.Update(file);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Delete",
                    "Master File Type",
                    $"Deleted File Type : {file.TypeName}",
                    file.DeletedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"File Type '{file.TypeName}' deleted successfully!";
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
