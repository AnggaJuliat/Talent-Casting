using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TalentCasting.Core;
using TalentCasting.Services;
using System.IO.Compression;
using TalentCasting.Extention;
using TalentCasting.Shared;
using TalentCasting.Shared.Models;
using ClosedXML.Excel;
using TalentCasting.Shared.DTOs;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using TalentCasting.Helpers;
using System.Security.Claims;

namespace TalentCasting.Controllers
{
    public class TrxArchiveController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ActivityLogService _logService;
        private readonly ILogger<MasterAgencyController> _logger;
        private readonly IWebHostEnvironment _env;

        private const int PageSize = 10;

        public TrxArchiveController(AppDbContext context, ActivityLogService logService, IWebHostEnvironment env,
            ILogger<MasterAgencyController> logger)
        {
            _context = context;
            _logService = logService;
            _env = env;
            _logger = logger;
        }

        #region Get Data Link Video
        private List<TalentVideoDTO> GetTalentVideo(Guid id)
        {
            return _context.TrxTalentMedia
                .Where(g => g.TalentId == id && g.MediaType == "link")
                .Select(g => new TalentVideoDTO
                {
                    Link = g.VideoUrl
                })
                .ToList();
        }
        #endregion

        #region List of Data Poster

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ArchivePoster(int page = 1, string? search = null, string sort = "latest")
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanView(user, MenuCode.POSTER_ARCHIVE))
            {
                TempData["WarningMessage"] = "You dont have access to Poster Archive Menu.";
                return RedirectToAction("Unauthorized", "Error");
            }

            int offset = (page - 1) * PageSize;

            string orderBy = sort.ToLower() switch
            {
                "az" => "ORDER BY image_file_name ASC",
                "za" => "ORDER BY image_file_name DESC",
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
                AND (image_file_name LIKE {{0}} OR program_name LIKE {{0}})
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
                        FROM Mst_EventProgram
                        WHERE is_delete = 0
                        {orderBy}
                        OFFSET {{0}} ROWS FETCH NEXT {{1}} ROWS ONLY;";
                sqlParams.Add(offset);
                sqlParams.Add(PageSize);
            }

            var list = await _context.MstProgramAcara
                .FromSqlRaw(sql, sqlParams.ToArray())
                .ToListAsync();

            int totalCount = await _context.MstProgramAcara
            .Where(x =>
                !x.IsDelete &&
                (string.IsNullOrEmpty(search)
                || (x.ImageFileName ?? "").Contains(search)
                || (x.ProgramName ?? "").Contains(search)))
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

        #region List of Data Archive Photo/Gallery
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ArchivePhoto(int page = 1, string? search = null, string sort = "latest")
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanView(user, MenuCode.PHOTO_ARCHIVE))
            {
                TempData["WarningMessage"] = "You dont have access to Photo Archive Menu.";
                return RedirectToAction("Unauthorized", "Error");
            }

            int offset = (page - 1) * PageSize;

            string orderBy = sort.ToLower() switch
            {
                "az" => "ORDER BY talent_full_name ASC",
                "za" => "ORDER BY talent_full_name DESC",
                "oldest" => "ORDER BY created_date ASC",
                _ => "ORDER BY created_date DESC"
            };

            string sql;
            List<object> sqlParams = new();

            if (!string.IsNullOrEmpty(search))
            {
                sql = $@"
                SELECT *
                FROM Trx_DataTalent
                WHERE is_delete = 0
                AND (talent_full_name LIKE {{0}})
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
                        FROM Trx_DataTalent
                        WHERE is_delete = 0
                        {orderBy}
                        OFFSET {{0}} ROWS FETCH NEXT {{1}} ROWS ONLY;";
                sqlParams.Add(offset);
                sqlParams.Add(PageSize);
            }

            var list = await _context.TrxTalent
                .FromSqlRaw(sql, sqlParams.ToArray())
                .ToListAsync();

            int totalCount = await _context.TrxTalent
            .Where(x =>
                !x.IsDelete &&
                (string.IsNullOrEmpty(search)
                || (x.FullName ?? "").Contains(search)))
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

        #region List of Data Archive Video

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ArchiveVideo(int page = 1, string? search = null, string sort = "latest")
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanView(user, MenuCode.VIDEO_ARCHIVE))
            {
                TempData["WarningMessage"] = "You dont have access to Video Archive Menu.";
                return RedirectToAction("Unauthorized", "Error");
            }

            int offset = (page - 1) * PageSize;

            string orderBy = sort.ToLower() switch
            {
                "az" => "ORDER BY talent_full_name ASC",
                "za" => "ORDER BY talent_full_name DESC",
                "oldest" => "ORDER BY created_date ASC",
                _ => "ORDER BY created_date DESC"
            };

            string sql;
            List<object> sqlParams = new();

            if (!string.IsNullOrEmpty(search))
            {
                sql = $@"
                SELECT *
                FROM Trx_DataTalent
                WHERE is_delete = 0
                AND (talent_full_name LIKE {{0}})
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
                        FROM Trx_DataTalent
                        WHERE is_delete = 0
                        {orderBy}
                        OFFSET {{0}} ROWS FETCH NEXT {{1}} ROWS ONLY;";
                sqlParams.Add(offset);
                sqlParams.Add(PageSize);
            }

            var list = await _context.TrxTalent
                .FromSqlRaw(sql, sqlParams.ToArray())
                .ToListAsync();

            int totalCount = await _context.TrxTalent
            .Where(x =>
                !x.IsDelete &&
                (string.IsNullOrEmpty(search)
                || (x.FullName ?? "").Contains(search)))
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

        #region Download data Gallery Photo
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> DownloadGalleryPhoto(List<Guid> ids)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanExport(user, MenuCode.PHOTO_ARCHIVE))
            {
                return Json(new { success = false, message = "No access export" });
            }

            if (ids == null || ids.Count == 0)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Please select at least one file to download.";
                return RedirectToAction("ArchivePhoto");
            }

            // Ambil limit dari config
            int maxAllowed = _context.ConfigCount
                                .Where(x => x.UploadType == "Gallery")
                                .Select(x => x.Count ?? 0)
                                .FirstOrDefault();

            if (maxAllowed <= 0)
                maxAllowed = 10;

            // Validate jumlah file
            if (ids.Count > maxAllowed)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = $"The maximum number of files allowed to download is {maxAllowed}.";
                return RedirectToAction("ArchivePhoto");
            }

            // Ambil semua talent yang sesuai
            var talents = _context.TrxTalent
                .Where(t => ids.Contains(t.TalentId))
                .ToList();

            // Ambil gallery untuk semua talent
            var galleries = _context.TrxTalentMedia
                .Where(g => ids.Contains(g.TalentId ?? Guid.Empty) && g.MediaType == "image")
                .ToList();

            if (!talents.Any() && !galleries.Any())
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "No photos found.";
                return RedirectToAction("ArchivePhoto");
            }

            // hitung talent unik (bukan per video)
            var distinctTalentCount = talents
                .Select(d => d.TalentId)
                .Distinct()
                .Count();

            // 🔥 LOGGING sebelum generate file
            await _logService.InsertAsync(
                "Download",
                "Talent Photo Archive",
                $"Downloaded {talents.Count} gallery photo from {distinctTalentCount} talent(s)",
                Guid.Empty
            );

            using (var memoryStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var talent in talents)
                    {
                        string talentName = talent?.FullName?.Replace(" ", "_") ?? "Unknown";

                        // === PROFILE PHOTO ===
                        string profilePathFromDb = talent?.ImageFilePath ?? "";
                        string cleanProfilePath = profilePathFromDb.TrimStart('~', '/', '\\');
                        string profileFullPath = Path.Combine(
                            _env.ContentRootPath,
                            cleanProfilePath
                        );
                        string fileNameOnly = Path.GetFileName(profilePathFromDb);

                        if (System.IO.File.Exists(profileFullPath))
                        {
                            archive.CreateEntryFromFile(
                                profileFullPath,
                                Path.Combine(talentName, "Profile", fileNameOnly)
                            );
                        }

                        // === GALLERY PHOTO ===
                        var talentGallery = galleries.Where(g => g.TalentId == talent.TalentId).ToList();

                        foreach (var g in talentGallery)
                        {
                            string galleryPathFromDb = g.FilePath ?? "";
                            string cleanGalleryPath = galleryPathFromDb.TrimStart('~', '/', '\\');

                            // Build full path relative to ContentRootPath
                            string galleryFullPath = Path.Combine(
                                _env.ContentRootPath,
                                cleanGalleryPath
                            );

                            // Extract filename only
                            string galleryFileName = Path.GetFileName(galleryPathFromDb);

                            if (System.IO.File.Exists(galleryFullPath))
                            {
                                archive.CreateEntryFromFile(
                                    galleryFullPath,
                                    Path.Combine(talentName, "Gallery", galleryFileName)
                                );
                            }
                        }
                    }
                }

                return File(memoryStream.ToArray(),
                    "application/zip",
                    $"Talent_Photos_{DateTime.Now:yyyyMMddHHmm}.zip");
            }
        }
        #endregion

        #region Download data Video Talent
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> DownloadVideoLinks(List<Guid> ids)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanExport(user, MenuCode.VIDEO_ARCHIVE))
            {
                return Json(new { success = false, message = "No access export" });
            }

            if (ids == null || ids.Count == 0)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Please select at least one talent to download their videos.";
                return RedirectToAction("ArchiveVideo");
            }

            var data = (from m in _context.TrxTalentMedia
                        join t in _context.TrxTalent on m.TalentId equals t.TalentId
                        where m.TalentId.HasValue
                              && ids.Contains(m.TalentId.Value)
                              && m.MediaType == "link"          
                        select new
                        {
                            TalentId = t.TalentId,
                            TalentName = t.FullName,          
                            YouTubeLink = m.VideoUrl
                        })
                       .ToList();

            if (!data.Any())
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "No videos found for the selected talents.";
                return RedirectToAction("ArchiveVideo");
            }

            // hitung talent unik (bukan per video)
            var distinctTalentCount = data
                .Select(d => d.TalentId)
                .Distinct()
                .Count();

            // 🔥 LOGGING sebelum generate file
            await _logService.InsertAsync(
                "Download",
                "Talent Video Archive",
                $"Downloaded {data.Count} video link(s) from {distinctTalentCount} talent(s)",
                Guid.Empty
            );

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("VideoLinks");

                // Header
                ws.Cell(1, 1).Value = "Talent Name";
                ws.Cell(1, 2).Value = "Youtube Link";

                ws.Range("A1:B1").Style.Font.Bold = true;
                ws.Range("A1:B1").Style.Fill.BackgroundColor = XLColor.LightGray;

                // Data
                int row = 2;
                foreach (var item in data)
                {
                    ws.Cell(row, 1).Value = item.TalentName;

                    ws.Cell(row, 2).Value = item.YouTubeLink;
                    ws.Cell(row, 2).SetHyperlink(new XLHyperlink(item.YouTubeLink));
                    ws.Cell(row, 2).Style.Font.FontColor = XLColor.Blue;
                    ws.Cell(row, 2).Style.Font.Underline = XLFontUnderlineValues.Single;

                    row++;
                }

                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "Talent_Video_Links.xlsx"
                    );
                }
            }
        }
        #endregion

        #region Download data Poster Event Program
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> DownloadPoster(List<Guid> ids)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanExport(user, MenuCode.POSTER_ARCHIVE))
            {
                return Json(new { success = false, message = "No access export" });
            }

            if (ids == null || ids.Count == 0)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Please select at least one file to download.";
                return RedirectToAction("ArchivePoster");
            }

            int maxAllowed = _context.ConfigCount
                                .Where(x => x.UploadType == "Poster")
                                .Select(x => x.Count ?? 0)
                                .FirstOrDefault();

            if (maxAllowed <= 0)
                maxAllowed = 10;

            if (ids.Count > maxAllowed)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = $"The maximum number of files allowed to download is {maxAllowed}.";
                return RedirectToAction("ArchivePoster");
            }

            var posters = _context.MstProgramAcara
                .Where(x => x.ProgramId != null && ids.Contains(x.ProgramId.Value))
                .ToList();

            if (!posters.Any())
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "No poster files found.";
                return RedirectToAction("ArchivePoster");
            }

            // Logging sebelum return
            await _logService.InsertAsync("Download", "Poster Archive",
                   $"Download {posters.Count} poster files", Guid.Empty);

            using (var memoryStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var p in posters)
                    {
                        string fullPath = "";
                        if (!string.IsNullOrEmpty(p.ImageFilePath))
                        {
                            string cleanPath = p.ImageFilePath.TrimStart('~', '/', '\\');
                            fullPath = Path.Combine(_env.ContentRootPath, cleanPath);
                        }

                        if (string.IsNullOrEmpty(fullPath) || !System.IO.File.Exists(fullPath))
                        {
                            if (!string.IsNullOrEmpty(p.ImageFileName))
                            {
                                fullPath = Path.Combine(_env.ContentRootPath, "Assets", "Uploads", "EventProgram", p.ImageFileName);
                            }
                        }

                        string zipFileName = !string.IsNullOrEmpty(p.ImageFileName)
                            ? p.ImageFileName
                            : Path.GetFileName(p.ImageFilePath ?? "poster.png");

                        if (System.IO.File.Exists(fullPath))
                        {
                            archive.CreateEntryFromFile(fullPath, zipFileName);
                        }
                    }
                }

                return File(memoryStream.ToArray(),
                    "application/zip",
                    "Poster_Files.zip");
            }
        }
        #endregion
    }
}
