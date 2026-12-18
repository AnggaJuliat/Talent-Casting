using ClosedXML.Excel;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.RateLimiting;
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

namespace TalentCasting.Controllers
{
    public class TrxBudgetTalentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ActivityLogService _logService;

        private const int PageSize = 10;

        public TrxBudgetTalentController(AppDbContext context, ActivityLogService logService)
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
                            .Where(x => x.ProgramId == id )
                            .Select(x => new { x.ProgramDesc })
                            .FirstOrDefault();

            if (program == null)
            {
                return Json(new { success = false, message = "Program not found" });
            }

            return Json(new { success = true, data = program.ProgramDesc });
        }

        #endregion

        #region List of Data Transaction Budget Talent
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index(int page = 1, string? search = null, string sort = "latest")
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanView(user, MenuCode.DATA_BUDGET_TALENT))
            {
                TempData["WarningMessage"] = "You dont have access to Data Budget Talent Menu.";
                return RedirectToAction("Unauthorized", "Error");
            }

            int offset = (page - 1) * PageSize;

            string orderBy = sort.ToLower() switch
            {
                "az" => "ORDER BY dt.talent_full_name ASC",
                "za" => "ORDER BY dt.talent_full_name DESC",
                "oldest" => "ORDER BY bt.created_date ASC",
                _ => "ORDER BY bt.created_date DESC"
            };

            string sql = @"
                SELECT 
                    bt.budget_id AS BudgetId,
                    dt.talent_full_name AS FullName,
                    bt.talent_id AS TalentId,
                    a.agency_name AS AgencyName,
                    e.program_name AS ProgramName,
                    bt.budget_amount AS BudgetAmount,
                    bt.budget_date AS BudgetDate,
                    bt.created_date AS CreatedDate,
                    bt.program_desc AS ProgramDesc,
                    bt.remarks AS Remarks,
                    bt.is_delete AS IsDelete 
                FROM Trx_BudgetTalent bt 
                LEFT JOIN Mst_Agency a ON a.agency_id = bt.agency_id
                LEFT JOIN Mst_EventProgram e ON e.program_id = bt.program_id
                LEFT JOIN Trx_DataTalent dt ON dt.talent_id = bt.talent_id
                WHERE bt.is_delete = 0
            ";

            List<object> listParams = new();

            if (!string.IsNullOrEmpty(search))
            {
                sql += @"
                AND (
                    dt.talent_full_name LIKE @p0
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

            var list = await _context.Set<BudgetTalentListDTO>()
                .FromSqlRaw(sql, listParams.ToArray())
                .ToListAsync();

            var countQuery =
                  from bt in _context.TrxBudgetTalent
                  join a in _context.MstAgency on bt.AgencyId equals a.AgencyId into ag
                  from agency in ag.DefaultIfEmpty()
                  join e in _context.MstProgramAcara on bt.ProgramId equals e.ProgramId into ep
                  from eventProgram in ep.DefaultIfEmpty()
                  join dt in _context.TrxTalent on bt.TalentId equals dt.TalentId into dt2
                  from talent in dt2.DefaultIfEmpty()
                  where bt.IsDelete == false
                  select new { bt, agency, eventProgram, talent };

            if (!string.IsNullOrEmpty(search))
            {
                countQuery = countQuery.Where(x =>
                    (x.talent.FullName ?? "").Contains(search) ||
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

        #region Create data Transaction Budget Talent
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Create()
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.DATA_BUDGET_TALENT))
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

            ViewBag.Talent = new SelectList(
                await _context.TrxTalent
                    .Where(a => !a.IsDelete && a.TalentId != null)
                    .OrderBy(a => a.FullName)
                    .ToListAsync(),
                "TalentId",
                "FullName"
            );

            ViewBag.Event = new SelectList(
                await _context.MstProgramAcara
                    .Where(a => !a.IsDelete)
                    .OrderBy(a => a.ProgramName)
                    .ToListAsync(),
                "ProgramId",
                "ProgramName"
            );

            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Create(TrxBudgetTalentModels model)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.DATA_BUDGET_TALENT))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to add data.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Agency = new SelectList(await _context.MstAgency.Where(a => !a.IsDelete).OrderBy(a => a.AgencyName).ToListAsync(), "AgencyId", "AgencyName");
            ViewBag.Talent = new SelectList(await _context.TrxTalent.Where(a => !a.IsDelete).OrderBy(a => a.FullName).ToListAsync(), "TalentId", "FullName");
            ViewBag.Event = new SelectList(await _context.MstProgramAcara.Where(a => !a.IsDelete).OrderBy(a => a.ProgramName).ToListAsync(), "ProgramId", "ProgramName");

            if (!ModelState.IsValid)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Invalid input data. Please check again.";
                return View(model);
            }

            var isReplay = await _context.TrxBudgetTalent
                .AnyAsync(x => x.TalentId == model.TalentId &&
                               x.ProgramId == model.ProgramId &&
                               x.BudgetAmount == model.BudgetAmount &&
                               x.CreatedDate > DateTime.Now.AddSeconds(-30) &&
                               !x.IsDelete);

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate budget request detected. Please wait a moment.";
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

                if (model.BudgetAmount < 0)
                {
                    TempData["SwalType"] = "warning";
                    TempData["SwalMessage"] = "Budget amount cannot be negative.";
                    return View(model);
                }

                var newBudget = new TrxBudgetTalentModels
                {
                    BudgetId = Guid.NewGuid(),
                    TalentId = model.TalentId,
                    ProgramId = model.ProgramId,
                    ProgramDesc = (model.ProgramDesc ?? "").Trim(),
                    BudgetAmount = model.BudgetAmount,
                    BudgetDate = model.BudgetDate,
                    Remarks = model.Remarks?.Trim(),
                    AgencyId = model.AgencyId,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    IsDelete = false
                };

                _context.TrxBudgetTalent.Add(newBudget);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync("Create", "Transaction Budget Talent",
                    $"Added new Budget: {model.BudgetAmount} for Talent ID: {model.TalentId}",
                    newBudget.CreatedBy ?? Guid.Empty);

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = "Transaction Budget Talent added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Failed to add Transaction Budget Talent. " + ex.Message;
                return View(model);
            }
        }
        #endregion

        #region Update data Transaction Budget Talent
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Edit(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.DATA_BUDGET_TALENT))
            {
                TempData["WarningMessage"] = "You dont have access to Edit data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            var budget = await _context.TrxBudgetTalent
                .FirstOrDefaultAsync(x => x.BudgetId == id && !x.IsDelete);

            if (budget == null)
                return NotFound();

            ViewBag.Agency = new SelectList(
               await _context.MstAgency
                   .Where(a => !a.IsDelete)
                   .OrderBy(a => a.AgencyName)
                   .ToListAsync(),
               "AgencyId",
               "AgencyName",
               budget.AgencyId
           );

            ViewBag.Talent = new SelectList(
                await _context.TrxTalent
                    .Where(a => !a.IsDelete)
                    .OrderBy(a => a.FullName)
                    .ToListAsync(),
                "TalentId",
                "FullName",
                budget.TalentId
            );

            ViewBag.Event = new SelectList(
                await _context.MstProgramAcara
                    .Where(a => !a.IsDelete)
                    .OrderBy(a => a.ProgramName)
                    .ToListAsync(),
                "ProgramId",
                "ProgramName",
                budget.ProgramId
            );

            return View(budget);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Edit(TrxBudgetTalentModels model)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.DATA_BUDGET_TALENT))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to edit data.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                
                ViewBag.Agency = new SelectList(await _context.MstAgency.Where(a => !a.IsDelete).OrderBy(a => a.AgencyName).ToListAsync(), "AgencyId", "AgencyName");
                ViewBag.Talent = new SelectList(await _context.TrxTalent.Where(a => !a.IsDelete).OrderBy(a => a.FullName).ToListAsync(), "TalentId", "FullName");
                ViewBag.Event = new SelectList(await _context.MstProgramAcara.Where(a => !a.IsDelete).OrderBy(a => a.ProgramName).ToListAsync(), "ProgramId", "ProgramName");

                return View(model);
            }

            var isReplay = await _context.TrxBudgetTalent
                .AnyAsync(x => x.BudgetId == model.BudgetId &&
                               x.TalentId == model.TalentId &&
                               x.ProgramId == model.ProgramId &&
                               x.BudgetAmount == model.BudgetAmount &&
                               x.UpdatedDate > DateTime.Now.AddSeconds(-30));

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate update request detected. Please wait a moment.";
                return RedirectToAction(nameof(Index));
            }

            var budget = await _context.TrxBudgetTalent
                .FirstOrDefaultAsync(x => x.BudgetId == model.BudgetId && !x.IsDelete);

            if (budget == null)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Data not found.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                budget.TalentId = model.TalentId;
                budget.ProgramId = model.ProgramId;
                budget.AgencyId = model.AgencyId;
                budget.ProgramDesc = model.ProgramDesc?.Trim();
                budget.BudgetAmount = model.BudgetAmount;
                budget.BudgetDate = model.BudgetDate;
                budget.Remarks = model.Remarks?.Trim();
                budget.UpdatedDate = DateTime.Now;
                budget.UpdatedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");

                _context.TrxBudgetTalent.Update(budget);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Update",
                    "Transaction Budget Talent",
                    $"Updated Budget Talent ID: {model.BudgetId} for Talent: {model.TalentId}",
                    budget.UpdatedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"Budget Talent updated successfully!";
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

            if (!ActionPermissionHelper.CanExport(user, MenuCode.DATA_BUDGET_TALENT))
            {
                return Json(new { success = false, message = "No access export" });
            }

            var sqlParams = new List<object>();

            string orderBy = sort.ToLower() switch
            {
                "az" => "ORDER BY dt.talent_full_name ASC",
                "za" => "ORDER BY dt.talent_full_name DESC",
                "oldest" => "ORDER BY bt.created_date ASC",
                _ => "ORDER BY bt.created_date DESC"
            };

            string sql;

            if (!string.IsNullOrEmpty(search))
            {
                sql = $@"
                SELECT
                    bt.talent_id AS TalentId,
                    bt.budget_id AS BudgetId,
                    dt.talent_full_name AS FullName,
                    a.agency_name AS AgencyName,
                    e.program_name AS ProgramName,
                    bt.budget_amount AS BudgetAmount,
                    bt.budget_date AS BudgetDate,
                    bt.created_date AS CreatedDate,
                    bt.program_desc AS ProgramDesc,
                    bt.remarks AS Remarks,
                    bt.is_delete AS IsDelete 
                FROM Trx_BudgetTalent bt 
                LEFT JOIN Mst_Agency a ON a.agency_id = bt.agency_id
                LEFT JOIN Mst_EventProgram e ON e.program_id = bt.program_id
                LEFT JOIN Trx_DataTalent dt ON dt.talent_id = bt.talent_id
                WHERE bt.is_delete = 0
                AND (dt.talent_full_name LIKE {{0}}
                     OR a.agency_name LIKE {{0}})
                {orderBy};";

                sqlParams.Add($"%{search}%");
            }
            else
            {
                sql = $@"
                SELECT 
                    bt.talent_id AS TalentId,
                    bt.budget_id AS BudgetId,
                    dt.talent_full_name AS FullName,
                    a.agency_name AS AgencyName,
                    e.program_name AS ProgramName,
                    bt.budget_amount AS BudgetAmount,
                    bt.budget_date AS BudgetDate,
                    bt.created_date AS CreatedDate,
                    bt.program_desc AS ProgramDesc,
                    bt.remarks AS Remarks,
                    bt.is_delete AS IsDelete 
                FROM Trx_BudgetTalent bt 
                LEFT JOIN Mst_Agency a ON a.agency_id = bt.agency_id
                LEFT JOIN Mst_EventProgram e ON e.program_id = bt.program_id
                LEFT JOIN Trx_DataTalent dt ON dt.talent_id = bt.talent_id
                WHERE bt.is_delete = 0
                    {orderBy};";
            }

            var data = await _context.Set<BudgetTalentListDTO>()
                .FromSqlRaw(sql, sqlParams.ToArray())
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Data Budget Talent List");

            ws.Cell(1, 1).Value = "No";
            ws.Cell(1, 2).Value = "Talent Name";
            ws.Cell(1, 3).Value = "Agency Name";
            ws.Cell(1, 4).Value = "Program Name";
            ws.Cell(1, 5).Value = "Program Description";
            ws.Cell(1, 6).Value = "Budget Amount";
            ws.Cell(1, 7).Value = "Budget Date";
            ws.Cell(1, 8).Value = "Remarks";

            var headerRange = ws.Range(1, 1, 1, 8);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#333333");
            headerRange.Style.Font.FontColor = XLColor.White;

            int row = 2, no = 1;
            foreach (var item in data)
            {
                ws.Cell(row, 1).Value = no++;
                ws.Cell(row, 2).Value = item.FullName;
                ws.Cell(row, 3).Value = item.AgencyName;
                ws.Cell(row, 4).Value = item.ProgramDesc;
                ws.Cell(row, 5).Value = item.BudgetAmount.ToIDR();
                ws.Cell(row, 6).Value = item.BudgetDate.ToIDDate();
                ws.Cell(row, 7).Value = item.Remarks;

                row++;
            }

            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Seek(0, SeekOrigin.Begin);

            try
            {
                await _logService.InsertAsync(
                    "Export",
                    "Transaction Budget Talent",
                    $"User exported {data.Count} record(s). Search='{search}'. Sort='{sort}'",
                    Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000")
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine("Log Error: " + ex.Message);
            }

            string fileName = $"Data_Budget_Talent_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName
            );
        }
        #endregion

        #region Delete data Budget Talent
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")] // 1. Tambahkan Rate Limiting untuk mencegah spamming
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanDelete(user, MenuCode.DATA_BUDGET_TALENT))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to delete data.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var budget = await _context.TrxBudgetTalent
                    .FirstOrDefaultAsync(x => x.BudgetId == id && !x.IsDelete);

                if (budget == null)
                {
                    TempData["SwalType"] = "error";
                    TempData["SwalMessage"] = "Data not found or already deleted.";
                    return RedirectToAction(nameof(Index));
                }

                budget.IsDelete = true;
                budget.DeletedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");
                budget.DeletedDate = DateTime.Now;

                _context.TrxBudgetTalent.Update(budget);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Delete",
                    "Budget Talent",
                    $"Deleted Data Budget Talent ID: {budget.BudgetId}",
                    budget.DeletedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"Data budget Talent deleted successfully!";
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
