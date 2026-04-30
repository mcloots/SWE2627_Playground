using ITFPulse.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Application.Abstractions.Persistence
{
    public interface IUserRepository
    {
        User? GetByExternalUserId(ExternalUserId externalUserId);
        void Add(User user);
    }
}
