using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PeminjamanLab.Data;
using PeminjamanLab.Models;
using PeminjamanLab.Enums;

namespace PeminjamanLab.Controllers;

[Authorize]
public class BorrowingController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _webHostEnvironment;
    public BorrowingController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _userManager = userManager;
        _webHostEnvironment = webHostEnvironment;
    }

    [HttpGet]
    public async Task<IActionResult> Katalog()
    {
        var items = await _context.Items.Where(u => u.AvailableStock > 0).ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Pinjam(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        var items = await _context.Items.FirstOrDefaultAsync(u => u.Id == id);
        if (items == null)
        {
            return NotFound();
        }
        return View(items);
    }

    [HttpPost]
    public async Task<IActionResult> Pinjam(int itemId, string purpose, DateTime expectedReturnDate)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }
        var borrowing = new Borrowing
        {
            UserId = user.Id,
            ItemId = itemId,
            BorrowDate = DateTime.Now,
            Purpose = purpose,
            ExpectedRetunDate = expectedReturnDate,
            Status = BorrowingStatus.PendingStatus
        };
        _context.Borrowings.Add(borrowing);
        _context.SaveChanges();
        return RedirectToAction("MyHistory");
    }

    public async Task<IActionResult> MyHistory()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }
        var history = await _context.Borrowings.Where(u => u.UserId == user.Id).Include(i => i.Item).OrderByDescending(b => b.BorrowDate).ToListAsync();
        return View(history);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Approval()
    {
        var borrowing = await _context.Borrowings.Include(b => b.Item).Include(b => b.User).OrderBy(b => b.Status == BorrowingStatus.PendingStatus).ThenByDescending(b => b.BorrowDate).ToListAsync();
        if (borrowing == null)
        {
            return NotFound();
        }
        return View(borrowing);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Approve(int id)
    {
        var borrowing = await _context.Borrowings.Include(b => b.Item).FirstOrDefaultAsync(b => b.Id == id);
        if (borrowing == null)
        {
            return NotFound();
        }
        if (borrowing.Status != BorrowingStatus.PendingStatus)
        {
            TempData["Error"] = "Peminjaman ini sudah diproses.";
            return RedirectToAction(nameof(Approval));
        }
        if (borrowing.Item.AvailableStock > 0)
        {
            borrowing.Status = BorrowingStatus.ApprovedStatus;
            borrowing.Item.AvailableStock -= 1;
            _context.Update(borrowing);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Approval));
    }
    [HttpPost]
    public async Task<IActionResult> Reject(int id)
    {
        var borrowing = await _context.Borrowings.FirstOrDefaultAsync(b => b.Id == id);
        if (borrowing == null)
        {
            return NotFound();
        }
        if (borrowing.Status != BorrowingStatus.PendingStatus)
        {
            TempData["Error"] = "Peminjaman ini sudah diproses.";
            return RedirectToAction(nameof(Approval));
        }
        borrowing.Status = BorrowingStatus.RejectedStatus;
        _context.Update(borrowing);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Approval));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmReturn(int id, IFormFile photo)
    {
        var borrowing = await _context.Borrowings.Include(b => b.Item).FirstOrDefaultAsync(b => b.Id == id);
        if (borrowing == null)
        {
            return NotFound();
        }

        if (borrowing.Status != BorrowingStatus.ApprovedStatus)
        {
            TempData["Error"] = "Peminjaman belum disetujui atau sudah dikembalikan.";
            return RedirectToAction(nameof(Approval));
        }
        if (photo != null && photo.Length > 0)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + photo.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await photo.CopyToAsync(fileStream);
            }
            borrowing.ReturnPhotoPath = uniqueFileName;
        }
        borrowing.Status = BorrowingStatus.ApprovedStatus;
        borrowing.ActualRetunDate = DateTime.Now;
        borrowing.Item.AvailableStock += 1;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Approval));
    }
}