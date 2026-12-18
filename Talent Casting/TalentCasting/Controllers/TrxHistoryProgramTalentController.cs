using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using TalentCasting.Core;
using TalentCasting.Core.Interfaces;
using TalentCasting.Extention;
using TalentCasting.Filters;
using TalentCasting.Helpers;
using TalentCasting.Server.Helpers;
using TalentCasting.Services;
using TalentCasting.Shared.DTOs;
using TalentCasting.Shared.Models;
using TalentCasting.Shared.ViewModels;

namespace TalentCasting.Server.Controllers
{
    public class TrxHistoryProgramTalentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ActivityLogService _logService;

        private const int PageSize = 10;

        public TrxHistoryProgramTalentController(AppDbContext context, ActivityLogService logService)
        {
            _context = context;
            _logService = logService;
        }

        #region Get Program Description by Program Id
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public JsonResult GetProgramDesc(Guid? id)
        {
            var program = _context.MstProgramAcara
                            .Where(x => x.ProgramId == id)
                            .Select(x => new
                            {
                                x.ProgramDesc,
                                x.ProgramYear
                            })
                            .FirstOrDefault();

            if (program == null)
            {
                return Json(new { success = false, message = "Program not found" });
            }

            return Json(new
            {
                success = true,
                data = new
                {
                    desc = program.ProgramDesc,
                    year = program.ProgramYear
                }
            });
        }
        #endregion

        #region Get Program By Talent

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetProgramsByTalent(Guid talentId, int page = 1)
        {
            int pageSize = 5;
            int offset = (page - 1) * pageSize;

            string sql = @"
                SELECT
                    hp.id AS Id,
                    e.program_name AS ProgramName,
                    hp.role_name AS RoleName,
                    hp.program_year AS ProgramYear,
                    hp.talent_id AS TalentId,
                    t.talent_full_name AS FullName
                FROM Trx_HistoryProgram hp
                LEFT JOIN Mst_EventProgram e ON e.program_id = hp.program_id
                LEFT JOIN Trx_DataTalent t ON t.talent_id = hp.talent_id
                WHERE hp.talent_id = @p0 AND hp.is_delete = 0
                ORDER BY hp.created_date DESC
                OFFSET @p1 ROWS FETCH NEXT @p2 ROWS ONLY;
            ";

            var list = await _context.Set<HistoryProgramTalentListDTO>()
                .FromSqlRaw(sql, talentId, offset, pageSize)
                .ToListAsync();

            int total = await _context.TrxHistoryTalentProgram
                .Where(x => x.TalentId == talentId && !x.IsDelete)
                .CountAsync();

            string fullName = await _context.TrxTalent
                .Where(x => x.TalentId == talentId)
                .Select(x => x.FullName)
                .FirstOrDefaultAsync();

            var pagination = PaginationBuilder.Build(total, page, pageSize);
            ViewBag.Pagination = pagination;
            var vm = new HistoryProgramModalVM
            {
                TalentId = talentId,
                FullName = fullName ?? "",
                Programs = list,
                Pagination = pagination
            };

            return PartialView("_ModalProgramsList", vm);
        }
        #endregion

        #region List of Data Transaction History Program Talent
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index(int page = 1, string? search = null, string sort = "latest")
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanView(user, MenuCode.HISTORY_PROGRAM_TALENT))
            {
                TempData["WarningMessage"] = "You dont have access to History Program Talent Menu.";
                return RedirectToAction("Unauthorized", "Error");
            }

            int offset = (page - 1) * PageSize;

            // 1) Build ORDER BY dynamically
            string orderBy = sort.ToLower() switch
            {
                "az" => "ORDER BY FullName ASC",
                "za" => "ORDER BY FullName DESC",
                "oldest" => "ORDER BY CreatedDate ASC",
                _ => "ORDER BY CreatedDate DESC"
            };

            // 2) Dynamic search filter
            string searchFilter = "";
            if (!string.IsNullOrWhiteSpace(search))
            {
                // pakai dt.talent_full_name karena itu yang kita select di CTE
                searchFilter = " AND dt.talent_full_name LIKE '%' + @search + '%' ";
            }

            // 3) SQL untuk ambil 1 row per talent
            string sql = $@"
                WITH CTE AS (
                    SELECT
                        hp.id AS Id,
                        dt.talent_id AS TalentId,
                        dt.talent_full_name AS FullName,
                        g.gender_name AS Gender,
                        dt.talent_desc AS [Desc],
                        ac.description AS DescAge,
                        e.program_name AS FirstProgramName,
                        hp.created_date AS CreatedDate,
                        COUNT(*) OVER (PARTITION BY dt.talent_id) AS ProgramCount,
                        ROW_NUMBER() OVER (
                            PARTITION BY dt.talent_id 
                            ORDER BY hp.created_date DESC
                        ) AS RowNum
                    FROM Trx_HistoryProgram hp
                    LEFT JOIN Trx_DataTalent dt ON dt.talent_id = hp.talent_id
                    LEFT JOIN Mst_AgeCategory ac ON ac.age_id = dt.age_category_id
                    LEFT JOIN Mst_EventProgram e ON e.program_id = hp.program_id
                    LEFT JOIN Mst_Gender g ON dt.gender_id = g.id
                    WHERE hp.is_delete = 0
                    {searchFilter}
                )
                SELECT 
                    Id,
                    TalentId,
                    FullName,
                    Gender,
                    DescAge,
                    [Desc],
                    FirstProgramName,
                    ProgramCount,
                    CreatedDate
                FROM CTE
                WHERE RowNum = 1
                {orderBy}
                OFFSET @p0 ROWS FETCH NEXT @p1 ROWS ONLY;
            ";

            var parameters = new List<object>();

            if (!string.IsNullOrWhiteSpace(search))
                parameters.Add(new SqlParameter("@search", search));
            else
                parameters.Add(new SqlParameter("@search", DBNull.Value));

            parameters.Add(new SqlParameter("@p0", offset));
            parameters.Add(new SqlParameter("@p1", PageSize));

            var list = await _context.TalentHistoryIndexDTO
                .FromSqlRaw(sql, parameters.ToArray())
                .ToListAsync();

            // 4) Hitung total TALENT (distinct) yang muncul di list (bukan total program)
            var totalTalentQuery = _context.TrxTalent
                .Where(t => !t.IsDelete);

            // Kalau ada search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                totalTalentQuery = totalTalentQuery
                    .Where(t => t.FullName.Contains(search));
            }

            int totalCount = await totalTalentQuery.CountAsync();

            var pagination = PaginationBuilder.Build(totalCount, page, PageSize);
            ViewBag.Pagination = pagination;
            ViewBag.Search = search;
            ViewBag.Sort = sort;

            return View(list);
        }
        #endregion

        #region Create data Transaction History Program Talent
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Create()
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.HISTORY_PROGRAM_TALENT))
            {
                TempData["WarningMessage"] = "You dont have access to Add data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            ViewBag.Event = new SelectList(
               await _context.MstProgramAcara
                   .Where(a => !a.IsDelete)
                   .OrderBy(a => a.ProgramName)
                   .ToListAsync(),
               "ProgramId",
               "ProgramName"
           );

            ViewBag.Talent = new SelectList(
                await _context.TrxTalent
                    .Where(a => !a.IsDelete)
                    .OrderBy(a => a.FullName)
                    .ToListAsync(),
                "TalentId",
                "FullName"
            );

           

            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")] // 1. Tambahkan Rate Limiting
        public async Task<IActionResult> Create(TrxHistoryProgramTalentModels model)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.HISTORY_PROGRAM_TALENT))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to add data.";
                return RedirectToAction(nameof(Index));
            }

            // Siapkan dropdown agar tidak error saat balik ke view
            ViewBag.Talent = new SelectList(
                await _context.TrxTalent.Where(a => !a.IsDelete).OrderBy(a => a.FullName).ToListAsync(),
                "TalentId", "FullName");

            ViewBag.Event = new SelectList(
                await _context.MstProgramAcara.Where(a => !a.IsDelete).OrderBy(a => a.ProgramName).ToListAsync(),
                "ProgramId", "ProgramName");

            if (!ModelState.IsValid)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Invalid input data. Please check again.";
                return View(model);
            }

            // --- 2. SOLUSI ANTI-REPLAY / IDEMPOTENCY ---
            // Cek apakah ada entri transaksi yang sama persis masuk dalam 30 detik terakhir
            // Ini untuk mematikan isu Token Reuse "LALALAMOV"
            var isReplay = await _context.TrxHistoryTalentProgram
                .AnyAsync(x => x.TalentId == model.TalentId &&
                               x.ProgramId == model.ProgramId &&
                               (x.RoleName ?? "") == (model.RoleName ?? "").Trim() &&
                               x.CreatedDate > DateTime.Now.AddSeconds(-30) &&
                               !x.IsDelete);

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate request detected. Data is already being processed.";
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

                var newHistory = new TrxHistoryProgramTalentModels
                {
                    Id = Guid.NewGuid(),
                    TalentId = model.TalentId,
                    ProgramId = model.ProgramId,
                    ProgramDesc = (model.ProgramDesc ?? "").Trim(),
                    ProgramYear = model.ProgramYear,
                    RoleName = (model.RoleName ?? "").Trim(),
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    IsDelete = false
                };

                _context.TrxHistoryTalentProgram.Add(newHistory);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync("Create", "Transaction History Program Talent",
                    $"Added new History: TalentID {model.TalentId} to ProgramID {model.ProgramId}",
                    newHistory.CreatedBy ?? Guid.Empty);

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = "Transaction History Program Talent added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Failed to add data. " + ex.Message;
                return View(model);
            }
        }
        #endregion

        #region Update data Transaction History Program Talent
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Edit(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.HISTORY_PROGRAM_TALENT))
            {
                TempData["WarningMessage"] = "You dont have access to Edit data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            var history = await _context.TrxHistoryTalentProgram
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete);

            if (history == null)
                return NotFound();

            ViewBag.Talent = new SelectList(
                await _context.TrxTalent
                    .Where(a => !a.IsDelete)
                    .OrderBy(a => a.FullName)
                    .ToListAsync(),
                "TalentId",
                "FullName",
                history.TalentId
            );

            ViewBag.Event = new SelectList(
                await _context.MstProgramAcara
                    .Where(a => !a.IsDelete)
                    .OrderBy(a => a.ProgramName)
                    .ToListAsync(),
                "ProgramId",
                "ProgramName",
                history.ProgramId
            );

            return View(history);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Edit(TrxHistoryProgramTalentModels model)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.HISTORY_PROGRAM_TALENT))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to edit data.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Talent = new SelectList(
                    await _context.TrxTalent.Where(a => !a.IsDelete).OrderBy(a => a.FullName).ToListAsync(),
                    "TalentId", "FullName");

                ViewBag.Event = new SelectList(
                    await _context.MstProgramAcara.Where(a => !a.IsDelete).OrderBy(a => a.ProgramName).ToListAsync(),
                    "ProgramId", "ProgramName");

                return View(model);
            }

            var isReplay = await _context.TrxHistoryTalentProgram
                .AnyAsync(x => x.Id == model.Id &&
                               x.TalentId == model.TalentId &&
                               x.ProgramId == model.ProgramId &&
                               (x.RoleName ?? "") == (model.RoleName ?? "").Trim() &&
                               x.UpdatedDate > DateTime.Now.AddSeconds(-30));

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate update request detected. Please wait a moment.";
                return RedirectToAction(nameof(Index));
            }

            var history = await _context.TrxHistoryTalentProgram
                .FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDelete);

            if (history == null)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Data not found.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // --- PROSES UPDATE ---
                history.TalentId = model.TalentId;
                history.ProgramId = model.ProgramId;
                history.ProgramDesc = model.ProgramDesc?.Trim();
                history.ProgramYear = model.ProgramYear;
                history.RoleName = model.RoleName?.Trim();
                history.UpdatedDate = DateTime.Now;
                history.UpdatedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");

                _context.TrxHistoryTalentProgram.Update(history);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Update",
                    "Transaction History Program Talent",
                    $"Updated History Program Talent: {model.Id}",
                    history.UpdatedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"History Program Talent updated successfully!";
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

        #region Export to Excel
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ExportToExcel(string? search, string sort = "latest")
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanExport(user, MenuCode.HISTORY_PROGRAM_TALENT))
            {
                return Json(new { success = false, message = "No access export" });
            }

            // 1) Ambil data lengkap program per talent (tanpa paging)
            string sql = @"
                SELECT 
                    hp.id AS Id,
                    dt.talent_id AS TalentId,
                    dt.talent_full_name AS FullName,
                    e.program_name AS ProgramName,
                    hp.program_desc AS ProgramDesc,
                    hp.program_year AS ProgramYear,
                    hp.role_name AS RoleName,
                    hp.created_date AS CreatedDate
                FROM Trx_HistoryProgram hp 
                LEFT JOIN Trx_DataTalent dt ON dt.talent_id = hp.talent_id
                LEFT JOIN Mst_EventProgram e ON e.program_id = hp.program_id
                WHERE hp.is_delete = 0
                ORDER BY dt.talent_full_name ASC, hp.created_date DESC;
            ";

            var allData = await _context.Set<HistoryProgramTalentListDTO>()
                .FromSqlRaw(sql)
                .ToListAsync();

            // 2) Group by TalentId
            var grouped = allData
                .GroupBy(x => new { x.TalentId, x.FullName })
                .OrderBy(g => g.Key.FullName)
                .ToList();

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("History Program Talent");

            // HEADER
            ws.Cell(1, 1).Value = "No.";
            ws.Cell(1, 2).Value = "Nama Talent";
            ws.Cell(1, 3).Value = "Nama Program";
            ws.Cell(1, 4).Value = "Role";
            ws.Cell(1, 5).Value = "Production Year";

            var header = ws.Range(1, 1, 1, 5);
            header.Style.Font.Bold = true;
            header.Style.Fill.BackgroundColor = XLColor.FromHtml("#333333");
            header.Style.Font.FontColor = XLColor.White;

            // 3) Tulis isi data
            int row = 2;
            int no = 1;

            foreach (var g in grouped)
            {
                int programCount = g.Count(); 

                int startRow = row;
                int endRow = row + programCount - 1;

                bool firstRow = true;

                foreach (var p in g)
                {
                    ws.Cell(row, 3).Value = p.ProgramName;
                    ws.Cell(row, 4).Value = p.RoleName;
                    ws.Cell(row, 5).Value = p.ProgramYear;

                    if (firstRow)
                    {
                        ws.Cell(row, 1).Value = no;
                        ws.Cell(row, 2).Value = g.Key.FullName;

                        // MERGE CELL kolom No dan Nama Talent
                        if (programCount > 1)
                        {
                            ws.Range(startRow, 1, endRow, 1).Merge(); // merge No
                            ws.Range(startRow, 2, endRow, 2).Merge(); // merge Talent Name

                            // tengahin teks
                            ws.Range(startRow, 1, endRow, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            ws.Range(startRow, 1, endRow, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        }

                        firstRow = false;
                    }

                    row++;
                }

                no++;
            }

            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Seek(0, SeekOrigin.Begin);

            string fileName = $"History_Program_Talent_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName
            );
        }

        #endregion

        #region Delete data History Program Talent
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanDelete(user, MenuCode.HISTORY_PROGRAM_TALENT))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to delete data.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                
                var history = await _context.TrxHistoryTalentProgram
                    .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete);

                if (history == null)
                {
                    
                    TempData["SwalType"] = "error";
                    TempData["SwalMessage"] = "Data not found or already deleted.";
                    return RedirectToAction(nameof(Index));
                }

                history.IsDelete = true;
                history.DeletedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");
                history.DeletedDate = DateTime.Now;

                _context.TrxHistoryTalentProgram.Update(history);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Delete",
                    "History Program Talent",
                    $"Deleted Data History Program Talent : {history.Id}",
                    history.DeletedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"Data History Program Talent deleted successfully!";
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
