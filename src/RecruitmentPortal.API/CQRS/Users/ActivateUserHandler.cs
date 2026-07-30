using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Users
{
    public class ActivateUserHandler : IRequestHandler<ActivateUserCommand>
    {
        private readonly IUnitOfWork _uow;
        public ActivateUserHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<Unit> Handle(ActivateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _uow.Users.GetByIdAsync(request.UserId);
            if (user == null) throw new System.InvalidOperationException("User not found");
            user.IsActive = true;
            _uow.Users.Update(user);
            await _uow.CompleteAsync();
            return Unit.Value;
        }
    }
}
