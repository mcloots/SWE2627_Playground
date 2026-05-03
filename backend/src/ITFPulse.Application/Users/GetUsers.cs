using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Domain.Users;

namespace ITFPulse.Application.Users
{
    public class GetUsers
    {
        private readonly IUserRepository _userRepository;

        public GetUsers(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public IReadOnlyCollection<User> Execute(int maxCount = 50)
        {
            return _userRepository.GetAll(maxCount);
        }
    }
}
