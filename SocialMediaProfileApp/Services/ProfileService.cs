using SocialMediaProfileApp.Models;

namespace SocialMediaProfileApp.Services
{
    public class ProfileService
    {
        public UserProfile GetProfile() => new()
        {
            Name = "Name = \"CapeNexis Student\",\r\n",
            Bio = "Learning coding • Dreaming big 💜",
            ImageUrl = "/images/profile.png"
        };

        public List<Post> GetPosts() => new()
        {
            new Post { Content = "Hello world! My first post 🎉", Likes = 3 },
            new Post { Content = "Building my first Razor Pages app 💻", Likes = 5 }
        };
    }
}
