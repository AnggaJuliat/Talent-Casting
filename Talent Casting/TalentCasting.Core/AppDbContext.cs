using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TalentCasting.Shared.DTOs;
using TalentCasting.Shared.Models;
using TalentCasting.Shared.ViewModels;

namespace TalentCasting.Core
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
        {
        }
        // === MASTER TABLES ===
        public DbSet<MasterSukuModels> MstSuku { get; set; }
        public DbSet<MasterAgeCategoryModels> MstAgeCategory { get; set; }
        public DbSet<MasterAgencyModels> MstAgency { get; set; }
        public DbSet<MasterManagerTalentModels> MstManagerTalent { get; set; }
        public DbSet<MasterEventProgramModels> MstProgramAcara { get; set; }
        public DbSet<MasterBudgetStatusModels> MstBudgetStatus { get; set; }
        public DbSet<MasterUserGroupModels> MstUserGroup { get; set; }
        public DbSet<MasterUserModels> MstUser { get; set; }
        public DbSet<MasterTalentModels> MstTalent { get; set; }
        public DbSet<MasterGenderModels> MstGender { get; set; }
        public DbSet<MasterReligionModels> MstReligion { get; set; }
        public DbSet<MasterClothesSizeModels> MstClothesSize { get; set; }
        public DbSet<MasterLanguageModels> MstLanguage { get; set; }
        public DbSet<ConfigModels> ConfigCount { get; set; }


        // === TRANSACTION TABLES ===
        public DbSet<TrxBudgetTalentModels> TrxBudgetTalent { get; set; }
        public DbSet<TrxHistoryProgramTalentModels> TrxHistoryTalentProgram { get; set; }
        public DbSet<TrxDataTalentModels> TrxTalent { get; set; }
        public DbSet<TrxTalentMediaModels> TrxTalentMedia { get; set; }

        // === SYSTEM TABLES ===
        public DbSet<MasterFileTypeModels> SysFileUploadConfig { get; set; }
        public DbSet<LogActivityUserModels> LogActivityUser { get; set; }

        public DbSet<LoginSecurityModels> LoginSecurity { get; set; }
        public DbSet<LoginSecurityIPModels> LoginSecurityIP { get; set; }

        public DbSet<TalentListDTO> TalentBasicDTO { get; set; }
        public DbSet<TalentHistoryIndexDTO> TalentHistoryIndexDTO { get; set; }

        //public DbSet<ManagerTalentListDTO> ManagerTalentListDTO { get; set; }
        //public DbSet<BudgetTalentListDTO> BudgetTalentListDTO { get; set; }
        //public DbSet<HistoryProgramTalentListDTO> HistoryProgramTalentListDTO { get; set; }
        //public DbSet<UserListDTO> UserListDTO { get; set; }

        public DbSet<MenuModel> Menus { get; set; }                    
        public DbSet<UserGroupMenuModel> UserGroupMenus { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ManagerTalentListDTO>().HasNoKey();
            modelBuilder.Entity<BudgetTalentListDTO>().HasNoKey();
            modelBuilder.Entity<HistoryProgramTalentListDTO>().HasNoKey();
            modelBuilder.Entity<TalentListDTO>().HasNoKey();
            modelBuilder.Entity<TrxTalentMediaModels>().HasKey(m => m.MediaId);
            modelBuilder.Entity<UserListDTO>().HasNoKey();
            modelBuilder.Entity<TalentHistoryIndexDTO>()
              .HasNoKey()
              .ToView(null);
            modelBuilder.Ignore<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>();
            modelBuilder.Ignore<Microsoft.AspNetCore.Mvc.Rendering.SelectListGroup>();

            modelBuilder.Entity<MasterUserGroupModels>()
               .HasKey(x => x.GroupId);

            modelBuilder.Entity<MenuModel>()
                .HasKey(x => x.MenuId);

            modelBuilder.Entity<UserGroupMenuModel>()
                .HasKey(x => x.Id);

            // === RELATIONSHIPS ===
            //modelBuilder.Entity<TrxTalentUploadModels>()
            //    .HasOne(tu => tu.Talent)
            //    .WithMany(t => t.TalentUploads)
            //    .HasForeignKey(tu => tu.TalentId)
            //    .OnDelete(DeleteBehavior.Restrict);

            //modelBuilder.Entity<TrxTalentUploadModels>()
            //    .HasOne(tu => tu.FileCategory)
            //    .WithMany(fc => fc.TalentUploads)
            //    .HasForeignKey(tu => tu.CategoryId)
            //    .OnDelete(DeleteBehavior.Restrict);

            // === DEFAULT VALUES ===
            //modelBuilder.Entity<MasterTalentModels>()
            //    .Property(t => t.IsActive)
            //    .HasDefaultValue(true);

            modelBuilder.Entity<MasterFileTypeModels>()
                .Property(fc => fc.IsActive)
                .HasDefaultValue(true);

            modelBuilder.Entity<MasterUserModels>()
                .Property(u => u.IsActive)
                .HasDefaultValue(true);


        }

        // === AUTO AUDIT HANDLER ===
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity.GetType().GetProperty("CreatedDate") != null);

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Property("CreatedDate").CurrentValue = DateTime.Now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Property("UpdatedDate").CurrentValue = DateTime.Now;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
