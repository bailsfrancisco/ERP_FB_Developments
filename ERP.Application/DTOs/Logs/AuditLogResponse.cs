using System;

namespace ERP.Application.DTOs
{
    public class AuditLogResponse
    {
        public Guid Id { get; set; }
        public string TableName { get; set; } = default!;
        public string Action { get; set; } = default!;
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? UserId { get; set; }
        public DateTime DateUtc { get; set; }
    }
}