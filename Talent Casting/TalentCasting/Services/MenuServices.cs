using TalentCasting.Core;
using TalentCasting.Shared.Models;

namespace TalentCasting.Services
{
    public class MenuService
    {
        private readonly AppDbContext _db;

        public MenuService(AppDbContext db)
        {
            _db = db;
        }

        public List<MenuModel> GetAllowedMenuByGroup(Guid groupId)
        {
            var allowedMenuIds = _db.UserGroupMenus
                .Where(x => x.GroupId == groupId && x.IsAllowed)
                .Select(x => x.MenuId)
                .ToList();

            return _db.Menus
                .Where(m => allowedMenuIds.Contains(m.MenuId) && m.IsActive && m.IsDelete == false)
                .OrderBy(m => m.MenuOrder)
                .ToList();
        }
    }

}
