using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Enums;
using CinemaGoEF.Core.Models.DTOs.UserDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaGoEF.Web.Pages.SuperAdmin;

[Authorize(Roles = "SuperUser")]
public class UsersModel : PageModel
{
    private readonly IUserService _userService;

    public UsersModel(IUserService userService)
    {
        _userService = userService;
    }

    public ICollection<UserDto> Users { get; set; } = new List<UserDto>();

    public async Task OnGetAsync()
    {
        Users = await _userService.GetAllUsers();
    }

    public async Task<IActionResult> OnPostMakeAdminAsync(int userId)
    {
        await _userService.MakeAdmin(userId);

        TempData["SuccessMessage"] = "User has been promoted to Admin.";

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRemoveAdminAsync(int userId)
    {
        await _userService.RemoveAdmin(userId);

        TempData["SuccessMessage"] = "Admin privileges have been removed.";

        return RedirectToPage();
    }
}