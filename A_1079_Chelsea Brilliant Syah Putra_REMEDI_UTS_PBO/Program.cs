using System;
using System.Collections.Generic;
using System.IO;

abstract class Barang
{
    private string kode;
    private string nama;
    private int stok;

    public string Kode { get { return kode; } }
    public string Nama
    {
        get { return nama; }
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new Exception("Nama tidak boleh kosong!");
            nama = value;
        }
    }
    public int Stok { get { return stok; } protected set { stok = value; } }

    public Barang(string kode, string nama, int stokAwal)
    {
        this.kode = kode;
        this.nama = nama;
        this.stok = stokAwal >= 0 ? stokAwal : 0;
    }

    public void TambahStok(int jumlah, List<string> riwayat)
    {
        if (jumlah <= 0)
        {
            Console.WriteLine("Jumlah harus lebih dari 0!");
            return;
        }
        stok += jumlah;
        riwayat.Add($"[IN] {DateTime.Now:dd/MM/yyyy HH:mm} - {kode} - {nama} +{jumlah} unit");
        Console.WriteLine($"Stok {nama} berhasil ditambah {jumlah}.");
    }

    public abstract void KurangiStok(int jumlah, List<string> riwayat);

    public override string ToString()
    {
        return $"{kode} - {nama} | Stok: {stok}";
    }

    public abstract string GetJenis();
}

class BarangUmum : Barang
{
    public BarangUmum(string kode, string nama, int stokAwal)
        : base(kode, nama, stokAwal) { }

    public override void KurangiStok(int jumlah, List<string> riwayat)
    {
        if (jumlah <= 0)
        {
            Console.WriteLine("Jumlah harus lebih dari 0!");
            return;
        }

        if (jumlah > Stok)
        {
            Console.WriteLine("Stok tidak cukup!");
            return;
        }

        Stok -= jumlah;
        riwayat.Add($"[OUT] {DateTime.Now:dd/MM/yyyy HH:mm} - {Kode} - {Nama} -{jumlah} unit");
        Console.WriteLine($"Berhasil mengurangi stok {Nama} sebanyak {jumlah}.");
    }

    public override string GetJenis()
    {
        return "Barang Umum";
    }
}

class BarangMudahPecah : Barang
{
    public BarangMudahPecah(string kode, string nama, int stokAwal)
        : base(kode, nama, stokAwal) { }

    public override void KurangiStok(int jumlah, List<string> riwayat)
    {
        if (jumlah <= 0)
        {
            Console.WriteLine("Jumlah harus lebih dari 0!");
            return;
        }

        if (jumlah > 10)
        {
            Console.WriteLine("Barang Mudah Pecah maksimal keluar 10 unit per transaksi!");
            return;
        }

        if (jumlah > Stok)
        {
            Console.WriteLine("Stok tidak cukup!");
            return;
        }

        Stok -= jumlah;
        riwayat.Add($"[OUT] {DateTime.Now:dd/MM/yyyy HH:mm} - {Kode} - {Nama} -{jumlah} unit");
        Console.WriteLine($"Barang Mudah Pecah {Nama} dikurangi sebanyak {jumlah}.");
    }

    public override string GetJenis()
    {
        return "Barang Mudah Pecah";
    }
}

class Gudang
{
    private List<Barang> daftarBarang = new List<Barang>();
    private List<string> riwayatTransaksi = new List<string>();

    public void TambahBarang(Barang barang)
    {
        daftarBarang.Add(barang);
        Console.WriteLine("Barang berhasil ditambahkan ke gudang.");
    }

    public void UbahNamaBarang(string kode)
    {
        Barang barang = CariBarang(kode);
        if (barang != null)
        {
            Console.Write("Nama baru: ");
            string namaBaru = Console.ReadLine();
            try
            {
                barang.Nama = namaBaru;
                Console.WriteLine("Nama barang berhasil diubah!");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
        else
        {
            Console.WriteLine("Barang tidak ditemukan!");
        }
    }

    public void TampilkanBarang()
    {
        Console.WriteLine("\n--- Daftar Barang di Gudang ---");
        if (daftarBarang.Count == 0)
        {
            Console.WriteLine("Belum ada barang di gudang.");
            return;
        }
        foreach (var b in daftarBarang)
        {
            Console.WriteLine($"{b} | Jenis: {b.GetJenis()}");
        }
    }

    public void TampilkanRingkasanStok()
    {
        Console.WriteLine("\n--- Ringkasan Stok Warehouse ---");
        if (daftarBarang.Count == 0)
        {
            Console.WriteLine("Belum ada barang di gudang.");
            return;
        }

        int totalBarang = daftarBarang.Count;
        int totalStok = 0;
        int barangUmum = 0;
        int barangMudahPecah = 0;

        foreach (var b in daftarBarang)
        {
            totalStok += b.Stok;
            if (b is BarangUmum)
                barangUmum++;
            else if (b is BarangMudahPecah)
                barangMudahPecah++;
        }

        Console.WriteLine($"Total Jenis Barang: {totalBarang}");
        Console.WriteLine($"Total Stok Keseluruhan: {totalStok} unit");
        Console.WriteLine($"Barang Umum: {barangUmum} jenis");
        Console.WriteLine($"Barang Mudah Pecah: {barangMudahPecah} jenis");
    }

    public void TampilkanRiwayat()
    {
        Console.WriteLine("\n--- Riwayat Transaksi ---");
        if (riwayatTransaksi.Count == 0)
        {
            Console.WriteLine("Belum ada transaksi.");
            return;
        }
        foreach (var r in riwayatTransaksi)
        {
            Console.WriteLine(r);
        }
    }

    public void SimpanData()
    {
        try
        {
            using (StreamWriter sw = new StreamWriter("data_barang.txt"))
            {
                foreach (var b in daftarBarang)
                {
                    string jenis = b is BarangUmum ? "Umum" : "MudahPecah";
                    sw.WriteLine($"{b.Kode}|{b.Nama}|{b.Stok}|{jenis}");
                }
            }
            Console.WriteLine("Data barang berhasil disimpan ke file data_barang.txt");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Gagal menyimpan data: {e.Message}");
        }
    }

    public Barang CariBarang(string kode)
    {
        foreach (var b in daftarBarang)
        {
            if (b.Kode == kode)
                return b;
        }
        return null;
    }

    public List<string> GetRiwayat()
    {
        return riwayatTransaksi;
    }
}

class Program
{
    static void Main()
    {
        Gudang gudang = new Gudang();
        bool jalan = true;

        while (jalan)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("   SISTEM MANAJEMEN WAREHOUSE");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Tambah Barang");
            Console.WriteLine("2. Ubah Nama Barang");
            Console.WriteLine("3. Barang Masuk (IN)");
            Console.WriteLine("4. Barang Keluar (OUT)");
            Console.WriteLine("5. Lihat Daftar Barang");
            Console.WriteLine("6. Lihat Ringkasan Stok");
            Console.WriteLine("7. Lihat Riwayat Transaksi");
            Console.WriteLine("8. Simpan Data Barang");
            Console.WriteLine("9. Keluar");
            Console.WriteLine("========================================");
            Console.Write("Pilih menu: ");
            string pilih = Console.ReadLine();

            switch (pilih)
            {
                case "1":
                    Console.WriteLine("\n--- Tambah Barang ---");
                    Console.Write("Kode Barang: ");
                    string kode = Console.ReadLine();
                    Console.Write("Nama Barang: ");
                    string nama = Console.ReadLine();
                    Console.Write("Stok Awal: ");
                    int stokAwal = int.Parse(Console.ReadLine());
                    Console.Write("Jenis (1=Umum, 2=Mudah Pecah): ");
                    string jenis = Console.ReadLine();

                    if (jenis == "2")
                        gudang.TambahBarang(new BarangMudahPecah(kode, nama, stokAwal));
                    else
                        gudang.TambahBarang(new BarangUmum(kode, nama, stokAwal));
                    break;

                case "2":
                    Console.WriteLine("\n--- Ubah Nama Barang ---");
                    Console.Write("Kode Barang: ");
                    kode = Console.ReadLine();
                    gudang.UbahNamaBarang(kode);
                    break;

                case "3":
                    Console.WriteLine("\n--- Barang Masuk (IN) ---");
                    Console.Write("Kode Barang: ");
                    kode = Console.ReadLine();
                    Barang barangIn = gudang.CariBarang(kode);
                    if (barangIn != null)
                    {
                        Console.Write("Jumlah Masuk: ");
                        int jmlIn = int.Parse(Console.ReadLine());
                        barangIn.TambahStok(jmlIn, gudang.GetRiwayat());
                    }
                    else
                        Console.WriteLine("Barang tidak ditemukan!");
                    break;

                case "4":
                    Console.WriteLine("\n--- Barang Keluar (OUT) ---");
                    Console.Write("Kode Barang: ");
                    kode = Console.ReadLine();
                    Barang barangOut = gudang.CariBarang(kode);
                    if (barangOut != null)
                    {
                        Console.Write("Jumlah Keluar: ");
                        int jmlOut = int.Parse(Console.ReadLine());
                        barangOut.KurangiStok(jmlOut, gudang.GetRiwayat());
                    }
                    else
                        Console.WriteLine("Barang tidak ditemukan!");
                    break;

                case "5":
                    gudang.TampilkanBarang();
                    break;

                case "6":
                    gudang.TampilkanRingkasanStok();
                    break;

                case "7":
                    gudang.TampilkanRiwayat();
                    break;

                case "8":
                    gudang.SimpanData();
                    break;

                case "9":
                    jalan = false;
                    Console.WriteLine("\nTerima kasih! Program selesai.");
                    break;

                default:
                    Console.WriteLine("Menu tidak valid!");
                    break;
            }
        }
    }
}