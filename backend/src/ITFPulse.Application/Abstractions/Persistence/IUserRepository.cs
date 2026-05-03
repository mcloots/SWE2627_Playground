using ITFPulse.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Application.Abstractions.Persistence
{
    public interface IUserRepository
    {
        IReadOnlyCollection<User> GetAll(int maxCount);
        User? GetById(Guid id);
        IReadOnlyCollection<User> GetByIds(IReadOnlyCollection<Guid> ids);
        User? GetByExternalUserId(ExternalUserId externalUserId);
        void Add(User user);
    }
}
