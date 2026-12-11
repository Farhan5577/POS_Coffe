# POSCoffe — Minimalist Coffee Shop Point of Sale

Aplikasi Point of Sale (POS) bergaya coffee shop minimalis berbasis **ASP.NET Core 10 MVC**, **Entity Framework Core**, **ASP.NET Core Identity**, dan **SQL Server (LocalDB)** dengan pemisahan hak akses **Cashier** dan **Admin**.

## Fitur MVP
- **Login-First & Role-Based Access (`Account`)**:
  - Pengguna wajib login sebelum mengakses aplikasi.
  - Setelah login, pengguna langsung diarahkan ke halaman **Kasir (POS)** berisi daftar produk.
  - Tombol **Demo Login 1-Klik** tersedia untuk mencoba role **Cashier** maupun **Admin**.
- **Kasir Interaktif (`Pos`)** *(Admin & Cashier)*:
  - Filter kategori, pencarian menu, keranjang pesanan *real-time*, input **Nama Pemesan**, dan validasi harga/HPP langsung di server.
- **Riwayat Transaksi & Struk (`Orders`)** *(Admin & Cashier)*:
  - Cek daftar pesanan berdasarkan status (`Paid`, `Pending`, `Cancel`) atau cari berdasarkan **Nama Pemesan** / nama kasir.
  - Pelunasan/pembatalan tagihan `Pending` dan cetak struk (`window.print()`).
- **Dashboard Admin (`Admin`)** *(Khusus Admin)*:
  - Laporan **Laba Rugi** (Total Pendapatan, Total Modal/HPP, Laba Kotor, Margin %, dan rata-rata order) untuk periode 7, 14, atau 30 hari.
  - **Grafik Penjualan & Laba Harian** interaktif (canvas chart) serta rincian Laba Rugi per produk.
- **Manajemen Kategori & Menu (`Categories`, `Products`)** *(Khusus Admin)*:
  - CRUD lengkap termasuk **Harga Jual**, **Harga Modal (HPP)**, upload foto, dan toggle status aktif/habis.

## Akun Demo (Auto-Seed)
- **Kasir**: `kasir@poscoffe.local` / `Kasir123`
- **Admin**: `admin@poscoffe.local` / `Admin123`

## Cara Menjalankan
```bash
dotnet restore
dotnet run
```
Akses aplikasi melalui URL lokal yang tampil di terminal.
