using PeminjamanLab.Models;

namespace PeminjamanLab.ViewModels;
public class UserDashboardVM
{
    public int AlatYangSedangDibawa {get; set;}
    public int TotalPeminjamanSelesai {get; set;}

    public List<Borrowing> MyRecentBorrowings {get; set;} = new List<Borrowing>();
}