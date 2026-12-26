using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserHub.Web.Models;
using UserHub.Web.ViewModels;

namespace UserHub.Web.Controllers;

[Authorize]
public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public UsersController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // GET: /Users
    [HttpGet]
    public async Task<IActionResult> Index(string? sortOrder)
    {
        var query = _userManager.Users.AsNoTracking();

        query = sortOrder switch
        {
            "last_login_asc" => query.OrderBy(u => u.LastLoginAt),
            "name_asc" => query.OrderBy(u => u.FullName),
            "name_desc" => query.OrderByDescending(u => u.FullName),
            _ => query.OrderByDescending(u => u.LastLoginAt).ThenByDescending(u => u.CreatedAt)
        };

        var users = await query
            .Select(u => new UserListItemViewModel
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
                Status = u.Status.ToString(),
                LastLoginAt = u.LastLoginAt,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        ViewData["CurrentSort"] = sortOrder;
        return View(users);
    }

    // POST: /Users/Block
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Block([FromForm] List<string> selectedUserIds)
    {
        if (selectedUserIds == null || selectedUserIds.Count == 0)
        {
            TempData["Error"] = "Please select at least one user.";
            return RedirectToAction(nameof(Index));
        }

        var currentUserId = _userManager.GetUserId(User);
        var users = await _userManager.Users
            .Where(u => selectedUserIds.Contains(u.Id))
            .ToListAsync();

        bool selfAffected = false;

        foreach (var user in users)
        {
            user.Status = UserStatus.Blocked;
            await _userManager.UpdateSecurityStampAsync(user); // Force logout on next request
            await _userManager.UpdateAsync(user);

            if (user.Id == currentUserId)
                selfAffected = true;
        }

        if (selfAffected)
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        TempData["Success"] = $"{users.Count} user(s) blocked successfully.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Users/Unblock
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unblock([FromForm] List<string> selectedUserIds)
    {
        if (selectedUserIds == null || selectedUserIds.Count == 0)
        {
            TempData["Error"] = "Please select at least one user.";
            return RedirectToAction(nameof(Index));
        }

        var users = await _userManager.Users
            .Where(u => selectedUserIds.Contains(u.Id))
            .ToListAsync();

        foreach (var user in users)
        {
            user.Status = user.EmailConfirmed ? UserStatus.Active : UserStatus.Unverified;
            await _userManager.UpdateAsync(user);
        }

        TempData["Success"] = $"{users.Count} user(s) unblocked successfully.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Users/Delete (Hard Delete)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete([FromForm] List<string> selectedUserIds)
    {
        if (selectedUserIds == null || selectedUserIds.Count == 0)
        {
            TempData["Error"] = "Please select at least one user.";
            return RedirectToAction(nameof(Index));
        }

        var currentUserId = _userManager.GetUserId(User);
        var users = await _userManager.Users
            .Where(u => selectedUserIds.Contains(u.Id))
            .ToListAsync();

        bool selfDeleted = false;

        foreach (var user in users)
        {
            if (user.Id == currentUserId)
                selfDeleted = true;

            await _userManager.DeleteAsync(user); // Hard delete from AspNetUsers
        }

        if (selfDeleted)
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        TempData["Success"] = $"{users.Count} user(s) permanently deleted.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Users/DeleteUnverified
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUnverified()
    {
        var currentUserId = _userManager.GetUserId(User);
        var unverifiedUsers = await _userManager.Users
            .Where(u => u.Status == UserStatus.Unverified || !u.EmailConfirmed)
            .ToListAsync();

        if (unverifiedUsers.Count == 0)
        {
            TempData["Info"] = "No unverified users found.";
            return RedirectToAction(nameof(Index));
        }

        bool selfDeleted = false;

        foreach (var user in unverifiedUsers)
        {
            if (user.Id == currentUserId)
                selfDeleted = true;

            await _userManager.DeleteAsync(user);
        }

        if (selfDeleted)
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        TempData["Success"] = $"{unverifiedUsers.Count} unverified user(s) deleted.";
        return RedirectToAction(nameof(Index));
    }
}