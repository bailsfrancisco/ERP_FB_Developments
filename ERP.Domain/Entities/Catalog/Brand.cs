using ERP.Domain.Common;
using System;

namespace ERP.Domain.Entities.Catalog
{
    public class Brand : IAuditableBaseEntity, IConcurrencyToken
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int ConcurrencyToken { get; set; }
        public int Id { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string LastModifiedBy { get; set; }
        public DateTime? LastModifiedOn { get; set; }
    }
}