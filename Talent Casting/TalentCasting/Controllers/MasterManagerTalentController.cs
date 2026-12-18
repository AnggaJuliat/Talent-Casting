using ClosedXML.Excel;
using DocumentFormat.OpenXml.InkML;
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

namespace TalentCasting.Controllers
{
    public class MasterManagerTalentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ActivityLogService _logService;

        private const int PageSize = 10;

        public MasterManagerTalentController(AppDbContext context, ActivityLogService logService)
        {
            _context = context;
            _logService = logService;
        }

        #region List of Manager Talent
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index(int page = 1, string? search = null, string sort = "latest")
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanView(user, MenuCode.MASTER_MANAGER_TALENT))
            {
                TempData["WarningMessage"] = "You dont have access to Master Manager Talent.";
                return RedirectToAction("Unauthorized", "Error");
            }

            int offset = (page - 1) * PageSize;

            string orderBy = sort.ToLower() switch
            {
                "az" => "ORDER BY mt.manager_name ASC",
                "za" => "ORDER BY mt.manager_name DESC",
                "oldest" => "ORDER BY mt.created_date ASC",
                _ => "ORDER BY mt.created_date DESC"
            };

            string sql = @"
                SELECT 
                    mt.manager_id AS ManagerId,
                    mt.manager_name AS ManagerName,
                    mt.manager_telp AS ManagerTelp,
                    mt.agency_id AS AgencyId,
                    a.agency_name AS AgencyName,
                    mt.created_date AS CreatedDate,
                    mt.is_delete AS IsDelete 
                FROM Mst_ManagerTalent mt
                LEFT JOIN Mst_Agency a ON a.agency_id = mt.agency_id
                WHERE mt.is_delete = 0
            ";

            List<object> listParams = new();

            if (!string.IsNullOrEmpty(search))
            {
                sql += @"
                AND (
                    mt.manager_name LIKE @p0
                    OR mt.manager_telp LIKE @p0
                    OR a.agency_name LIKE @p0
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

            var list = await _context.Set<ManagerTalentListDTO>()
                .FromSqlRaw(sql, listParams.ToArray())
                .ToListAsync();

            // 🔥 FIX COUNT — TANPA RAW CONNECTION
            var countQuery =
            from mt in _context.MstManagerTalent
            join a in _context.MstAgency on mt.AgencyId equals a.AgencyId into ag
            from agency in ag.DefaultIfEmpty()
            where mt.IsDelete == false
            select new { mt, agency };

           if (!string.IsNullOrEmpty(search))
                {
                  countQuery = countQuery.Where(x =>
                      (x.mt.ManagerName ?? "").Contains(search) ||
                      (x.mt.ManagerTelp ?? "").Contains(search) ||
                      (x.agency.AgencyName ?? "").Contains(search)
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

        #region View Create Data Manager Talent
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Create()
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.MASTER_MANAGER_TALENT))
            {
                TempData["WarningMessage"] = "You dont have access to Add data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            ViewBag.Agency = new SelectList(
                await _context.MstAgency
                    .Where(a => !a.IsDelete)                  
                    .OrderBy(a => a.AgencyName)               
                    .ToListAsync(),
                "AgencyId",                                  
                "AgencyName"                                 
            );

            return View();
        }
        #endregion

        #region POST Create Data Manager Talent
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Create(MasterManagerTalentModels model)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.MASTER_MANAGER_TALENT))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to add data.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Agency = new SelectList(
                await _context.MstAgency
                    .Where(a => !a.IsDelete)
                    .OrderBy(a => a.AgencyName)
                    .ToListAsync(),
                "AgencyId",
                "AgencyName"
            );

            if (!ModelState.IsValid)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Invalid input data. Please check again.";
                return View(model);
            }

            var managerNameClean = (model.ManagerName ?? "").Trim();

            var isReplay = await _context.MstManagerTalent
                .AnyAsync(x => x.ManagerName.ToLower() == managerNameClean.ToLower() &&
                               x.AgencyId == model.AgencyId &&
                               x.CreatedDate > DateTime.Now.AddSeconds(-30) &&
                               !x.IsDelete);

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate request detected. Please wait a moment.";
                return View(model);
            }

            bool exists = await _context.MstManagerTalent
                .AnyAsync(x => x.ManagerName.ToLower() == managerNameClean.ToLower() && !x.IsDelete);

            if (exists)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Manager name already exists.";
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

                var newManager = new MasterManagerTalentModels
                {
                    ManagerId = Guid.NewGuid(),
                    ManagerName = managerNameClean,
                    ManagerTelp = model.ManagerTelp?.Trim() ?? string.Empty,
                    AgencyId = model.AgencyId,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    IsDelete = false
                };

                _context.MstManagerTalent.Add(newManager);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync("Create", "Master Manager Talent",
                    $"Added new Manager Talent : {model.ManagerName}", newManager.CreatedBy ?? Guid.Empty);

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = "Manager Talent added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Failed to add Manager Talent. " + ex.Message;
                return View(model);
            }
        }
        #endregion

        #region View Update data Master Manager Talent
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Edit(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.MASTER_MANAGER_TALENT))
            {
                TempData["WarningMessage"] = "You dont have access to Edit data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            var manager = await _context.MstManagerTalent
                .FirstOrDefaultAsync(x => x.ManagerId == id && !x.IsDelete);

            if (manager == null)
                return NotFound();

            ViewBag.Agency = new SelectList(
                await _context.MstAgency
                    .Where(a => !a.IsDelete)
                    .OrderBy(a => a.AgencyName)
                    .ToListAsync(),
                "AgencyId",
                "AgencyName",
                manager.AgencyId
            );

            return View(manager);
        }
        #endregion

        #region POST Update data Master Manager Talent
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Edit(MasterManagerTalentModels model)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.MASTER_MANAGER_TALENT))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to edit data.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Agency = new SelectList(
                    await _context.MstAgency
                        .Where(a => !a.IsDelete)
                        .OrderBy(a => a.AgencyName)
                        .ToListAsync(),
                    "AgencyId",
                    "AgencyName"
                );
                return View(model);
            }

            var managerNameClean = (model.ManagerName ?? "").Trim();

            var isReplay = await _context.MstManagerTalent
                .AnyAsync(x => x.ManagerId == model.ManagerId &&
                               x.ManagerName.ToLower() == managerNameClean.ToLower() &&
                               x.ManagerTelp == model.ManagerTelp &&
                               x.AgencyId == model.AgencyId &&
                               x.UpdatedDate > DateTime.Now.AddSeconds(-30));

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate update request detected. Please wait a moment.";
                return RedirectToAction(nameof(Index));
            }

            var manager = await _context.MstManagerTalent
                .FirstOrDefaultAsync(x => x.ManagerId == model.ManagerId && !x.IsDelete);

            if (manager == null)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Data not found.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                manager.ManagerName = managerNameClean;
                manager.ManagerTelp = model.ManagerTelp?.Trim();
                manager.AgencyId = model.AgencyId;
                manager.UpdatedDate = DateTime.Now;
                manager.UpdatedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");

                _context.MstManagerTalent.Update(manager);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Update",
                    "Master Manager Talent",
                    $"Updated Manager Talent: {manager.ManagerName}",
                    manager.UpdatedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"Manager Talent '{manager.ManagerName}' updated successfully!";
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

            if (!ActionPermissionHelper.CanDelete(user, MenuCode.MASTER_MANAGER_TALENT))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to delete data.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                
                var manager = await _context.MstManagerTalent
                    .FirstOrDefaultAsync(x => x.ManagerId == id && !x.IsDelete);

                if (manager == null)
                {
                    TempData["SwalType"] = "error";
                    TempData["SwalMessage"] = "Data not found or already deleted.";
                    return RedirectToAction(nameof(Index));
                }

                manager.IsDelete = true;
                manager.DeletedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");
                manager.DeletedDate = DateTime.Now;

                _context.MstManagerTalent.Update(manager);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Delete",
                    "Master Manager Talent",
                    $"Deleted manager Talent: {manager.ManagerName}",
                    manager.DeletedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"Manager '{manager.ManagerName}' deleted successfully!";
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

        #region Export to Excel
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ExportToExcel(string? search, string sort = "latest")
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanExport(user, MenuCode.MASTER_MANAGER_TALENT))
            {
                return Json(new { success = false, message = "No access export" });
            }

            var sqlParams = new List<object>();

            string orderBy = sort.ToLower() switch
            {
                "az" => "ORDER BY mt.manager_name ASC",
                "za" => "ORDER BY mt.manager_name DESC",
                "oldest" => "ORDER BY mt.created_date ASC",
                _ => "ORDER BY mt.created_date DESC"
            };

            string sql;

            if (!string.IsNullOrEmpty(search))
            {
                sql = $@"
                    SELECT 
                        mt.manager_id AS ManagerId,
                        mt.manager_name AS ManagerName,
                        mt.manager_telp AS ManagerTelp,
                        mt.agency_id AS AgencyId,
                        a.agency_name AS AgencyName,
                        mt.created_date AS CreatedDate,
                        mt.is_delete AS IsDelete
                    FROM Mst_ManagerTalent mt
                    LEFT JOIN Mst_Agency a ON a.agency_id = mt.agency_id
                    WHERE mt.is_delete = 0
                    AND (mt.manager_name LIKE {{0}} 
                        OR mt.manager_telp LIKE {{0}} 
                        OR a.agency_name LIKE {{0}})
                    {orderBy};";

                sqlParams.Add($"%{search}%");
            }
            else
            {
                sql = $@"
                    SELECT 
                        mt.manager_id AS ManagerId,
                        mt.manager_name AS ManagerName,
                        mt.manager_telp AS ManagerTelp,
                        mt.agency_id AS AgencyId,
                        a.agency_name AS AgencyName,
                        mt.created_date AS CreatedDate,
                        mt.is_delete AS IsDelete
                    FROM Mst_ManagerTalent mt
                    LEFT JOIN Mst_Agency a ON a.agency_id = mt.agency_id
                    WHERE mt.is_delete = 0
                    {orderBy};";
            }

            var data = await _context.Set<ManagerTalentListDTO>()
                .FromSqlRaw(sql, sqlParams.ToArray())
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Manager Talent List");

            ws.Cell(1, 1).Value = "No";
            ws.Cell(1, 2).Value = "Manager Name";
            ws.Cell(1, 3).Value = "Manager Telp";
            ws.Cell(1, 4).Value = "Agency Name";

            var headerRange = ws.Range(1, 1, 1, 4);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#333333");
            headerRange.Style.Font.FontColor = XLColor.White;

            int row = 2, no = 1;
            foreach (var item in data)
            {
                ws.Cell(row, 1).Value = no++;
                ws.Cell(row, 2).Value = item.ManagerName;
                ws.Cell(row, 3).Value = item.ManagerTelp;
                ws.Cell(row, 4).Value = item.AgencyName;
                row++;
            }

            ws.Columns().AdjustToContents();

            // Save to stream
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Seek(0, SeekOrigin.Begin);

            // Log export
            try
            {
                await _logService.InsertAsync(
                    "Export",
                    "Master Manager Talent",
                    $"User exported {data.Count} record(s). Search='{search}'. Sort='{sort}'",
                    Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000")
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine("Log Error: " + ex.Message);
            }

            string fileName = $"Master_Manager_Talent_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName
            );
        }
        #endregion

    }
}
