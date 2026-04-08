using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PeminjamanLab.Models;

namespace PeminjamanLab.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public  ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    public DbSet<Item> Items {get; set;}
    public DbSet<Borrowing> Borrowings {get; set;}
}
