using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TalentCasting.Core;
using TalentCasting.Filters;
using TalentCasting.Helpers;
using TalentCasting.Services;
using TalentCasting.Shared.DTOs;
using TalentCasting.Shared.Models;

namespace TalentCasting.Controllers
{
    public class TrxDataTalentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ActivityLogService _logService;
        private readonly IWebHostEnvironment _env;
        private readonly FileUploadService _upload;

        private const int PageSize = 10;

        public TrxDataTalentController(AppDbContext context, ActivityLogService logService,
            IWebHostEnvironment env, FileUploadService upload)
        {
            _context = context;
            _logService = logService;
            _env = env;
            _upload = upload;
        }

        #region Get Manager by Agency
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public JsonResult GetManager(Guid? id)
        {
            var managers = _context.MstManagerTalent
                                .Where(x => x.AgencyId == id)
                                .Select(x => new
                                {
                                    value = x.ManagerId,     
                                    text = x.ManagerName     
                                })
                                .ToList();

            if (!managers.Any())
            {
                return Json(new { success = false, message = "Managers not found" });
            }

            return Json(new { success = true, data = managers });
        }
        #endregion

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

        #region List data Talent
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index(TalentQueryRequest req, string? search = null, string sort = "latest")
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanView(user, MenuCode.DATA_TALENT))
            {
                TempData["WarningMessage"] = "You dont have access to Data Talent Menu.";
                return RedirectToAction("Unauthorized", "Error");
            }

            await LoadDropdowns();

            // Sync fallback params (search & sort query strings from legacy URLs)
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

            var pagination = PaginationBuilder.Build(
                 totalItems: totalItems,
                 currentPage: page,
                 pageSize: PageSize
             );

            ViewBag.Page = page;
            ViewBag.PageSize = PageSize;
            ViewBag.TotalItems = totalItems;
            ViewBag.From = totalItems == 0 ? 0 : offset + 1;
            ViewBag.To = Math.Min(offset + list.Count, totalItems);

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

            return View(list);
        }
        #endregion

        #region Create Data Talent
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Create()
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.DATA_TALENT))
            {
                TempData["WarningMessage"] = "You dont have access to Add data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            await LoadDropdowns();

            var helper = new FileUploadHelper(_context);

            var config = helper.GetConfig("Photo/Picture");
            var configCountPhoto = helper.GetCount("Galery Photo");
            var configCountVideo = helper.GetCount("Link Video");

            ViewBag.MaxSize = config?.FileSize ?? 0;
            ViewBag.CountPhoto = configCountPhoto?.Count ?? 0;
            ViewBag.CountVideo = configCountVideo?.Count ?? 0;

            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Create(TrxDataTalentModels model, IFormFile? file)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.DATA_TALENT))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to add data.";
                return RedirectToAction(nameof(Index));
            }

            await LoadDropdowns();

            if (!ModelState.IsValid)
            {
                var errorUtama = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault();

                TempData["SwalType"] = "error";

                TempData["SwalMessage"] = !string.IsNullOrEmpty(errorUtama)
                    ? errorUtama
                    : "Invalid input data. Please check again.";

                return View(model);
            }

            var fullNameClean = (model.FullName ?? "").Trim();

            var isReplay = await _context.TrxTalent
                .AnyAsync(x => x.FullName.ToLower() == fullNameClean.ToLower() &&
                               x.BirthDate == model.BirthDate &&
                               x.CreatedDate > DateTime.Now.AddSeconds(-30) &&
                               !x.IsDelete);

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate request detected. Please wait a moment.";
                return View(model);
            }

            try
            {
                var username = User.Identity?.Name ?? "System";
                var today = DateTime.Today;

                Guid? userId = await _context.MstUser
                    .Where(u => u.UserName == username)
                    .Select(u => (Guid?)u.UserId)
                    .FirstOrDefaultAsync();

                if (userId == null)
                    userId = Guid.Parse("00000000-0000-0000-0000-000000000000");

                if (model.BirthDate == null)
                {
                    ModelState.AddModelError("BirthDate", "Birth date is required.");
                    return View(model);
                }

                var age = today.Year - model.BirthDate.Value.Year;
                if (model.BirthDate.Value.Date > today.AddYears(-age)) age--;
                var category = await _context.MstAgeCategory.FirstOrDefaultAsync(c => age >= c.AgeMin && age <= c.AgeMax);

                var joinedLanguage = model.LanguageId != null ? string.Join(";", model.LanguageId) : "";

                // ============================
                // 1. CREATE TALENT DATA
                // ============================
                var newTalent = new TrxDataTalentModels
                {
                    TalentId = Guid.NewGuid(),
                    AgencyId = model.AgencyId,
                    ManagerId = model.ManagerId,
                    GenderId = model.GenderId,
                    ReligionId = model.ReligionId,
                    BirthDate = model.BirthDate,
                    Age = age,
                    AgeCategory = category?.AgeId,
                    Height = model.Height,
                    Weight = model.Weight,
                    Pant = model.Pant,
                    ClothesId = model.ClothesId,
                    Desc = model.Desc,
                    FullName = fullNameClean,
                    LanguageIdDb = joinedLanguage,
                    FacebookUrl = model.FacebookUrl,
                    TwitterUrl = model.TwitterUrl,
                    TiktokUrl = model.TiktokUrl,
                    InstagramUrl = model.InstagramUrl,
                    YoutubeUrl = model.YoutubeUrl,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    IsDelete = false
                };

                // ============================
                // 2. UPLOAD PROFILE PHOTO (Secure Service)
                // ============================
                if (file != null && file.Length > 0)
                {
                    var uploadFolder = System.IO.Path.Combine(_env.ContentRootPath, "Assets", "Uploads", "PhotoProfile");
                    // Magic Bytes & Randomize Name Check
                    var result = await _upload.ValidateAndSaveFileAsync(file, uploadFolder);

                    if (!result.Success)
                    {
                        TempData["SwalType"] = "error";
                        TempData["SwalMessage"] = result.Message;
                        return View(model);
                    }

                    newTalent.ImageFileName = result.FileName;
                    newTalent.ImageFilePath = $"/Assets/Uploads/PhotoProfile/{result.FileName}";
                    newTalent.ImageFileSizeKb = file.Length;
                    newTalent.ImageFileExt = System.IO.Path.GetExtension(file.FileName)?.Replace(".", "").ToLower();
                }

                _context.TrxTalent.Add(newTalent);
                // Kita save dulu agar TalentId valid untuk media selanjutnya
                await _context.SaveChangesAsync();

                // ============================
                // 3. SAVE VIDEO LINKS
                // ============================
                if (model.VideoLinks != null)
                {
                    foreach (var link in model.VideoLinks.Where(l => !string.IsNullOrWhiteSpace(l)))
                    {
                        _context.TrxTalentMedia.Add(new TrxTalentMediaModels
                        {
                            MediaId = Guid.NewGuid(),
                            TalentId = newTalent.TalentId,
                            MediaType = "link",
                            VideoUrl = link.Trim(),
                            UploadedAt = DateTime.Now,
                            IsActive = true
                        });
                    }
                }

                // ============================
                // 4. UPLOAD GALLERY FILES (Secure Loop)
                // ============================
                if (model.GalleryFiles != null && model.GalleryFiles.Count > 0)
                {
                    var galleryFolder = System.IO.Path.Combine(
                        _env.ContentRootPath,
                        "Assets",
                        "Uploads",
                        "Gallery",
                        newTalent.TalentId.ToString() 
                      );
                    if (!Directory.Exists(galleryFolder)) Directory.CreateDirectory(galleryFolder);

                    foreach (var fileGallery in model.GalleryFiles.Where(f => f != null && f.Length > 0))
                    {
                        var resGal = await _upload.ValidateAndSaveFileAsync(fileGallery, galleryFolder);
                        if (!resGal.Success) continue; // Skip jika satu file bermasalah

                        _context.TrxTalentMedia.Add(new TrxTalentMediaModels
                        {
                            MediaId = Guid.NewGuid(),
                            TalentId = newTalent.TalentId,
                            MediaType = "image",
                            OriginalFileName = fileGallery.FileName,
                            FileName = resGal.FileName,
                            FileExtension = System.IO.Path.GetExtension(fileGallery.FileName),
                            FileSize = fileGallery.Length,
                            MimeType = fileGallery.ContentType,
                            FilePath = $"/Assets/Uploads/Gallery/{newTalent.TalentId}/{resGal.FileName}",
                            UploadedAt = DateTime.Now,
                            UploadedBy = userId,
                            IsActive = true
                        });
                    }
                }

                await _context.SaveChangesAsync();

                // ============================
                // 5. LOGGING
                // ============================
                await _logService.InsertAsync("Create", "Transaction Data Talent",
                    $"Added new Talent: {newTalent.FullName}", newTalent.CreatedBy ?? Guid.Empty);

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = "Transaction Data Talent added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Failed to add Data Talent. " + ex.Message;
                return View(model);
            }
        }
        #endregion

        #region Update data Talent
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Edit(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.DATA_TALENT))
            {
                TempData["WarningMessage"] = "You dont have access to Edit data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            await LoadDropdowns();

            var helper = new FileUploadHelper(_context);

            var config = helper.GetConfig("Photo/Picture");
            var configCountPhoto = helper.GetCount("Galery Photo");
            var configCountVideo = helper.GetCount("Link Video");

            ViewBag.MaxSize = config?.FileSize ?? 0;
            ViewBag.CountPhoto = configCountPhoto?.Count ?? 0;
            ViewBag.CountVideo = configCountVideo?.Count ?? 0;


            var talent = await _context.TrxTalent
                .FirstOrDefaultAsync(x => x.TalentId == id && !x.IsDelete);

            if (talent == null)
                return NotFound();


            var managers = await _context.MstManagerTalent
                .Where(x => x.AgencyId == talent.AgencyId)
                .Select(x => new SelectListItem
                {
                    Value = x.ManagerId.ToString(),
                    Text = x.ManagerName
                })
                .ToListAsync();


            ViewBag.Manager = managers;

            var model = new TrxDataTalentModels
            {
                TalentId = talent.TalentId,
                AgencyId = talent.AgencyId,
                ManagerId = talent.ManagerId,
                GenderId = talent.GenderId,
                ReligionId = talent.ReligionId,
                ImageFilePath = talent.ImageFilePath,
                BirthDate = talent.BirthDate,
                Height = talent.Height,
                Weight = talent.Weight,
                Pant = talent.Pant,
                ClothesId = talent.ClothesId,
                Desc = talent.Desc,
                FullName = talent.FullName,
                FacebookUrl = talent.FacebookUrl,
                TwitterUrl = talent.TwitterUrl,
                TiktokUrl = talent.TiktokUrl,
                InstagramUrl = talent.InstagramUrl,
                YoutubeUrl = talent.YoutubeUrl,
                LanguageId = talent.LanguageIdDb?
                            .Split(";", StringSplitOptions.RemoveEmptyEntries)
                            .ToList(),

                ExistingGallery = await _context.TrxTalentMedia
                    .Where(x => x.TalentId == id
                        && x.MediaType == "image"
                        && x.IsActive == true)
                    .ToListAsync(),

               ExistingVideos = await _context.TrxTalentMedia
                    .Where(x => x.TalentId == id
                             && x.MediaType == "link"
                             && x.IsActive == true)
                    .Select(x => x.VideoUrl)
                    .ToListAsync(),


            };

            return View(model);
        }


        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Edit(TrxDataTalentModels model, IFormFile? file)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.DATA_TALENT))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to edit data.";
                return RedirectToAction(nameof(Index));
            }

            await LoadDropdowns();

            if (!ModelState.IsValid)
                return View(model);

            var talent = await _context.TrxTalent
                .FirstOrDefaultAsync(x => x.TalentId == model.TalentId && !x.IsDelete);

            if (talent == null)
                return NotFound();

            try
            {
                var username = User.Identity?.Name ?? "System";

                Guid? userId = await _context.MstUser
                    .Where(u => u.UserName == username)
                    .Select(u => (Guid?)u.UserId)
                    .FirstOrDefaultAsync()
                    ?? Guid.Parse("00000000-0000-0000-0000-000000000000");

                // ============================
                // 1. UPDATE BASIC DATA
                // ============================
                talent.AgencyId = model.AgencyId;
                talent.ManagerId = model.ManagerId;
                talent.GenderId = model.GenderId;
                talent.ReligionId = model.ReligionId;
                talent.BirthDate = model.BirthDate;

                var today = DateTime.Today;
                var age = today.Year - model.BirthDate.Value.Year;
                if (model.BirthDate.Value.Date > today.AddYears(-age)) age--;
                talent.Age = age;

                var category = _context.MstAgeCategory
                .FirstOrDefault(c =>
                    age >= c.AgeMin &&
                    age <= c.AgeMax
                );

                talent.AgeCategory = category?.AgeId;

                talent.Height = model.Height;
                talent.Weight = model.Weight;
                talent.Pant = model.Pant;
                talent.ClothesId = model.ClothesId;
                talent.Desc = model.Desc;
                talent.FullName = model.FullName;
                talent.FacebookUrl = model.FacebookUrl;
                talent.TwitterUrl = model.TwitterUrl;
                talent.TiktokUrl = model.TiktokUrl;
                talent.InstagramUrl = model.InstagramUrl;
                talent.YoutubeUrl = model.YoutubeUrl;
                talent.LanguageIdDb = string.Join(";", model.LanguageId);
                talent.UpdatedBy = userId;
                talent.UpdatedDate = DateTime.Now;


                // ============================================================
                // 2. DELETE PROFILE PHOTO (IF USER REMOVED)
                // ============================================================
                if (model.KeepOldProfile == "false")
                {
                    if (!string.IsNullOrEmpty(talent.ImageFilePath))
                    {
                        var oldPath = System.IO.Path.Combine(_env.ContentRootPath, talent.ImageFilePath.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }

                    talent.ImageFileName = null;
                    talent.ImageFilePath = null;
                    talent.ImageFileExt = null;
                    talent.ImageFileSizeKb = null;
                }


                // ============================================================
                // 3. REPLACE PROFILE PHOTO (UPLOAD NEW)
                // ============================================================
                if (file != null && file.Length > 0)
                {
                    // hapus foto lama dulu
                    if (!string.IsNullOrEmpty(talent.ImageFilePath))
                    {
                        var oldPath = System.IO.Path.Combine(_env.ContentRootPath, talent.ImageFilePath.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }

                    var uploadFolder = System.IO.Path.Combine(_env.ContentRootPath, "Assets", "Uploads", "PhotoProfile");
                    var result = await _upload.ValidateAndSaveFileAsync(file, uploadFolder);

                    talent.ImageFileName = $"{talent.TalentId}{System.IO.Path.GetExtension(file.FileName)}";
                    talent.ImageFilePath = $"/Assets/Uploads/PhotoProfile/{result.FileName}";
                    talent.ImageFileSizeKb = file.Length;
                    talent.ImageFileExt = System.IO.Path.GetExtension(file.FileName)?.Replace(".", "").ToLower();
                }


                // ============================================================
                // 4. DELETE OLD VIDEOS (NOT IN HIDDEN INPUT)
                // ============================================================
                var oldVideos = await _context.TrxTalentMedia
                    .Where(x => x.TalentId == talent.TalentId && x.MediaType == "link")
                    .ToListAsync();

                var keepVideos = model.ExistingVideos ?? new List<string>();

                var videoToDelete = oldVideos
                    .Where(x => !keepVideos.Contains(x.VideoUrl))
                    .ToList();

                _context.TrxTalentMedia.RemoveRange(videoToDelete);


                // ============================================================
                // 5. ADD NEW VIDEO LINKS
                // ============================================================
                if (model.VideoLinks != null)
                {
                    foreach (var link in model.VideoLinks)
                    {
                        if (string.IsNullOrWhiteSpace(link))
                            continue;

                        _context.TrxTalentMedia.Add(new TrxTalentMediaModels
                        {
                            MediaId = Guid.NewGuid(),
                            TalentId = talent.TalentId,
                            MediaType = "link",
                            VideoUrl = link,
                            UploadedAt = DateTime.Now,
                            IsActive = true
                        });
                    }
                }


                // ============================================================
                // 6. DELETE OLD GALLERY (NOT IN HIDDEN INPUT)
                // ============================================================
                var oldGallery = await _context.TrxTalentMedia
                    .Where(x => x.TalentId == talent.TalentId && x.MediaType == "image")
                    .ToListAsync();

                var keepGalleryIds = model.ExistingGalleryIds ?? new List<Guid>();

                var galleryToDelete = oldGallery
                    .Where(x => !keepGalleryIds.Contains(x.MediaId ?? Guid.Empty))
                    .ToList();

                foreach (var del in galleryToDelete)
                {
                    var oldPath = System.IO.Path.Combine(_env.ContentRootPath, del.FilePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);

                    _context.TrxTalentMedia.Remove(del);
                }


                // ============================================================
                // 7. ADD NEW GALLERY FILES
                // ============================================================
                if (model.GalleryFiles != null && model.GalleryFiles.Count > 0)
                {
                    var galleryFolder = System.IO.Path.Combine(_env.ContentRootPath, "Assets", "Uploads", "Gallery", talent.TalentId.ToString());

                    if (!Directory.Exists(galleryFolder))
                        Directory.CreateDirectory(galleryFolder);

                    foreach (var g in model.GalleryFiles)
                    {
                        if (g.Length == 0) continue;

                        var result = await _upload.ValidateAndSaveFileAsync(g, galleryFolder);

                        _context.TrxTalentMedia.Add(new TrxTalentMediaModels
                        {
                            MediaId = Guid.NewGuid(),
                            TalentId = talent.TalentId,
                            MediaType = "image",
                            OriginalFileName = g.FileName,
                            FileName = result.FileName,
                            FileExtension = System.IO.Path.GetExtension(g.FileName),
                            FileSize = g.Length,
                            MimeType = g.ContentType,
                            FilePath = $"/Assets/Uploads/Gallery/{talent.TalentId}/{result.FileName}",
                            UploadedAt = DateTime.Now,
                            UploadedBy = userId,
                            IsActive = true
                        });
                    }
                }


                // ============================================================
                // 8. SAVE CHANGES
                // ============================================================
                await _context.SaveChangesAsync();


                // ============================
                // 9. LOGGING
                // ============================
                await _logService.InsertAsync(
                    "Update",
                    "Data Talent",
                    $"Updated Talent: {talent.FullName}",
                    userId.Value
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = "Talent updated successfully!";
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

        #region Delete data Talent
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanDelete(user, MenuCode.DATA_TALENT))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to delete data.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var talent = await _context.TrxTalent.FirstOrDefaultAsync(x => x.TalentId == id);

                if (talent == null)
                {
                    TempData["SwalType"] = "error";
                    TempData["SwalMessage"] = "Data not found.";
                    return RedirectToAction(nameof(Index));
                }

                talent.IsDelete = true;
                talent.DeletedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");
                talent.DeletedDate = DateTime.Now;

                _context.TrxTalent.Update(talent);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Delete",
                    "Data Talent",
                    $"Deleted Talent : {talent.FullName}",
                    talent.DeletedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"Program '{talent.FullName}' deleted successfully!";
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
