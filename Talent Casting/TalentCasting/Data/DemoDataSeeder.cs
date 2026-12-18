using Microsoft.EntityFrameworkCore;
using TalentCasting.Core;
using TalentCasting.Shared.Models;

namespace TalentCasting.Data
{
    public static class DemoDataSeeder
    {
        public static void Seed(AppDbContext context)
        {
            // 1. Ensure Administrator Group
            var adminGroup = context.MstUserGroup.FirstOrDefault(g => g.GroupName == "Administrator" && !g.IsDelete);
            if (adminGroup == null)
            {
                adminGroup = new MasterUserGroupModels
                {
                    GroupId = Guid.NewGuid(),
                    GroupName = "Administrator",
                    GroupDesc = "Full access administrator group",
                    CreatedDate = DateTime.Now,
                    IsDelete = false
                };
                context.MstUserGroup.Add(adminGroup);
                context.SaveChanges();
            }

            // 2. Ensure Demo Admin User (admin@twinscorp.com / Demo123!)
            if (!context.MstUser.Any(u => u.UserEmail == "admin@twinscorp.com" && !u.IsDelete))
            {
                context.MstUser.Add(new MasterUserModels
                {
                    UserId = Guid.NewGuid(),
                    UserName = "admin",
                    UserFullName = "Admin Twinscorp",
                    UserEmail = "admin@twinscorp.com",
                    UserPassword = BCrypt.Net.BCrypt.HashPassword("Demo123!"),
                    UserUnit = "PT Twinscorp Holding Tbk",
                    GroupId = adminGroup.GroupId,
                    IsLdap = false,
                    IsActive = true,
                    IsDelete = false,
                    CreatedDate = DateTime.Now
                });
                context.SaveChanges();
            }

            // 3. Ensure basic master data so dropdowns are populated in Demo Mode
            if (!context.MstGender.Any())
            {
                context.MstGender.AddRange(
                    new MasterGenderModels { Gender = "Laki-laki" },
                    new MasterGenderModels { Gender = "Perempuan" }
                );
                context.SaveChanges();
            }

            if (!context.MstAgeCategory.Any())
            {
                context.MstAgeCategory.AddRange(
                    new MasterAgeCategoryModels { AgeMin = 5, AgeMax = 12, Description = "Kids (5-12)", CreatedDate = DateTime.Now, IsDelete = false },
                    new MasterAgeCategoryModels { AgeMin = 13, AgeMax = 19, Description = "Teen (13-19)", CreatedDate = DateTime.Now, IsDelete = false },
                    new MasterAgeCategoryModels { AgeMin = 20, AgeMax = 40, Description = "Adult (20-40)", CreatedDate = DateTime.Now, IsDelete = false }
                );
                context.SaveChanges();
            }
        }
    }
}
