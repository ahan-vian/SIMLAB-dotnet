using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PeminjamanLab.Models;
using PeminjamanLab.Data;
using PeminjamanLab.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PeminjamanLab.Enums;
namespace PeminjamanLab.Controllers;

public class HomeController : Controller
{

    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public HomeController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }


    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AdminDashboard()
    {
        var vm = new AdminDashboardVM
        {
            TotalAlat = await _context.Items.CountAsync(),

            JumlahPending = await _context.Borrowings
                .CountAsync(b => b.Status == BorrowingStatus.PendingStatus),

            AlatSedangDipinjam = await _context.Borrowings
                .CountAsync(b => b.Status == BorrowingStatus.ApprovedStatus),

            RecentTransactions = await _context.Borrowings
                .Include(b => b.Item)
                .Include(b => b.User)
                .OrderByDescending(b => b.BorrowDate)
                .Take(5)
                .ToListAsync()
        };
        return View(vm);
    }

    [Authorize]
    public async Task<IActionResult> UserDashboard()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }
        var vm = new UserDashboardVM
        {
            AlatYangSedangDibawa = await _context.Borrowings
                .CountAsync(b =>
                    b.UserId == user.Id &&
                    b.Status == BorrowingStatus.ApprovedStatus),

            TotalPeminjamanSelesai = await _context.Borrowings
                .CountAsync(b =>
                    b.UserId == user.Id &&
                    b.Status == BorrowingStatus.ReturnedStatus),

            MyRecentBorrowings = await _context.Borrowings
                .Where(b => b.UserId == user.Id)
                .Include(b => b.Item)
                .OrderByDescending(b => b.BorrowDate)
                .Take(5)
                .ToListAsync()
        };

        return View(vm);
    }


    public IActionResult Index()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction("AdminDashboard");
            }
            else
            {
                return RedirectToAction("UserDashboard");
            }
        }
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
