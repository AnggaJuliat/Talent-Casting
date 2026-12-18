using System;
using System.Threading.Tasks;
using TalentCasting.Core;
using TalentCasting.Shared;
using TalentCasting.Shared.Models;

namespace TalentCasting.Services
{
    public class ActivityLogService
    {
        private readonly AppDbContext _context;

        public ActivityLogService(AppDbContext context)
        {
            _context = context;
        }

        public async Task InsertAsync(string action, string tableName, string description, Guid userId)
        {
            var log = new LogActivityUserModels
            {
                ActionType = action,
                MenuName = tableName,
                Description = description,
                UserId = userId,
                CreatedDate = DateTime.Now
            };

            _context.LogActivityUser.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}
