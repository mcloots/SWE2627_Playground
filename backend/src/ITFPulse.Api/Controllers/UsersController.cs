using ITFPulse.Application.Users;
using ITFPulse.Contracts.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ITFPulse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly CreateUserFromIdentity _createUserFromIdentity;

        public UsersController(CreateUserFromIdentity createUserFromIdentity)
        {
            _createUserFromIdentity = createUserFromIdentity;
        }

        [HttpPost("from-identity")]
        public ActionResult<UserResponse> CreateFromIdentity(
            CreateUserFromIdentityRequest request)
        {
            var user = _createUserFromIdentity.Execute(request);

            var response = new UserResponse(
                user.Id,
                user.ExternalUserId.Value,
                user.UserName.Value,
                user.Email.Value
            );

            return Ok(response);
        }
    }
}

