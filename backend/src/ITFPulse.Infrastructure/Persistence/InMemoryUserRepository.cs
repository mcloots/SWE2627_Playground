using ITFPulse.Application.Abstractions.Persistence;
using ITFPulse.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Infrastructure.Persistence
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly List<User> _users = [];

        public User? GetByExternalUserId(ExternalUserId externalUserId)
        {
            return _users.FirstOrDefault(
                u => u.ExternalUserId.Value == externalUserId.Value
            );
        }

        public void Add(User user)
        {
            _users.Add(user);
        }
    }
}
