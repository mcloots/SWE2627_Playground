using System;
using System.Collections.Generic;
using System.Text;

namespace ITFPulse.Contracts.Users
{
    public record UserResponse(
    Guid Id,
    string ExternalUserId,
    string UserName,
    string Email,
    string DisplayName
);
}
