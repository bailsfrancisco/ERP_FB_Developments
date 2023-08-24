using ERP.Application.Interfaces.Shared;
using System;

namespace ERP.Infrastructure.Shared.Services
{
    public class SystemDateTimeService : IDateTimeService
    {
        public DateTime NowUtc => DateTime.UtcNow;
    }
}