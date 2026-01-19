using AutoMapper;
using ERP.Application.DTOs;
using ERP.Application.Interfaces.Repositories;
using ERP.Application.Interfaces.Shared;
using ERP.Domain.Entities.Common;
using ERP.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Infrastructure.Repositories
{
    public class LogRepository : GenericRepository<AuditLog>, ILogRepository
    {
        private readonly IMapper _mapper;
        private readonly IDateTimeService _dateTimeService;
        private readonly ApplicationDbContext _context;

        public LogRepository(
            ApplicationDbContext context,
            IMapper mapper,
            IDateTimeService dateTimeService)
            : base(context)
        {
            _context = context;
            _mapper = mapper;
            _dateTimeService = dateTimeService;
        }

        // YA NO se crea audit manualmente
        // El interceptor se encarga
        public Task AddLogAsync(string action, string userId)
        {
            // Obsoleto, se mantiene solo por compatibilidad
            return Task.CompletedTask;
        }

        public async Task<List<AuditLogResponse>> GetAuditLogsAsync(string userId)
        {
            var logs = await _context.AuditLogs
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.DateUtc)
                .Take(250)
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<List<AuditLogResponse>>(logs);
        }

        public async Task<List<AuditLogResponse>> GetAllAuditLogsAsync(
            string tableName,
            string action,
            string oldValue,
            string newValue,
            string affectedColumn)
        {
            var query = _context.AuditLogs.AsQueryable();

            if (!string.IsNullOrEmpty(tableName))
                query = query.Where(a => a.TableName == tableName);

            if (!string.IsNullOrEmpty(action))
                query = query.Where(a => a.Action == action);

            if (!string.IsNullOrEmpty(oldValue))
                query = query.Where(a => a.OldValues != null && a.OldValues.Contains(oldValue));

            if (!string.IsNullOrEmpty(newValue))
                query = query.Where(a => a.NewValues != null && a.NewValues.Contains(newValue));

            if (!string.IsNullOrEmpty(affectedColumn))
                query = query.Where(a =>
                    (a.OldValues != null && a.OldValues.Contains(affectedColumn)) ||
                    (a.NewValues != null && a.NewValues.Contains(affectedColumn)));

            var logs = await query
                .OrderByDescending(a => a.DateUtc)
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<List<AuditLogResponse>>(logs);
        }
    }
}