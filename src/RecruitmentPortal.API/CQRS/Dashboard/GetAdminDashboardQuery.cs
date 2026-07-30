using MediatR;

namespace RecruitmentPortal.API.CQRS.Dashboard
{
    public record GetAdminDashboardQuery() : IRequest<object>;
}
