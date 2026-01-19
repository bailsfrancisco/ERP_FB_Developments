using ERP.Application.Interfaces.Shared;
using ERP.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Infrastructure.Persistence.Interceptors
{
    public sealed class AuditSaveChangesInterceptor : SaveChangesInterceptor
    {
        private readonly IDateTimeService _dateTime;
        private readonly IAuthenticatedUserService _user;

        public AuditSaveChangesInterceptor(
            IDateTimeService dateTime,
            IAuthenticatedUserService user)
        {
            _dateTime = dateTime;
            _user = user;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            var context = eventData.Context;
            if (context == null)
                return base.SavingChangesAsync(eventData, result, cancellationToken);

            var audits = new List<AuditLog>();

            foreach (var entry in context.ChangeTracker.Entries())
            {
                if (entry.Entity is AuditLog ||
                    entry.State == EntityState.Detached ||
                    entry.State == EntityState.Unchanged)
                    continue;

                var audit = new AuditLog
                {
                    TableName = entry.Metadata.GetTableName()!,
                    Action = entry.State.ToString(),
                    UserId = _user.UserId,
                    DateUtc = _dateTime.NowUtc
                };

                var keys = new Dictionary<string, object?>();
                var oldValues = new Dictionary<string, object?>();
                var newValues = new Dictionary<string, object?>();

                foreach (var prop in entry.Properties)
                {
                    var name = prop.Metadata.Name;

                    if (prop.Metadata.IsPrimaryKey())
                    {
                        keys[name] = prop.CurrentValue;
                        continue;
                    }

                    if (entry.State == EntityState.Added)
                        newValues[name] = prop.CurrentValue;

                    if (entry.State == EntityState.Deleted)
                        oldValues[name] = prop.OriginalValue;

                    if (entry.State == EntityState.Modified && prop.IsModified)
                    {
                        oldValues[name] = prop.OriginalValue;
                        newValues[name] = prop.CurrentValue;
                    }
                }

                audit.KeyValues = JsonConvert.SerializeObject(keys);
                audit.OldValues = oldValues.Count == 0 ? null : JsonConvert.SerializeObject(oldValues);
                audit.NewValues = newValues.Count == 0 ? null : JsonConvert.SerializeObject(newValues);

                audits.Add(audit);
            }

            if (audits.Count > 0)
                context.Set<AuditLog>().AddRange(audits);

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}