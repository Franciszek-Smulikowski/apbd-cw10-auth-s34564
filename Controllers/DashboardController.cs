using System.Security.Claims;
using apbd_cw10_auth_s34564.Data;
using apbd_cw10_auth_s34564.Models;
using apbd_cw10_auth_s34564.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw10_auth_s34564.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly AppDbContext _dbContext;

    public DashboardController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Challenge();
        }

        var notes = await _dbContext.UserNotes
            .Where(note => note.AppUserId == userId)
            .OrderByDescending(note => note.CreatedAt)
            .ToListAsync();

        return View(notes);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateNoteViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!TryGetCurrentUserId(out var userId))
        {
            return Challenge();
        }

        var note = new UserNote
        {
            AppUserId = userId,
            Title = model.Title,
            Content = model.Content,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.UserNotes.Add(note);
        await _dbContext.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool TryGetCurrentUserId(out int userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out userId);
    }
}
