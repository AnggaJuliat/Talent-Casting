using Microsoft.AspNetCore.Mvc;
using TalentCasting.Services;
using TalentCasting.Shared.Models;
using System.Security.Claims;

namespace TalentCasting.ViewComponents
{
    public class MenuHeaderViewComponent : ViewComponent
    {
        private readonly MenuService _menuService;

        public MenuHeaderViewComponent(MenuService menuService)
        {
            _menuService = menuService;
        }

        public IViewComponentResult Invoke()
        {
            var groupId = HttpContext.User.FindFirst("GroupId")?.Value;

            List<MenuModel> menuList = new();
            List<MenuModel> parents = new();

            if (HttpContext.User.Identity?.IsAuthenticated == true
                && !string.IsNullOrEmpty(groupId))
            {
                menuList = _menuService.GetAllowedMenuByGroup(Guid.Parse(groupId));

                parents = menuList
                    .Where(x => string.IsNullOrEmpty(x.ParentId))
                    .OrderBy(x => x.MenuOrder)
                    .ToList();
            }

            ViewBag.MenuList = menuList;
            ViewBag.ParentMenus = parents;

            return View();
        }
    }
}
