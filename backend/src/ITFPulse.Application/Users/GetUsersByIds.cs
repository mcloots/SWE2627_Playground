using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Domain.Users;

namespace ITFPulse.Application.Users
{
    public class GetUsersByIds
    {
        private readonly IUserRepository _userRepository;

        public GetUsersByIds(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public IReadOnlyCollection<User> Execute(IReadOnlyCollection<Guid> ids)
        {
            return _userRepository.GetByIds(ids);
        }
    }
}
