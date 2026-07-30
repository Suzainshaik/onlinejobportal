using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Applications
{
    public class GetApplicationByIdHandler : IRequestHandler<GetApplicationByIdQuery, RecruitmentPortal.API.Profiles.ApplicationDto>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public GetApplicationByIdHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<RecruitmentPortal.API.Profiles.ApplicationDto> Handle(GetApplicationByIdQuery request, CancellationToken cancellationToken)
        {
            var app = await _uow.Applications.GetByIdAsync(request.ApplicationId);
            if (app == null) return null;
            return _mapper.Map<RecruitmentPortal.API.Profiles.ApplicationDto>(app);
        }
    }
}
