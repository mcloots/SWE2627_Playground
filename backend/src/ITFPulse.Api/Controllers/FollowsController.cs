using ITFPulse.Application.Follows;
using ITFPulse.Application.Users;
using ITFPulse.Contracts.Follows;
using Microsoft.AspNetCore.Mvc;

namespace ITFPulse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FollowsController : ControllerBase
    {
        private readonly FollowUser _followUser;
        private readonly UnfollowUser _unfollowUser;
        private readonly GetFollowing _getFollowing;
        private readonly GetUsersByIds _getUsersByIds;

        public FollowsController(
            FollowUser followUser,
            UnfollowUser unfollowUser,
            GetFollowing getFollowing,
            GetUsersByIds getUsersByIds)
        {
            _followUser = followUser;
            _unfollowUser = unfollowUser;
            _getFollowing = getFollowing;
            _getUsersByIds = getUsersByIds;
        }

        [HttpGet("{followerId:guid}")]
        public ActionResult<IReadOnlyCollection<FollowResponse>> GetFollowing(Guid followerId)
        {
            var follows = _getFollowing.Execute(followerId);
            return Ok(Map(follows));
        }

        [HttpPost]
        public ActionResult<FollowResponse> Create(ITFPulse.Contracts.Follows.FollowUserRequest request)
        {
            var follow = _followUser.Execute(new ITFPulse.Application.Follows.FollowUserRequest(
                request.FollowerId,
                request.FollowedId));

            return Ok(Map([follow]).Single());
        }

        [HttpDelete]
        public IActionResult Delete(ITFPulse.Contracts.Follows.FollowUserRequest request)
        {
            _unfollowUser.Execute(new UnfollowUserRequest(request.FollowerId, request.FollowedId));
            return NoContent();
        }

        private IReadOnlyCollection<FollowResponse> Map(IReadOnlyCollection<ITFPulse.Domain.Users.Follow> follows)
        {
            var usersById = _getUsersByIds
                .Execute(follows.Select(follow => follow.FollowedId).Distinct().ToList())
                .ToDictionary(user => user.Id);

            return follows.Select(follow =>
            {
                var followed = usersById[follow.FollowedId];

                return new FollowResponse(
                    follow.Id,
                    follow.FollowerId,
                    follow.FollowedId,
                    followed.UserName.Value,
                    followed.DisplayName.Value,
                    follow.CreatedAt);
            }).ToList();
        }
    }
}
