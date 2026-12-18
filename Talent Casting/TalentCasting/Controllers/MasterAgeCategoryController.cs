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
    [Authorize]
    public class MasterAgeCategoryController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ActivityLogService _logService;

        private const int PageSize = 10;

        public MasterAgeCategoryController(AppDbContext context, ActivityLogService logService)
        {
            _context = context;
            _logService = logService;
        }

        #region List of Age Category
        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, string? search = null, string sort = "latest")
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanView(user, MenuCode.MASTER_AGE_CATEGORY))
            {
                TempData["WarningMessage"] = "You dont have access to Master Age Category Menu.";
                return RedirectToAction("Unauthorized", "Error");
            }

            int offset = (page - 1) * PageSize;

            string orderBy = sort.ToLower() switch
            {
                "az" => "ORDER BY description ASC",
                "za" => "ORDER BY description DESC",
                "oldest" => "ORDER BY created_date ASC",
                _ => "ORDER BY created_date DESC"
            };

            string sql;
            List<object> sqlParams = new();

            if (!string.IsNullOrEmpty(search))
            {
                sql = $@"
                    SELECT *
                    FROM Mst_AgeCategory
                    WHERE is_delete = 0
                    AND description LIKE {{0}}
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
                    FROM Mst_AgeCategory
                    WHERE is_delete = 0
                    {orderBy}
                    OFFSET {{0}} ROWS FETCH NEXT {{1}} ROWS ONLY;";
                sqlParams.Add(offset);
                sqlParams.Add(PageSize);
            }

            var list = await _context.MstAgeCategory
                .FromSqlRaw(sql, sqlParams.ToArray())
                .ToListAsync();

            int totalCount = await _context.MstAgeCategory
                .Where(x => !x.IsDelete && (string.IsNullOrEmpty(search) || (x.Description ?? "").Contains(search)))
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

        #region View Insert data Master Age Category
        [HttpGet]
        public IActionResult Create()
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.MASTER_AGE_CATEGORY))
            {
                TempData["WarningMessage"] = "You dont have access to Add data.";
                return RedirectToAction("Unauthorized", "Error");
            }
            return View();
        }
        #endregion

        #region POST Insert data Master Age Category
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Create(MasterAgeCategoryModels model)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.MASTER_AGE_CATEGORY))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to add data.";
                return RedirectToAction(nameof(Index));
            }

            var desc = (model.Description ?? "").Trim();

            if (!ModelState.IsValid)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Invalid input data. Please check again.";
                return View(model);
            }

            if (model.AgeMin > model.AgeMax)
            {
                ModelState.AddModelError(nameof(model.AgeMax), "Maximum Age must be greater than or equal to Minimum Age.");
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Please make sure Maximum Age is greater than or equal to Minimum Age.";
                return View(model);
            }

            // --- SOLUSI ANTI-REPLAY / TOKEN REUSE ---
            // Cek apakah data yang sama persis baru saja masuk dalam 30 detik terakhir
            var isReplay = await _context.MstAgeCategory
                .AnyAsync(x => x.Description.ToLower() == desc.ToLower() &&
                               x.AgeMin == model.AgeMin &&
                               x.AgeMax == model.AgeMax &&
                               x.CreatedDate > DateTime.Now.AddSeconds(-30) &&
                               !x.IsDelete);

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate request detected. Please wait a moment.";
                return View(model);
            }

            // Validasi Duplikasi Permanen (Existing Data)
            bool exists = await _context.MstAgeCategory
                .AnyAsync(x => x.Description.ToLower() == desc.ToLower() && !x.IsDelete);

            if (exists)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Age Category already exists.";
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

                var newAge = new MasterAgeCategoryModels
                {
                    AgeMin = model.AgeMin,
                    AgeMax = model.AgeMax,
                    Description = desc,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    IsDelete = false
                };

                _context.MstAgeCategory.Add(newAge);
                await _context.SaveChangesAsync(); // Data baru benar-benar aman tersimpan di sini

                await _logService.InsertAsync("Create", "Master Age Category",
                    $"Added new Age Category: {model.Description}", newAge.CreatedBy ?? Guid.Empty);

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = "Age Category added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Failed to add Age Category. " + ex.Message;
                return View(model);
            }
        }
        #endregion

        #region View Update data Master Age Category
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.MASTER_AGE_CATEGORY))
            {
                TempData["WarningMessage"] = "You dont have access to Edit data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            var age = await _context.MstAgeCategory
                .FirstOrDefaultAsync(x => x.AgeId == id && !x.IsDelete);

            if (age == null)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Data not found.";
                TempData.Keep();
                return RedirectToAction(nameof(Index));
            }

            return View(age);
        }
        #endregion

        #region POST Update data Master Age Category
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")] 
        public async Task<IActionResult> Edit(MasterAgeCategoryModels model)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.MASTER_AGE_CATEGORY))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to edit data.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
                return View(model);

            if (model.AgeMin > model.AgeMax)
            {
                ModelState.AddModelError(nameof(model.AgeMax), "Maximum Age must be greater than or equal to Minimum Age.");
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Please make sure Maximum Age is greater than or equal to Minimum Age.";
                return View(model);
            }
         
            var isReplay = await _context.MstAgeCategory
                .AnyAsync(x => x.AgeId == model.AgeId &&
                               x.AgeMin == model.AgeMin &&
                               x.AgeMax == model.AgeMax &&
                               (x.Description ?? "").ToLower() == (model.Description ?? "").ToLower().Trim() &&
                               x.UpdatedDate > DateTime.Now.AddSeconds(-30));

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate update request detected. Please wait a moment.";
                return View(model);
            }

            var age = await _context.MstAgeCategory
                .FirstOrDefaultAsync(x => x.AgeId == model.AgeId && !x.IsDelete);

            if (age == null)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Data not found.";
                TempData.Keep();
                return RedirectToAction(nameof(Index));
            }

            age.AgeMin = model.AgeMin;
            age.AgeMax = model.AgeMax;
            age.Description = (model.Description ?? "").Trim();
            age.UpdatedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");
            age.UpdatedDate = DateTime.Now;

            _context.MstAgeCategory.Update(age);
            await _context.SaveChangesAsync();

            await _logService.InsertAsync(
                "Update",
                "Master Age Category",
                $"Updated Age Category: {age.Description}",
                age.UpdatedBy ?? Guid.Empty
            );

            TempData["SwalType"] = "success";
            TempData["SwalMessage"] = $"Age Category '{age.Description}' updated successfully!";
            TempData.Keep();

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete data Master Age Category
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanDelete(user, MenuCode.MASTER_AGE_CATEGORY))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to delete data.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var age = await _context.MstAgeCategory
                    .FirstOrDefaultAsync(x => x.AgeId == id && !x.IsDelete);

                if (age == null)
                {
                    TempData["SwalType"] = "error";
                    TempData["SwalMessage"] = "Data not found or already deleted.";
                    return RedirectToAction(nameof(Index));
                }

                age.IsDelete = true;
                age.DeletedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");
                age.DeletedDate = DateTime.Now;

                _context.MstAgeCategory.Update(age);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Delete",
                    "Master Age Category",
                    $"Deleted age category: {age.Description}",
                    age.DeletedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"Age Category '{age.Description}' deleted successfully!";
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
