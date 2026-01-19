using AspNetCoreHero.Abstractions.Domain;
using ERP.Application.Interfaces.Contexts;
using ERP.Application.Interfaces.Shared;
using ERP.Domain.Common;
using ERP.Domain.Entities.Catalog;
using ERP.Domain.Entities.Common;
using ERP.Infrastructure.EntitiesProfile;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Infrastructure.DbContexts
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        private readonly IDateTimeService _dateTime;
        private readonly IAuthenticatedUserService _authenticatedUser;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IDateTimeService dateTime, IAuthenticatedUserService authenticatedUser) : base(options)
        {
            _dateTime = dateTime;
            _authenticatedUser = authenticatedUser;
        }
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<Product> Products { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public IDbConnection Connection => Database.GetDbConnection();

        public bool HasChanges => ChangeTracker.HasChanges();

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SetConcurrencyToken();
            AuditEntities();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void SetConcurrencyToken()
        {
            int token = new Random().Next(1000);
            foreach (var entry in ChangeTracker.Entries<IConcurrencyToken>().ToList())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                    case EntityState.Modified:
                        entry.Entity.ConcurrencyToken = token;
                        break;
                }
            }
        }

        private void AuditEntities()
        {
            foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedOn = _dateTime.NowUtc;
                    entry.Entity.CreatedBy = _authenticatedUser.UserId;
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.LastModifiedOn = _dateTime.NowUtc;
                    entry.Entity.LastModifiedBy = _authenticatedUser.UserId;
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            SetDecimalPrecision(builder);
            ConfigureEntities(builder);
            base.OnModelCreating(builder);
        }

        private static void ConfigureEntities(ModelBuilder builder)
        {
            builder.ApplyConfiguration<Product>(new ProductEntityProfile());
            builder.ApplyConfiguration<Brand>(new BrandEntityProfile());
        }

        private static void SetDecimalPrecision(ModelBuilder builder)
        {
            foreach (var property in builder.Model.GetEntityTypes()
            .SelectMany(t => t.GetProperties())
            .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                property.SetColumnType("decimal(30,6)");
            }
        }
    }
}