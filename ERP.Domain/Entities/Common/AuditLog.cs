using ERP.Domain.Common;
using System;

namespace ERP.Domain.Entities.Common
{
    public class AuditLog : IAuditLog
    {
        public Guid Id { get; set; }

        public string TableName { get; set; } = default!;
        public string Action { get; set; } = default!;

        public string KeyValues { get; set; } = default!;
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }

        public string? UserId { get; set; }
        public string? UserName { get; set; }

        public DateTime DateUtc { get; set; } = DateTime.UtcNow;
    }
}
