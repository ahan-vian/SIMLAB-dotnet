using PeminjamanLab.Models;

namespace PeminjamanLab.ViewModels;

public class AdminDashboardVM
{
    public int TotalAlat {get; set;}
    public int JumlahPending {get; set;}
    public int AlatSedangDipinjam {get; set;}
    public List<Borrowing> RecentTransactions{get; set;} = new List<Borrowing>();

}