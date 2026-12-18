using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TalentCasting.Core;
using TalentCasting.Services;
using TalentCasting.Shared.DTOs;
using TalentCasting.Shared.Models;
using TalentCasting.Shared.ViewModels;

namespace TalentCasting.Controllers
{
    [Authorize]
    public class DetailController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ActivityLogService _logService;
        private readonly IWebHostEnvironment _env;
        private readonly FileUploadService _upload;

        private const int PageSize = 10;

        public DetailController(AppDbContext context, ActivityLogService logService,
            IWebHostEnvironment env, FileUploadService upload)
        {
            _context = context;
            _logService = logService;
            _env = env;
            _upload = upload;
        }

        #region Get Data Profile Talent
        private TalentListDTO GetTalentBasic(Guid id)
        {
            string sql = @"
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
                 WHERE t.is_delete = 0 AND t.talent_id = @id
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
                     t.is_delete";

            return _context.Set<TalentListDTO>()
                .FromSqlRaw(sql, new SqlParameter("@id", id))
                .AsEnumerable()
                .FirstOrDefault();
        }

        #endregion

        #region Get Data Gallery
        private List<TalentGalleryDTO> GetTalentGallery(Guid id)
        {
            return _context.TrxTalentMedia
                .Where(g => g.TalentId == id && g.MediaType == "image")
                .Select(g => new TalentGalleryDTO
                {
                    ImageFilePath = g.FilePath
                })
                .ToList();
        }
        #endregion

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

        #region Get Data Experience
        private List<TalentExperienceDTO> GetTalentExperience(Guid id)
        {
            return (from h in _context.TrxHistoryTalentProgram
                    join p in _context.MstProgramAcara on h.ProgramId equals p.ProgramId
                    where h.TalentId == id
                    select new TalentExperienceDTO
                    {
                        ProgramName = p.ProgramName,
                        ProductionYear = p.ProgramYear,
                        RoleName = h.RoleName
                    }).ToList();
        }
        #endregion

        #region Detail Talent
        public IActionResult Detail(Guid id)
        {
            var vm = new TalentViewModels
            {
                Basic = GetTalentBasic(id),
                Galleries = GetTalentGallery(id),
                Links = GetTalentVideo(id),
                Experiences = GetTalentExperience(id)
            };

            if (vm.Basic == null)
                return NotFound();

            return View(vm);
        }
        #endregion

        #region Detail Event Program
        [HttpGet]
        public async Task<IActionResult> DetailProgram(Guid id, int page = 1, string sort = "latest")
        {
            int PageSize = 2;
            int offset = (page - 1) * PageSize;

            string orderBy = sort.ToLower() switch
            {
                "az" => "ORDER BY t.talent_full_name ASC",
                "za" => "ORDER BY t.talent_full_name DESC",
                "oldest" => "ORDER BY t.created_date ASC",
                _ => "ORDER BY t.created_date DESC"
            };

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
                    t.created_date AS CreatedDate
                FROM Trx_HistoryProgram pt
                INNER JOIN Trx_DataTalent t ON t.talent_id = pt.talent_id
                LEFT JOIN Mst_religion r ON r.id = t.religion_id
                LEFT JOIN Mst_gender g ON g.id = t.gender_id
                CROSS APPLY STRING_SPLIT(t.language_id, ';') AS ss
                LEFT JOIN Mst_language l ON l.id = ss.value
                LEFT JOIN Mst_clothes_size cs ON cs.id = t.clothes_id
                LEFT JOIN Mst_Agency a ON a.agency_id = t.agency_id
                WHERE pt.program_id = {{0}}
                    AND t.is_delete = 0
                GROUP BY 
                    t.talent_id, t.talent_full_name, r.religion_name, 
                    g.gender_name, t.pant_size, t.[weight], t.[height],
                    t.age, t.talent_desc, t.facebook_url, t.twitter_url,
                    t.tiktok_url, t.instagram_url, t.youtube_url,
                    t.birth_date, t.image_file_path, a.agency_name,
                    cs.size_name, t.created_date
                {orderBy}
                OFFSET {{1}} ROWS FETCH NEXT {{2}} ROWS ONLY;
            ";

            var list = await _context.Set<TalentListDTO>()
                .FromSqlRaw(sql, id, offset, PageSize)
                .ToListAsync();

            // ======================
            // TOTAL COUNT TALENT BY PROGRAM
            // ======================
            int totalItems = await _context.TrxHistoryTalentProgram
                .Where(x => x.ProgramId == id)
                .Join(_context.TrxTalent, pt => pt.TalentId, t => t.TalentId,
                    (pt, t) => t)
                .Where(t => !t.IsDelete)
                .CountAsync();

            // ======================
            // PAGE RANGE
            // ======================
            int from = totalItems == 0 ? 0 : offset + 1;
            int to = offset + list.Count;

            var programInfo = await _context.MstProgramAcara
                .Where(x => x.ProgramId == id)
            .FirstOrDefaultAsync();

            return View(new ProgramDetailViewModels
            {
                Program = programInfo,
                TalentList = list,
                Page = page,
                PageSize = PageSize,
                TotalItems = totalItems,
                From = from,
                To = to,
                Sort = sort
            });
        }
        #endregion
    }
}
