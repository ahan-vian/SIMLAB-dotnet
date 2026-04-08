using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PeminjamanLab.Data;
using PeminjamanLab.Models;

namespace PeminjamanLab.Controllers;

[Authorize(Roles = "Admin")]
public class ItemController : Controller
{
    private readonly ApplicationDbContext _contex;
    public ItemController(ApplicationDbContext context)
    {
        _contex = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await _contex.Items.ToListAsync();
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Item item)
    {
        if (ModelState.IsValid)
        {
            item.AvailableStock = item.TotalStock;
            _contex.Add(item);
            _contex.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(item);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        var item = await _contex.Items.FirstOrDefaultAsync(m => m.Id == id);
        if (item == null)
        {
            return NotFound();
        }
        return View(item);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        var item = await _contex.Items.FirstOrDefaultAsync(m => m.Id == id);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Item item)
    {
        if (id != item.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(item);

        // var itemFromDb = await _contex.Items
        //     .AsNoTracking()
        //     .FirstOrDefaultAsync(i => i.Id == id);

        // if (itemFromDb == null)
        //     return NotFound();
        // int sedangDipinjam =
        //     itemFromDb.TotalStock - itemFromDb.AvailableStock;

        // item.AvailableStock = item.TotalStock - sedangDipinjam;

        if (item.AvailableStock > item.TotalStock)
        {
            ModelState.AddModelError("", "Stok tersedia tidak boleh lebih besar dari total stok fisik.");
            return View(item);
        }

        if (item.AvailableStock < 0)
        {
            ModelState.AddModelError("",
                "Total stok tidak boleh lebih kecil dari jumlah alat yang sedang dipinjam.");
            return View(item);
        }

        try
        {
            _contex.Update(item);
            await _contex.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw;
        }

        return RedirectToAction(nameof(Index));
    }


    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var item = await _contex.Items
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        return View(item);
    }
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _contex.Items.FindAsync(id);

        if (item == null)
        {
            return NotFound();
        }

        _contex.Items.Remove(item);
        await _contex.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}