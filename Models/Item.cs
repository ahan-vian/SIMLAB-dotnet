namespace PeminjamanLab.Models;

public class Item
{
    public int Id {get; set;}
    public string? Name {get; set;}
    public string? Description {get; set;}
    public int TotalStock {get; set;}
    public int AvailableStock {get; set;}

    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    
}