using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Application.Users;
using ITFPulse.Domain.Users;

namespace ITFPulse.Application.Tests.Users;

public class CreateUserFromIdentityTests
{
    [Fact]
    public void Execute_WhenCalledMultipleTimesWithSameIdentity_ReturnsSameUserAndCreatesOnlyOnce()
    {
        var repository = new CountingUserRepository();
        var unitOfWork = new CountingUnitOfWork();
        var useCase = new CreateUserFromIdentity(repository, unitOfWork);
        var request = new CreateUserFromIdentityRequest(
            ExternalUserId: "auth0|same-user",
            Email: "same.user@example.com",
            UserName: "sameuser"
        );

        var firstUser = useCase.Execute(request);
        var secondUser = useCase.Execute(request);
        var thirdUser = useCase.Execute(request);

        Assert.Same(firstUser, secondUser);
        Assert.Same(firstUser, thirdUser);
        Assert.Equal(firstUser.Id, secondUser.Id);
        Assert.Equal(firstUser.Id, thirdUser.Id);
        Assert.Equal(1, repository.AddCallCount);
        Assert.Equal(1, unitOfWork.SaveChangesCallCount);
        Assert.Single(repository.Users);
    }

    private sealed class CountingUserRepository : IUserRepository
    {
        private readonly List<User> _users = [];

        public int AddCallCount { get; private set; }
        public IReadOnlyCollection<User> Users => _users.AsReadOnly();

        public IReadOnlyCollection<User> GetAll(int maxCount)
        {
            return _users
                .Take(maxCount)
                .ToList();
        }

        public User? GetById(Guid id)
        {
            return _users.FirstOrDefault(user => user.Id == id);
        }

        public IReadOnlyCollection<User> GetByIds(IReadOnlyCollection<Guid> ids)
        {
            return _users
                .Where(user => ids.Contains(user.Id))
                .ToList();
        }

        public User? GetByExternalUserId(ExternalUserId externalUserId)
        {
            return _users.FirstOrDefault(
                user => user.ExternalUserId.Value == externalUserId.Value
            );
        }

        public void Add(User user)
        {
            AddCallCount++;
            _users.Add(user);
        }
    }

    private sealed class CountingUnitOfWork : IUnitOfWork
    {
        public int SaveChangesCallCount { get; private set; }

        public void SaveChanges()
        {
            SaveChangesCallCount++;
        }
    }
}
