# 🔬 SIMLAB - Sistem Manajemen Peminjaman Laboratorium

![.NET Core](https://img.shields.io/badge/.NET%208-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap_5-563D7C?style=for-the-badge&logo=bootstrap&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC292B?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)

SIMLAB adalah aplikasi web komprehensif yang dikembangkan untuk mendigitalkan dan mengotomatisasi proses peminjaman inventaris alat di Laboratorium Teknik Fisika. Dibangun menggunakan arsitektur **ASP.NET Core MVC**, sistem ini memastikan pelacakan stok alat secara *real-time*, memisahkan hak akses secara aman, dan mendokumentasikan bukti pengembalian.

## ✨ Fitur Utama

Aplikasi ini memisahkan logika bisnis menjadi dua peran utama (Role-Based Access Control):

### 🛡️ Modul Admin (Laboran/Asisten)
- **Dashboard Analitik:** Pantauan *real-time* untuk total inventaris, antrean persetujuan, dan alat yang sedang dipinjam.
- **Manajemen Inventaris (CRUD):** Tambah, edit, lihat detail, dan hapus data alat laboratorium dengan validasi stok ketat.
- **Sistem Persetujuan (Approval):** Admin dapat menyetujui atau menolak pengajuan pinjaman dari mahasiswa. Penyetujuan akan otomatis memotong ketersediaan stok fisik alat (`AvailableStock`).
- **Verifikasi Pengembalian:** Konfirmasi pengembalian alat yang diwajibkan menyertakan unggahan **Foto Bukti Fisik** untuk memastikan alat kembali dalam kondisi baik. Stok otomatis bertambah kembali setelah dikonfirmasi.

### 🎓 Modul Mahasiswa (User)
- **Dashboard Personal:** Ringkasan jumlah alat yang sedang dipinjam dan total riwayat peminjaman yang telah selesai.
- **Katalog Alat Dinamis:** Menampilkan daftar alat lab yang tersedia. Alat dengan stok kosong tidak dapat diajukan.
- **Form Pengajuan Peminjaman:** Mahasiswa dapat mengajukan alat dengan mengisi tujuan penggunaan dan rencana tanggal pengembalian.
- **Riwayat Transaksi:** Pelacakan status pengajuan secara mandiri (Pending, Approved, Returned, atau Rejected).

## 🛠️ Teknologi yang Digunakan

- **Backend:** C#, ASP.NET Core 8 MVC
- **Frontend:** HTML5, CSS3, Bootstrap 5, Razor Views
- **Database:** Microsoft SQL Server
- **ORM:** Entity Framework Core (Code-First Approach)
- **Keamanan:** ASP.NET Core Identity (Authentication & Authorization)