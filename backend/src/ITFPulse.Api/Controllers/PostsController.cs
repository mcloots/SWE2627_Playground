using ITFPulse.Application.Publishing.Posts.PublishPost;
using ITFPulse.Contracts.Publishing;
using Microsoft.AspNetCore.Mvc;

namespace ITFPulse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public sealed class PostsController : ControllerBase
{
    private readonly PublishPostUseCase _publishPost;

    public PostsController(PublishPostUseCase publishPost)
    {
        _publishPost = publishPost;
    }

    [HttpPost]
    public async Task<ActionResult<PublishPostResponse>> Publish(
        PublishPostRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var command = new PublishPostCommand(request.AuthorId, request.Content);
            var result = await _publishPost.ExecuteAsync(command, cancellationToken);
            var response = new PublishPostResponse(result.PostId);

            return CreatedAtAction(nameof(Publish), new { id = response.PostId }, response);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
    }
}
