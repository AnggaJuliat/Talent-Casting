using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Razor.Hosting;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Drawing2D;
using System.Security.Claims;
using TalentCasting.Core;
using TalentCasting.Filters;
using TalentCasting.Helpers;
using TalentCasting.Services;
using TalentCasting.Shared;
using TalentCasting.Shared.Models;
using TalentCasting.Shared.ViewModels;

namespace TalentCasting.Controllers
{
    [Authorize]
    public class MasterUserGroupController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ActivityLogService _logService;

        private const int PageSize = 10;

        public MasterUserGroupController(AppDbContext context, ActivityLogService logService)
        {
            _context = context;
            _logService = logService;
        }

        private async Task<List<MenuAccessItem>> BuildMenuList(Guid? groupId)
        {
            return await _context.Menus
                .Where(m => !m.IsDelete && m.IsActive)
                .Select(m => new MenuAccessItem
                {
                    MenuId = m.MenuId,
                    MenuCode = m.MenuCode,
                    MenuName = m.MenuName,
                    ParentId = m.ParentId,
                    MenuOrder = m.MenuOrder,
                    IsChecked = _context.UserGroupMenus
                        .Any(ugm => ugm.GroupId == groupId && ugm.MenuId == m.MenuId && ugm.IsAllowed)
                })
                .ToListAsync();
        }

        #region List of Age Category
        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, string? search = null, string sort = "latest")
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanView(user, MenuCode.GROUP_USER))
            {
                TempData["WarningMessage"] = "You dont have access to Group User Menu.";
                return RedirectToAction("Unauthorized", "Error");
            }

            const int PageSize = 10;
                int offset = (page - 1) * PageSize;

                string orderBy = sort.ToLower() switch
                {
                    "az" => "ORDER BY group_name ASC",
                    "za" => "ORDER BY group_name DESC",
                    "oldest" => "ORDER BY created_date ASC",
                    _ => "ORDER BY created_date DESC"
                };

                string sql;
                List<object> sqlParams = new();

                if (!string.IsNullOrEmpty(search))
                {
                    sql = $@"
                        SELECT *
                        FROM Mst_UserGroup
                        WHERE is_delete = 0
                        AND (group_name LIKE {{0}})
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
                        FROM Mst_UserGroup
                        WHERE is_delete = 0
                        {orderBy}
                        OFFSET {{0}} ROWS FETCH NEXT {{1}} ROWS ONLY;
                    ";

                    sqlParams.Add(offset);
                    sqlParams.Add(PageSize);
                }

                var groups = await _context.MstUserGroup
                    .FromSqlRaw(sql, sqlParams.ToArray())
                    .ToListAsync();

                int totalCount = await _context.MstUserGroup
                    .Where(x =>
                        !x.IsDelete &&
                        (string.IsNullOrEmpty(search)
                            || (x.GroupName ?? "").Contains(search)
                            || (x.GroupDesc ?? "").Contains(search)))
                    .CountAsync();

                var parentMenus = await _context.Menus
                    .Where(m => string.IsNullOrEmpty(m.ParentId)
                             || m.ParentId == "NULL"
                             || m.ParentId == "")
                    .OrderBy(m => m.MenuOrder)
                    .ToListAsync();

                ViewBag.ParentMenus = parentMenus;

                var viewModel = new List<GroupListViewModels>();

                foreach (var g in groups)
                {
                    var access = await _context.UserGroupMenus
                        .Where(a => a.GroupId == g.GroupId && !a.IsDelete)
                        .ToListAsync();

                    viewModel.Add(new GroupListViewModels
                    {
                        GroupId = g.GroupId,
                        GroupName = g.GroupName,
                        Description = g.GroupDesc,
                        AccessParents = parentMenus.Select(pm => new ParentAccessVM
                        {
                            ParentName = pm.MenuName,
                            HasAccess = access.Any(a => a.MenuId == pm.MenuId)
                        }).ToList()
                    });
                }

            var pagination = PaginationBuilder.Build(
                 totalItems: totalCount,
                 currentPage: page,
                 pageSize: PageSize
            );

            ViewBag.Search = search;
            ViewBag.Sort = sort;


            ViewBag.Pagination = pagination;

            return View(viewModel);
            
        }

        #endregion

        #region View Create data User Group

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.GROUP_USER))
            {
                TempData["WarningMessage"] = "You dont have access to Add data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            var vm = new CreateUserGroupViewModel
            {
                MenuItems = await _context.Menus
                    .Where(m => !m.IsDelete && m.IsActive)
                    .Select(m => new MenuAccessItem
                    {
                        MenuId = m.MenuId,
                        MenuCode = m.MenuCode,
                        MenuName = m.MenuName,
                        ParentId = m.ParentId
                    })
                    .ToListAsync()
            };

            return View(vm);
        }
        #endregion

        #region POST Create data User Group
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Create(CreateUserGroupViewModel model)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanAdd(user, MenuCode.GROUP_USER))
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

            var groupNameClean = (model.GroupName ?? "").Trim();

            var isReplay = await _context.MstUserGroup
                .AnyAsync(x => x.GroupName.ToLower() == groupNameClean.ToLower() &&
                               x.CreatedDate > DateTime.Now.AddSeconds(-30) &&
                               !x.IsDelete);

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate request detected. Please wait a moment.";
                return View(model);
            }

            bool exists = await _context.MstUserGroup
                .AnyAsync(x => x.GroupName.ToLower() == groupNameClean.ToLower() && !x.IsDelete);

            if (exists)
            {
                TempData["SwalType"] = "warning"; 
                TempData["SwalMessage"] = "Group Name already exists.";
                return View(model);
            }

            try
            {
                var username = User.Identity?.Name ?? "System";
                Guid? userId = await _context.MstUser
                    .Where(u => u.UserName == username)
                    .Select(u => (Guid?)u.UserId)
                    .FirstOrDefaultAsync()
                    ?? Guid.Parse("00000000-0000-0000-0000-000000000000");

                var newGroup = new MasterUserGroupModels
                {
                    GroupId = Guid.NewGuid(),
                    GroupName = groupNameClean,
                    GroupDesc = model.GroupDesc?.Trim(),
                    IsDelete = false,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now
                };

                _context.MstUserGroup.Add(newGroup);
                await _context.SaveChangesAsync(); 

                if (model.SelectedMenuIds != null && model.SelectedMenuIds.Any())
                {
                    foreach (var menuCode in model.SelectedMenuIds)
                    {
                        var menu = await _context.Menus
                            .Where(m => m.MenuCode == menuCode)
                            .FirstOrDefaultAsync();

                        if (menu != null)
                        {
                            var access = new UserGroupMenuModel
                            {
                                Id = Guid.NewGuid(),
                                GroupId = newGroup.GroupId,
                                MenuId = menu.MenuId,
                                IsAllowed = true,
                                IsDelete = false,
                                CreatedBy = userId,
                                CreatedDate = DateTime.Now
                            };
                            _context.UserGroupMenus.Add(access);
                        }
                    }
                    await _context.SaveChangesAsync();
                }

                await _logService.InsertAsync("Create", "Master User Group",
                    $"Added new User Group : {groupNameClean}", userId.Value);

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = "User Group added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Failed to add User Group. " + ex.Message;
                return View(model);
            }
        }
        #endregion

        #region View Update data User Group
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.GROUP_USER))
            {
                TempData["WarningMessage"] = "You dont have access to Edit data.";
                return RedirectToAction("Unauthorized", "Error");
            }

            var group = await _context.MstUserGroup.FirstOrDefaultAsync(x => x.GroupId == id);

                if (group == null)
                {
                    TempData["SwalType"] = "error";
                    TempData["SwalMessage"] = "Data not found.";
                    TempData.Keep();
                    return RedirectToAction(nameof(Index));
                }

                var menus = await _context.Menus
                    .Where(m => !m.IsDelete && m.IsActive)
                    .Select(m => new MenuAccessItem
                    {
                        MenuId = m.MenuId,
                        MenuCode = m.MenuCode,
                        MenuName = m.MenuName,
                        ParentId = m.ParentId,
                        MenuOrder = m.MenuOrder,
                        IsChecked = _context.UserGroupMenus
                            .Any(ugm => ugm.GroupId == id && ugm.MenuId == m.MenuId && ugm.IsAllowed)
                    })
                    .ToListAsync();

                var vm = new EditUserGroupViewModel
                {
                    GroupId = group.GroupId,
                    GroupName = group.GroupName,
                    GroupDesc = group.GroupDesc,
                    MenuItems = menus
                };

                return View(vm);
           
        }
        #endregion

        #region POST Update data User Group
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Edit(EditUserGroupViewModel model)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanEdit(user, MenuCode.GROUP_USER))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to edit data.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                model.MenuItems = await BuildMenuList(model.GroupId);
                return View(model);
            }

            var isReplay = await _context.MstUserGroup
                .AnyAsync(x => x.GroupId == model.GroupId &&
                               x.UpdatedDate > DateTime.Now.AddSeconds(-30));

            if (isReplay)
            {
                TempData["SwalType"] = "warning";
                TempData["SwalMessage"] = "Duplicate update request detected. Please wait a moment.";
                return RedirectToAction(nameof(Index));
            }

            var group = await _context.MstUserGroup
                .FirstOrDefaultAsync(x => x.GroupId == model.GroupId && !x.IsDelete);

            if (group == null)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Data not found.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var username = User.Identity?.Name ?? "System";
                Guid? userId = await _context.MstUser
                    .Where(u => u.UserName == username)
                    .Select(u => (Guid?)u.UserId)
                    .FirstOrDefaultAsync()
                    ?? Guid.Parse("00000000-0000-0000-0000-000000000000");

                group.GroupName = (model.GroupName ?? "").Trim();
                group.GroupDesc = model.GroupDesc?.Trim();
                group.UpdatedBy = userId;
                group.UpdatedDate = DateTime.Now;

                var oldAccess = _context.UserGroupMenus.Where(x => x.GroupId == group.GroupId);
                _context.UserGroupMenus.RemoveRange(oldAccess);

                if (model.SelectedMenuIds != null && model.SelectedMenuIds.Any())
                {
                    foreach (var menuCode in model.SelectedMenuIds)
                    {
                        var menu = await _context.Menus.FirstOrDefaultAsync(x => x.MenuCode == menuCode);
                        if (menu != null)
                        {
                            _context.UserGroupMenus.Add(new UserGroupMenuModel
                            {
                                Id = Guid.NewGuid(),
                                GroupId = group.GroupId,
                                MenuId = menu.MenuId,
                                IsAllowed = true,
                                IsDelete = false,
                                CreatedBy = userId,
                                CreatedDate = DateTime.Now
                            });
                        }
                    }
                }

                _context.MstUserGroup.Update(group);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Update",
                    "User Group Access",
                    $"Updated User Group & Access : {group.GroupName}",
                    userId.Value
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"User Group '{group.GroupName}' updated successfully!";
                TempData.Keep();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "Failed to update. " + ex.Message;
                model.MenuItems = await BuildMenuList(model.GroupId);
                return View(model);
            }
        }
        #endregion

        #region Delete data User Group
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PreventDuplicateParameter]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = User as ClaimsPrincipal;

            if (!ActionPermissionHelper.CanDelete(user, MenuCode.GROUP_USER))
            {
                TempData["SwalType"] = "error";
                TempData["SwalMessage"] = "You dont have permission to delete data.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var userGroup = await _context.MstUserGroup
                    .FirstOrDefaultAsync(x => x.GroupId == id && !x.IsDelete);

                if (userGroup == null)
                {
                    TempData["SwalType"] = "error";
                    TempData["SwalMessage"] = "User Group not found or already deleted.";
                    return RedirectToAction(nameof(Index));
                }

                userGroup.IsDelete = true;
                userGroup.DeletedBy = Guid.Parse(User.FindFirst("UserId")?.Value ?? "00000000-0000-0000-0000-000000000000");
                userGroup.DeletedDate = DateTime.Now;

                _context.MstUserGroup.Update(userGroup);
                await _context.SaveChangesAsync();

                await _logService.InsertAsync(
                    "Delete",
                    "Master User Group",
                    $"Deleted User Group : {userGroup.GroupName}",
                    userGroup.DeletedBy ?? Guid.Empty
                );

                TempData["SwalType"] = "success";
                TempData["SwalMessage"] = $"User Group '{userGroup.GroupName}' deleted successfully!";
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
