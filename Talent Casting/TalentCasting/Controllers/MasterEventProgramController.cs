using ClosedXML.Excel;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Razor.Hosting;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TalentCasting.Core;
using TalentCasting.Core.Services;
using TalentCasting.Filters;
using TalentCasting.Helpers;
using TalentCasting.Server.Helpers;
using TalentCasting.Services;
using TalentCasting.Shared;
using TalentCasting.Shared.Models;
using TalentCasting.Shared.ViewModels;

namespace TalentCasting.Controllers
{
    public class MasterEventProgramController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ActivityLogService _logService;
        private readonly IWebHostEnvironment _env;
        private readonly FileUploadService _upload;

        private const int PageSize = 10;

        public MasterEventProgramController(AppDbContext context, 
            ActivityLogService logService, IWebHostEnvironment env, FileUploadService upload)
        {
            _context = context;
            _logService = logService;
            _env = env;
            _upload = upload;
        }

        #region List of Data Event Program
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index(int page = 1, string? search = null, string sort = "latest")
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanView(user, MenuCode.MASTER_EVENT_PROGRAM))
            {
                TempData["WarningMessage"] = "You dont have access to Master Event Program Menu.";
                return RedirectToAction("Unauthorized", "Error");
            }

            int offset = (page - 1) * PageSize;

            string orderBy = sort.ToLower() switch
            {
                "az" => "ORDER BY program_name ASC",
                "za" => "ORDER BY program_name DESC",
                "oldest" => "ORDER BY created_date ASC",
                _ => "ORDER BY created_date DESC"
            };

            string sql;
            List<object> sqlParams = new();

            if (!string.IsNullOrEmpty(search))
            {
                sql = $@"
                    SELECT *
                    FROM Mst_EventProgram
                    WHERE is_delete = 0
                    AND (
                        program_name LIKE {{0}}
                        OR CAST(program_year AS VARCHAR(10)) LIKE {{0}}
                    )
                    {orderBy}
                    OFFSET {{1}} ROWS FETCH NEXT {{2}} ROWS ONLY;
                ";

                sqlParams.Add($"%{search}%");
                sqlParams.Add(offset);
                sqlParams.Add(PageSize);
            }
            else
            {
                sql = $@"
                    SELECT *
                    FROM Mst_EventProgram
                    WHERE is_delete = 0
                    {orderBy}
                    OFFSET {{0}} ROWS FETCH NEXT {{1}} ROWS ONLY;
                ";

                sqlParams.Add(offset);
                sqlParams.Add(PageSize);
            }

            var list = await _context.MstProgramAcara
                .FromSqlRaw(sql, sqlParams.ToArray())
                .ToListAsync();

            int totalCount;

            if (!string.IsNullOrEmpty(search))
            {
                totalCount = await _context.MstProgramAcara
                    .Where(x =>
                        !x.IsDelete &&
                        (
                            (x.ProgramName ?? "").Contains(search) ||
                            (x.ProgramYear.ToString() ?? "").Contains(search) ||
                            (x.ProgramDesc.ToString() ?? "").Contains(search)
                        )
                     )
                    .CountAsync();
            }
            else
            {
                totalCount = await _context.MstProgramAcara
                    .Where(x => !x.IsDelete)
                    .CountAsync();
            }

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

        #region View Create data Master Event Program
        [HttpGet]
        [Authorize]
        public IActionResult Create()
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.MASTER_EVENT_PROGRAM))
            {
                TempData["WarningMessage"] = "You dont have access to Add data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            return View();
        }
        #endregion

        #region POST Create data Master Event Program
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Create(MasterEventProgramModels model, IFormFile? file)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.MASTER_EVENT_PROGRAM))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to Add data.";
                return RedirectToAction(nameof(Index));
            }

            var programNameClean = (model.ProgramName ?? "").Trim();

            if (!ModelState.IsValid)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Invalid input data. Please check again.";
                return View(model);
            }

            var isReplay = await _context.MstProgramAcara
                .AnyAsync(x => x.ProgramName.ToLower() == programNameClean.ToLower() &&
                               x.CreatedDate > DateTime.Now.AddSeconds(-30) &&
                               !x.IsDelete);

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate request detected. Please wait a moment.";
                return View(model);
            }

            bool exists = await _context.MstProgramAcara
                .AnyAsync(x => x.ProgramName.ToLower() == programNameClean.ToLower() && !x.IsDelete);

            if (exists)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Event Program already exists.";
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

                var newEvent = new MasterEventProgramModels
                {
                    ProgramName = programNameClean,
                    ProgramYear = model.ProgramYear,
                    ProgramDesc = model.ProgramDesc ?? "",
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    IsDelete = false
                };

                // --- 3. SECURE FILE UPLOAD ---
                if (file != null && file.Length > 0)
                {
                    var uploadFolder = Path.Combine(_env.ContentRootPath, "Assets", "Uploads", "EventProgram");

                    // Gunakan service yang sudah ada pengecekan Magic Bytes & Randomize Name
                    var result = await _upload.ValidateAndSaveFileAsync(file, uploadFolder);

                    if (!result.Success)
                    {
                        TempData["SwalType"] = "error";
                        TempData["SwalMessage"] = result.Message;
                        return View(model);
                    }

                    newEvent.ImageFileName = result.FileName;
                    newEvent.ImageFilePath = "/Assets/Uploads/EventProgram/" + result.FileName;
                    newEvent.ImageFileSizeKb = file.Length;
                    newEvent.ImageFileExt = Path.GetExtension(file.FileName)?.Replace(".", "").ToLower();
                }

                _context.MstProgramAcara.Add(newEvent);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Create",
                    "Master Event Program",
                    $"Added new Event Program: {model.ProgramName}",
                    newEvent.CreatedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = "Event Program added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Failed to add Event Program. " + ex.Message;
                return View(model);
            }
        }
        #endregion

        #region View Update data Master Event Program
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Edit(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.MASTER_EVENT_PROGRAM))
            {
                TempData["WarningMessage"] = "You dont have access to Edit data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            var data = await _context.MstProgramAcara
                .FirstOrDefaultAsync(x => x.ProgramId == id && !x.IsDelete);

            if (data == null)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Event Program not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(data);
        }
        #endregion

        #region POST Update data Master Event Program
        [HttpPost]
        [Authorize]
        [PreventDuplicateParameter]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Edit(Guid id, MasterEventProgramModels model, IFormFile? file)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.MASTER_EVENT_PROGRAM))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to Edit data.";
                return RedirectToAction(nameof(Index));
            }

            var data = await _context.MstProgramAcara
                .FirstOrDefaultAsync(x => x.ProgramId == id && !x.IsDelete);

            if (data == null)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Data not found.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
                return View(model);

            var isReplay = await _context.MstProgramAcara
                .AnyAsync(x => x.ProgramId == id &&
                               x.ProgramName.ToLower() == (model.ProgramName ?? "").ToLower().Trim() &&
                               x.ProgramYear == model.ProgramYear &&
                               x.UpdatedDate > DateTime.Now.AddSeconds(-30));

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate update request detected. Please wait a moment.";
                return View(model);
            }

            try
            {
                data.ProgramName = (model.ProgramName ?? "").Trim();
                data.ProgramYear = model.ProgramYear;
                data.ProgramDesc = model.ProgramDesc;
                data.UpdatedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");
                data.UpdatedDate = DateTime.Now;

                if (file != null && file.Length > 0)
                {
                    var uploadFolder = Path.Combine(_env.ContentRootPath, "Assets", "Uploads", "EventProgram");

                    var result = await _upload.ValidateAndSaveFileAsync(file, uploadFolder);

                    if (!result.Success)
                    {
                        TempData["SwalType"] = "error";
                        TempData["SwalMessage"] = result.Message;
                        return View(data);
                    }

                    if (!string.IsNullOrEmpty(data.ImageFilePath))
                    {
                        var oldPath = Path.Combine(_env.ContentRootPath, data.ImageFilePath.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }

                    data.ImageFileName = result.FileName;
                    data.ImageFilePath = "/Assets/Uploads/EventProgram/" + result.FileName;
                }

                _context.MstProgramAcara.Update(data);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Update",
                    "Master Event Program",
                    $"Updated Event Program : {model.ProgramName}",
                    data.UpdatedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"Event Program '{data.ProgramName}' updated successfully!";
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

        #region Delete data Master Manager Talent
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanDelete(user, MenuCode.MASTER_EVENT_PROGRAM))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to delete data.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var program = await _context.MstProgramAcara
                    .FirstOrDefaultAsync(x => x.ProgramId == id && !x.IsDelete);

                if (program == null)
                {
                    TempData["SwalType"] = "error";
                    TempData["SwalMessage"] = "Data not found or already deleted.";
                    return RedirectToAction(nameof(Index));
                }

                program.IsDelete = true;
                program.DeletedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");
                program.DeletedDate = DateTime.Now;

                _context.MstProgramAcara.Update(program);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Delete",
                    "Master Event Program",
                    $"Deleted Program : {program.ProgramName}",
                    program.DeletedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"Program '{program.ProgramName}' deleted successfully!";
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
