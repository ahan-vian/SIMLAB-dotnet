using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PeminjamanLab.Enums;

namespace PeminjamanLab.Models;

public class Borrowing
{
    public int Id{get; set;}
    public string? UserId{get; set;}
    [ForeignKey("UserId")]
    public ApplicationUser User{get; set;} = null!;
    public int ItemId{get; set;}
    [ForeignKey("ItemId")]
    public Item Item{get; set;} = null!;
    [Required]
    public string? Purpose{get; set;}
    [Required]
    public DateTime BorrowDate{get; set;}
    [Required]
    public DateTime ExpectedRetunDate{get; set;}
    public DateTime? ActualRetunDate{get; set;}
    public BorrowingStatus Status {get; set;} = BorrowingStatus.PendingStatus;
    public string? ReturnPhotoPath {get; set;}

}