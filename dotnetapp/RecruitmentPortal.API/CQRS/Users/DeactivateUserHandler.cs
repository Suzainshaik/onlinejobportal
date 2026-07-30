using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Users
{
    public class DeactivateUserHandler : IRequestHandler<DeactivateUserCommand>
    {
        private readonly IUnitOfWork _uow;
        public DeactivateUserHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<Unit> Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _uow.Users.GetByIdAsync(request.UserId);
            if (user == null) throw new System.InvalidOperationException("User not found");
            user.IsActive = false;
            _uow.Users.Update(user);
            await _uow.CompleteAsync();
            return Unit.Value;
        }
    }
}
