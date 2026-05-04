using ITFPulse.Domain.Posts;
using ITFPulse.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace ITFPulse.Infrastructure.Persistence
{
    public static class ITFPulseSeedData
    {
        public static void Seed(ITFPulseDbContext dbContext)
        {
            dbContext.Database.Migrate();

            if (dbContext.Users.Any())
                return;

            var alex = CreateUser(
                Guid.Parse("11111111-1111-1111-1111-111111111111"),
                "seed|alex",
                "alex@itfpulse.local",
                "alex",
                "Alex Morgan");

            var sam = CreateUser(
                Guid.Parse("22222222-2222-2222-2222-222222222222"),
                "seed|sam",
                "sam@itfpulse.local",
                "sam",
                "Sam Rivera");

            var nina = CreateUser(
                Guid.Parse("33333333-3333-3333-3333-333333333333"),
                "seed|nina",
                "nina@itfpulse.local",
                "nina",
                "Nina Chen");

            var kai = CreateUser(
                Guid.Parse("44444444-4444-4444-4444-444444444444"),
                "seed|kai",
                "kai@itfpulse.local",
                "kai",
                "Kai Janssens");

            dbContext.Users.AddRange(alex, sam, nina, kai);

            dbContext.Follows.AddRange(
                new Follow(Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"), alex.Id, sam.Id, DateTimeOffset.UtcNow.AddDays(-5)),
                new Follow(Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2"), alex.Id, nina.Id, DateTimeOffset.UtcNow.AddDays(-4)),
                new Follow(Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa3"), sam.Id, kai.Id, DateTimeOffset.UtcNow.AddDays(-3)),
                new Follow(Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa4"), nina.Id, alex.Id, DateTimeOffset.UtcNow.AddDays(-2)));

            var samPost = CreatePost("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1", sam.Id, "Working on a cleaner dashboard flow for ITF Pulse.");
            var ninaPost = CreatePost("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2", nina.Id, "Trying out a feed layout with optimistic updates in Angular.");
            var kaiPost = CreatePost("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb3", kai.Id, "Backend seed data makes frontend workshops so much easier.");
            var alexPost = CreatePost("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb4", alex.Id, "Preparing a small social slice: posts, follows and a personal feed.");

            dbContext.Posts.AddRange(samPost, ninaPost, kaiPost, alexPost);

            var commentOne = new Comment(
                Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc1"),
                samPost.Id,
                alex.Id,
                new CommentContent("This will be perfect for signals and optimistic updates."),
                DateTimeOffset.UtcNow.AddHours(-8));

            var commentTwo = new Comment(
                Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc2"),
                ninaPost.Id,
                sam.Id,
                new CommentContent("Nice. The feed state stays small and understandable."),
                DateTimeOffset.UtcNow.AddHours(-5));

            dbContext.Comments.AddRange(commentOne, commentTwo);

            dbContext.PostLikes.AddRange(
                PostLike.Create(Guid.Parse("dddddddd-dddd-dddd-dddd-ddddddddddd1"), samPost, alex.Id, DateTimeOffset.UtcNow.AddHours(-7)),
                PostLike.Create(Guid.Parse("dddddddd-dddd-dddd-dddd-ddddddddddd2"), ninaPost, alex.Id, DateTimeOffset.UtcNow.AddHours(-6)),
                PostLike.Create(Guid.Parse("dddddddd-dddd-dddd-dddd-ddddddddddd3"), alexPost, nina.Id, DateTimeOffset.UtcNow.AddHours(-4)));

            dbContext.CommentLikes.AddRange(
                CommentLike.Create(Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee1"), commentOne, sam.Id, DateTimeOffset.UtcNow.AddHours(-6)),
                CommentLike.Create(Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee2"), commentTwo, nina.Id, DateTimeOffset.UtcNow.AddHours(-3)));

            dbContext.SaveChanges();
        }

        private static User CreateUser(
            Guid id,
            string externalUserId,
            string email,
            string userName,
            string displayName)
        {
            var user = new User(
                id,
                new ExternalUserId(externalUserId),
                new UserName(userName),
                new Email(email),
                new DisplayName(displayName));

            user.SetProfile(new Profile(
                Guid.NewGuid(),
                new Bio(string.Empty),
                new ProfilePictureUrl(string.Empty)));

            return user;
        }

        private static Post CreatePost(string id, Guid authorId, string content)
        {
            return new Post(
                Guid.Parse(id),
                authorId,
                new PostContent(content),
                DateTimeOffset.UtcNow.AddHours(-Random.Shared.Next(1, 72)));
        }
    }
}
