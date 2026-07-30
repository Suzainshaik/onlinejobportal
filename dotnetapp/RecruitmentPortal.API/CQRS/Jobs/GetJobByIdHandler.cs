using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using RecruitmentPortal.API.Profiles;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Jobs
{
    public class GetJobByIdHandler : IRequestHandler<GetJobByIdQuery, JobDto>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GetJobByIdHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<JobDto> Handle(GetJobByIdQuery request, CancellationToken cancellationToken)
        {
            var job = await _uow.Jobs.GetByIdAsync(request.JobId);
            if (job == null) return null;
            return _mapper.Map<JobDto>(job);
        }
    }
}
