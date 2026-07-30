using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RecruitmentPortal.Persistence.Interfaces;
using RecruitmentPortal.API.Profiles;

namespace RecruitmentPortal.API.CQRS.Users
{
    public class GetUsersHandler : IRequestHandler<GetUsersQuery, IEnumerable<UserDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetUsersHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await _uow.Users.GetAllAsync();
            return users.Select(u => new UserDto(u.UserId, u.Username, u.Email, u.Role, u.IsActive));
        }
    }
}
