using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TalentCasting.Core;
using TalentCasting.Services;
using TalentCasting.Shared.DTOs;
using TalentCasting.Shared.Models;
using TalentCasting.Shared.ViewModels;

namespace TalentCasting.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ActivityLogService _logService;
        private readonly IWebHostEnvironment _env;
        private readonly FileUploadService _upload;

        private const int PageSize = 9;

        public HomeController(AppDbContext context, ActivityLogService logService,
            IWebHostEnvironment env, FileUploadService upload)
        {
            _context = context;
            _logService = logService;
            _env = env;
            _upload = upload;
        }

        #region Load Dropdowns
        private async Task LoadDropdowns()
        {
            ViewBag.Gender = new SelectList(await _context.MstGender.ToListAsync(), "GenderId", "Gender");
            ViewBag.Religion = new SelectList(await _context.MstReligion.ToListAsync(), "ReligionId", "Religion");
            ViewBag.Language = new SelectList(await _context.MstLanguage.ToListAsync(), "LanguageId", "Language");
            ViewBag.AgeCategory = new SelectList(
                await _context.MstAgeCategory.Where(a => !a.IsDelete).ToListAsync(), 
                "AgeId", "Description"
            );
            ViewBag.Agency = new SelectList(
                await _context.MstAgency.Where(a => !a.IsDelete)
                .OrderBy(a => a.AgencyName)
                .ToListAsync(),
                "AgencyId",
                "AgencyName"
            );
            ViewBag.Clothes = new SelectList(await _context.MstClothesSize.ToListAsync(), "ClothesId", "Clothes");

        }
        #endregion

        private List<MasterEventProgramModels> GetProgram()
        {
            return _context.MstProgramAcara
                .Where(g => g.IsDelete == false)
                .Select(g => new MasterEventProgramModels
                {
                    ProgramId = g.ProgramId,
                    ImageFilePath = g.ImageFilePath,
                    ProgramName = g.ProgramName,
                    ProgramYear = g.ProgramYear
                })
                .ToList();
        }

        #region List data Talent
        [HttpGet]
        public async Task<IActionResult> Home(TalentQueryRequest req, string? search = null, string sort = "latest")
        {
            await LoadDropdowns();

            // Sync fallback params (search & sort query strings)
            if (!string.IsNullOrWhiteSpace(search) && string.IsNullOrWhiteSpace(req.SearchName))
            {
                req.SearchName = search;
            }
            if (!string.IsNullOrWhiteSpace(sort) && (string.IsNullOrWhiteSpace(req.SortBy) || req.SortBy == "latest"))
            {
                req.SortBy = sort;
            }

            int page = req.Page;
            int pageSize = req.PageSize;
            int offset = (page - 1) * pageSize;

            // Build dynamic WHERE & ORDER BY
            string where = SqlFilterBuilder.BuildWhere(req);
            string orderBy = SqlFilterBuilder.BuildOrderBy(req.SortBy);

            // FULL SQL Query (JOIN tetap sama)
            string sql = $@"
                 SELECT 
                    t.talent_id AS TalentId,
                    t.talent_full_name AS FullName,
                    r.religion_name AS ReligionName,
                    g.gender_name AS GenderName,
                    t.pant_size AS Pant,
                    t.[weight] AS [Weight],
                    t.[height] AS [Height],
                    t.age AS Age,
                    STRING_AGG(l.language_name, ', ') AS LanguageName,
                    t.talent_desc AS [Desc],
                    t.facebook_url AS FacebookUrl,
                    t.twitter_url AS TwitterUrl,
                    t.tiktok_url AS TiktokUrl,
                    t.instagram_url AS InstagramUrl,
                    t.youtube_url AS YoutubeUrl,
                    t.birth_date AS BirthDate,
                    t.image_file_path AS ImageFilePath,
                    a.agency_name AS AgencyName,
                    cs.size_name AS ClothesSize,
                    t.created_date AS CreatedDate,
                    t.is_delete AS IsDelete
                FROM Trx_DataTalent t
                LEFT JOIN Mst_religion r ON r.id = t.religion_id
                LEFT JOIN Mst_gender g ON g.id = t.gender_id
                CROSS APPLY STRING_SPLIT(t.language_id, ';') AS ss
                LEFT JOIN Mst_language l ON l.id = ss.value
                LEFT JOIN Mst_clothes_size cs ON cs.id = t.clothes_id
                LEFT JOIN Mst_Agency a ON a.agency_id = t.agency_id
                {where}
                GROUP BY 
                    t.talent_id, 
                    t.talent_full_name, 
                    t.image_file_path,       
                    r.religion_name, 
                    g.gender_name,
                    t.pant_size, t.[weight], t.[height], 
                    t.age, t.talent_desc,
                    t.facebook_url, 
                    t.twitter_url, 
                    t.tiktok_url, 
                    t.instagram_url,
                    t.youtube_url, 
                    t.birth_date, 
                    a.agency_name, 
                    cs.size_name,
                    t.created_date, 
                    t.is_delete
                
                {orderBy}
                OFFSET {offset} ROWS FETCH NEXT {pageSize} ROWS ONLY;
            ";

            // EXECUTE QUERY
            var list = await _context.Set<TalentListDTO>().FromSqlRaw(sql).ToListAsync();

            // TOTAL DATA dengan filter yang sama
            string countSql = $"SELECT COUNT(1) AS [Value] FROM Trx_DataTalent t {where}";
            int totalItems = await _context.Database.SqlQueryRaw<int>(countSql).FirstAsync();

            // PASS DATA KE VIEW
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;

            ViewBag.TotalItems = totalItems;
            ViewBag.From = totalItems == 0 ? 0 : offset + 1;
            ViewBag.To = Math.Min(offset + list.Count, totalItems);

            var pagination = PaginationBuilder.Build(
                 totalItems: totalItems,
                 currentPage: page,
                 pageSize: PageSize
             );

            ViewBag.Search = req.SearchName;
            ViewBag.SearchName = req.SearchName;
            ViewBag.Sort = req.SortBy ?? "latest";

            ViewBag.Pagination = pagination;

            ViewBag.GenderId = req.GenderId;
            ViewBag.ReligionId = req.ReligionId;
            ViewBag.AgeCategoryId = req.AgeCategoryId;
            ViewBag.MinHeight = req.MinHeight;
            ViewBag.MaxHeight = req.MaxHeight;
            ViewBag.MinWeight = req.MinWeight;
            ViewBag.MaxWeight = req.MaxWeight;
            ViewBag.ClothesId = req.ClothesId;
            ViewBag.PantSize = req.PantSize;
            ViewBag.AgencyId = req.AgencyId;
            ViewBag.LanguageId = req.LanguageId;

            return View(new HomeViewModels
            {
                TalentList = list,
                ProgramList = GetProgram()
            });
        }
        #endregion

    }
}
