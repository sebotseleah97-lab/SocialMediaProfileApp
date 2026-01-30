using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SocialMediaProfileApp.Models;
using SocialMediaProfileApp.Services;

public class IndexModel : PageModel
{
    private readonly ProfileService _service;

    public UserProfile Profile { get; set; }
    public List<Post> Posts { get; set; }

    public IndexModel(ProfileService service)
    {
        _service = service;
    }

    public void OnGet()
    {
        Profile = _service.GetProfile();
        Posts = _service.GetPosts();
    }

    public IActionResult OnPost()
    {
        // Simple refresh (no DB yet)
        return RedirectToPage();
    }
}
