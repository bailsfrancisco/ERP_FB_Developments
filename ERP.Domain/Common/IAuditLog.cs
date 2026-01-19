using System;

namespace ERP.Domain.Common
{
    public interface IAuditLog
    {
        public Guid Id { get; set; }
        public string TableName { get; set; }
        public string Action { get; set; }
        public string KeyValues { get; set; }
        public string OldValues { get; set; }
        public string NewValues { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public DateTime DateUtc { get; set; }
    }
}
