using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Users
{
    public class GetUsersHandler : IRequestHandler<GetUsersQuery, IEnumerable<RecruitmentPortal.API.Profiles.UserDto>>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GetUsersHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RecruitmentPortal.API.Profiles.UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await _uow.Users.GetAllAsync();
            return users.Select(u => _mapper.Map<RecruitmentPortal.API.Profiles.UserDto>(u));
        }
    }
}
