using ERP.Application.DTOs;
using ERP.Application.Interfaces.Repositories;
using AspNetCoreHero.Results;
using AutoMapper;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Features.ActivityLog.Queries.GetUserLogs
{
    // Fran: Se utiliza para consultar auditorías con datos específicos.
    public class GetAllAuditLogsQuery : IRequest<Result<List<AuditLogResponse>>>
    {
        public string tableName { get; set; }
        public string type { get; set; }

        public string oldValue { get; set; }
        public string newValue { get; set; }
        public string affectedColumn { get; set; }

        public GetAllAuditLogsQuery()
        {
        }
    }

    public class GetAllAuditLogsQueryHandler : IRequestHandler<GetAllAuditLogsQuery, Result<List<AuditLogResponse>>>
    {
        private readonly ILogRepository _repo;
        private readonly IMapper _mapper;

        public GetAllAuditLogsQueryHandler(ILogRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<Result<List<AuditLogResponse>>> Handle(GetAllAuditLogsQuery request, CancellationToken cancellationToken)
        {
            var logs = await _repo.GetAllAuditLogsAsync(request.tableName, request.type, request.oldValue, request.newValue, request.affectedColumn);
            return Result<List<AuditLogResponse>>.Success(logs);
        }
    }
}