using ITFPulse.Domain.Publishing.Posts;
using ITFPulse.Domain.Publishing.Posts.Events;

namespace ITFPulse.Domain.Tests.Publishing.Posts;

public sealed class PostTests
{
    [Fact]
    public void Post_content_cannot_be_empty()
    {
        Assert.Throws<ArgumentException>(() => new PostContent(" "));
    }

    [Fact]
    public void Post_content_trims_value()
    {
        var content = new PostContent("  Class reminder  ");

        Assert.Equal("Class reminder", content.Value);
    }

    [Fact]
    public void Comment_text_cannot_be_empty()
    {
        Assert.Throws<ArgumentException>(() => new CommentText(" "));
    }

    [Fact]
    public void Publishing_post_marks_post_published_and_raises_post_published()
    {
        var post = CreatePost();

        post.Publish();

        Assert.True(post.IsPublished);
        Assert.NotNull(post.PublishedAt);
        Assert.Contains(post.DomainEvents, domainEvent => domainEvent is PostPublished);
    }

    [Fact]
    public void Publishing_post_twice_does_not_raise_duplicate_event()
    {
        var post = CreatePost();

        post.Publish();
        post.Publish();

        Assert.Single(post.DomainEvents);
    }

    [Fact]
    public void Post_keeps_author_and_content()
    {
        var authorId = AuthorId.New();
        var content = new PostContent("Class reminder");

        var post = Post.Create(PostId.New(), authorId, content);

        Assert.Equal(authorId, post.AuthorId);
        Assert.Equal(content, post.Content);
    }

    [Fact]
    public void Person_can_like_post_only_once()
    {
        var post = CreatePost();
        var authorId = AuthorId.New();

        post.LikeBy(authorId);

        Assert.Throws<InvalidOperationException>(() => post.LikeBy(authorId));
        Assert.Single(post.Likes);
    }

    private static Post CreatePost()
        => Post.Create(PostId.New(), AuthorId.New(), new PostContent("Class reminder"));
}
