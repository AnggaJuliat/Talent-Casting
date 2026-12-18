using ClosedXML.Excel;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Razor.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.ComponentModel.Design;
using System.Net.NetworkInformation;
using System.Security.Claims;
using TalentCasting.Core;
using TalentCasting.Filters;
using TalentCasting.Helpers;
using TalentCasting.Services;
using TalentCasting.Shared;
using TalentCasting.Shared.Models;

namespace TalentCasting.Controllers
{
    public class MasterAgencyController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ActivityLogService _logService;
        private readonly ILogger<MasterAgencyController> _logger;

        private const int PageSize = 10;

        public MasterAgencyController(AppDbContext context, ActivityLogService logService, ILogger<MasterAgencyController> logger)
        {
            _context = context;
            _logService = logService;
            _logger = logger;
        }

        #region List of Data Agency
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index(int page = 1, string? search = null, string sort = "latest")
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanView(user, MenuCode.MASTER_AGENCY))
            {
                TempData["WarningMessage"] = "You dont have access to Master Agency Menu.";
                return RedirectToAction("Unauthorized", "Error");
            }

            int offset = (page - 1) * PageSize;

            string orderBy = sort.ToLower() switch
            {
                "az" => "ORDER BY agency_name ASC",
                "za" => "ORDER BY agency_name DESC",
                "oldest" => "ORDER BY created_date ASC",
                _ => "ORDER BY created_date DESC"
            };

            string sql;
            List<object> sqlParams = new();

            if (!string.IsNullOrEmpty(search))
            {
                sql = $@"
                SELECT *
                FROM Mst_Agency
                WHERE is_delete = 0
                AND (agency_telp LIKE {{0}} OR agency_name LIKE {{0}} OR agency_address LIKE {{0}})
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
                        FROM Mst_Agency
                        WHERE is_delete = 0
                        {orderBy}
                        OFFSET {{0}} ROWS FETCH NEXT {{1}} ROWS ONLY;";
                    sqlParams.Add(offset);
                    sqlParams.Add(PageSize);
                }

            var list = await _context.MstAgency
                .FromSqlRaw(sql, sqlParams.ToArray())
                .ToListAsync();

            int totalCount = await _context.MstAgency
            .Where(x =>
                !x.IsDelete &&
                (string.IsNullOrEmpty(search) 
                || (x.AgencyName ?? "").Contains(search) 
                || (x.AgencyAddress ?? "").Contains(search)
                || (x.AgencyTelp ?? "").Contains(search)))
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

        #region View Create data Master Agency
        [HttpGet]
        [Authorize]
        public IActionResult Create()
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.MASTER_AGENCY))
            {
                TempData["WarningMessage"] = "You dont have access to Add data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            return View();
        }
        #endregion

        #region POST Create data Master Agency
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Create(MasterAgencyModels model)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.MASTER_AGENCY))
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

            var agencyName = (model.AgencyName ?? "").Trim();

            var isReplay = await _context.MstAgency
                .AnyAsync(x => x.AgencyName.ToLower() == agencyName.ToLower() &&
                               x.CreatedDate > DateTime.Now.AddSeconds(-30) &&
                               !x.IsDelete);

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate request detected. Please wait a moment.";
                return View(model);
            }

            bool exists = await _context.MstAgency
                .AnyAsync(x => x.AgencyName.ToLower() == agencyName.ToLower() && !x.IsDelete);

            if (exists)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Agency name already exists.";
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

                var newAgency = new MasterAgencyModels
                {
                    AgencyId = Guid.NewGuid(),
                    AgencyName = agencyName,
                    AgencyAddress = model.AgencyAddress?.Trim() ?? string.Empty,
                    AgencyTelp = model.AgencyTelp?.Trim() ?? string.Empty,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    IsDelete = false
                };

                _context.MstAgency.Add(newAgency);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync("Create", "Master Agency",
                    $"Added new Agency : {model.AgencyName}", newAgency.CreatedBy ?? Guid.Empty);

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = "Agency added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Failed to add Agency. " + ex.Message;
                return View(model);
            }
        }
        #endregion

        #region View Update data Master Agency
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Edit(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.MASTER_AGENCY))
            {
                TempData["WarningMessage"] = "You dont have access to Edit data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            var agency = await _context.MstAgency
                .FirstOrDefaultAsync(x => x.AgencyId == id && !x.IsDelete);

            if (agency == null)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Data not found.";
                TempData.Keep();
                return RedirectToAction(nameof(Index));
            }

            return View(agency);
        }
        #endregion

        #region POST Update data Master Agency
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Edit(MasterAgencyModels model)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.MASTER_AGENCY))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to edit data.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
                return View(model);

            var agencyName = (model.AgencyName ?? "").Trim();

            var isReplay = await _context.MstAgency
                .AnyAsync(x => x.AgencyId == model.AgencyId &&
                               x.AgencyName.ToLower() == agencyName.ToLower() &&
                               (x.AgencyAddress ?? "").ToLower() == (model.AgencyAddress ?? "").ToLower().Trim() &&
                               (x.AgencyTelp ?? "").ToLower() == (model.AgencyTelp ?? "").ToLower().Trim() &&
                               x.UpdatedDate > DateTime.Now.AddSeconds(-30));

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate update request detected. Please wait a moment.";
                return View(model);
            }

            var agency = await _context.MstAgency
                .FirstOrDefaultAsync(x => x.AgencyId == model.AgencyId && !x.IsDelete);

            if (agency == null)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Data not found.";
                TempData.Keep();
                return RedirectToAction(nameof(Index));
            }

            try
            {
                agency.AgencyName = agencyName;
                agency.AgencyAddress = model.AgencyAddress?.Trim() ?? string.Empty;
                agency.AgencyTelp = model.AgencyTelp?.Trim() ?? string.Empty;
                agency.UpdatedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");
                agency.UpdatedDate = DateTime.Now;

                _context.MstAgency.Update(agency);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Update",
                    "Master Agency",
                    $"Updated Agency : {agency.AgencyName}",
                    agency.UpdatedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"Agency '{agency.AgencyName}' updated successfully!";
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

        #region Delete data Master Agency
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        [Authorize]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanDelete(user, MenuCode.MASTER_AGENCY))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to delete data.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                
                var agency = await _context.MstAgency
                    .FirstOrDefaultAsync(x => x.AgencyId == id && !x.IsDelete);

                if (agency == null)
                {
                    TempData["SwalType"] = "error";
                    TempData["SwalMessage"] = "Data not found or already deleted.";
                    return RedirectToAction(nameof(Index));
                }

                agency.IsDelete = true;
                agency.DeletedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");
                agency.DeletedDate = DateTime.Now;

                _context.MstAgency.Update(agency);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Delete",
                    "Master Agency",
                    $"Deleted Agency : {agency.AgencyName}",
                    agency.DeletedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"Agency '{agency.AgencyName}' deleted successfully!";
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

            if (!ActionPermissionHelper.CanExport(user, MenuCode.MASTER_AGENCY))
            {
                return Json(new { success = false, message = "No access export" });
            }

            var sqlParams = new List<object>();
            string sql = $@"
            SELECT *
            FROM Mst_Agency
            WHERE is_delete = 0
            {(string.IsNullOrEmpty(search) ? "" : "AND (agency_name LIKE {0} OR agency_address LIKE {0})")}
            ORDER BY created_date DESC";

            if (!string.IsNullOrEmpty(search))
                sqlParams.Add($"%{search}%");

            var data = await _context.MstAgency
                .FromSqlRaw(sql, sqlParams.ToArray())
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Agency List");

            // Header
            ws.Cell(1, 1).Value = "No";
            ws.Cell(1, 2).Value = "Agency Name";
            ws.Cell(1, 3).Value = "Address";
            ws.Cell(1, 4).Value = "Telp.";


            var headerRange = ws.Range(1, 1, 1, 4);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#333333");
            headerRange.Style.Font.FontColor = XLColor.White;

            // Data
            int row = 2, no = 1;
            foreach (var item in data)
            {
                ws.Cell(row, 1).Value = no++;
                ws.Cell(row, 2).Value = item.AgencyName;
                ws.Cell(row, 3).Value = item.AgencyAddress;
                ws.Cell(row, 4).Value = item.AgencyTelp;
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
                    "Master Agency",
                    $"User exported {data.Count} record(s) from Agency list{(string.IsNullOrEmpty(search) ? "" : $" with search '{search}'")}.",
                    Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000")
                );
            }
            catch (Exception logEx)
            {
                Console.WriteLine($"Error writing log: {logEx.Message}");
            }

            string fileName = $"Master_Agency_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
        #endregion

    }
}