using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TalentCasting.Core;

namespace TalentCasting.Server.Helpers
{
    public static class UserExtensions
    {

        public static async Task<Guid?> GetUserIdAsync(this ClaimsPrincipal user, AppDbContext context)
        {
            if (user?.Identity?.Name == null)
                return null;

            return await context.MstUser
                .Where(u => u.UserName == user.Identity.Name && !u.IsDelete)
                .Select(u => (Guid?)u.UserId)
                .FirstOrDefaultAsync();
        }

        public static async Task<string?> GetFullNameAsync(this ClaimsPrincipal user, AppDbContext context)
        {
            if (user?.Identity?.Name == null)
                return null;

            return await context.MstUser
                .Where(u => u.UserName == user.Identity.Name && !u.IsDelete)
                .Select(u => u.UserFullName)
                .FirstOrDefaultAsync();
        }

        public static async Task<Guid> GetUserIdSafeAsync(this ClaimsPrincipal user, AppDbContext context)
        {
            var id = await GetUserIdAsync(user, context);
            return id ?? Guid.Parse("00000000-0000-0000-0000-000000000000");
        }
    }
}
