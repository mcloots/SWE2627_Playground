using ITFPulse.Domain.Publishing.Posts;

namespace ITFPulse.Application.Publishing.Posts.PublishPost;

public sealed class PublishPostUseCase
{
    private readonly IPostRepository _posts;

    public PublishPostUseCase(IPostRepository posts)
    {
        _posts = posts;
    }

    public async Task<PublishPostResult> ExecuteAsync(
        PublishPostCommand command,
        CancellationToken cancellationToken = default)
    {
        var authorId = new AuthorId(command.AuthorId);
        var content = new PostContent(command.Content);
        var post = Post.Create(PostId.New(), authorId, content);

        post.Publish();

        await _posts.AddAsync(post, cancellationToken);

        return new PublishPostResult(post.Id);
    }
}
