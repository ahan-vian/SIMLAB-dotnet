using Microsoft.AspNetCore.Identity;

namespace PeminjamanLab.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName {get; set;}
    public string? StudentId {get; set;}
    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    
}