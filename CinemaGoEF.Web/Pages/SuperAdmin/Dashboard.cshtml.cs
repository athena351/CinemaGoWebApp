using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaGoEF.Web.Pages.SuperAdmin;

[Authorize(Roles = "SuperUser")]
public class DashboardModel : PageModel
{
    public void OnGet()
    {
    }
}