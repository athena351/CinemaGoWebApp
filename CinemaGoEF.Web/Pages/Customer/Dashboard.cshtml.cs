using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaGoEF.Web.Pages.Customer;

[Authorize(Roles = "Customer")]
public class DashboardModel : PageModel
{
    public void OnGet()
    {
    }
}