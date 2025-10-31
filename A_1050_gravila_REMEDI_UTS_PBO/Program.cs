using System;
using System.Collections.Generic;
using System.Linq;

namespace ManajemenGudang
{
    public abstract class Item
    {
        private int kode;
        private string nama;
        private int stok;

        public int Kode => kode;
        public string Nama
        {
            get => nama;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    nama = value;
                else
                    Console.WriteLine("Nama harus diisi!");
            }
        }
        public int Stok => stok;

        protected Item(int kode, string nama, int stokAwal)
        {
            this.kode = kode;
            this.nama = nama;
            this.stok = stokAwal;
        }

        public void TambahStok(int jumlah)
        {
            if (jumlah > 0)
            {
                stok += jumlah;
                Console.WriteLine($"{jumlah} unit barang masuk. Total stok: {stok}");
            }
            else
            {
                Console.WriteLine("Jumlah harus lebih dari 0.");
            }
        }

        public virtual bool KurangiStok(int jumlah)
        {
            if (jumlah <= 0)
            {
                Console.WriteLine("Jumlah keluar harus lebih dari 0.");
                return false;
            }
            if (jumlah > stok)
            {
                Console.WriteLine("Stok tidak mencukupi!");
                return false;
            }
            stok -= jumlah;
            Console.WriteLine($"{jumlah} unit barang keluar. Sisa stok: {stok}");
            return true;
        }

        public abstract void InfoBarang();
    }

    public class ItemReguler : Item
    {
        public ItemReguler(int kode, string nama, int stokAwal) : base(kode, nama, stokAwal) { }

        public override void InfoBarang()
        {
            Console.WriteLine($"[Barang Umum] Kode: {Kode}, Nama: {Nama}, Stok: {Stok}");
        }
    }

    public class ItemRapuh : Item
    {
        public ItemRapuh(int kode, string nama, int stokAwal) : base(kode, nama, stokAwal) { }

        public override bool KurangiStok(int jumlah)
        {
            if (jumlah > 10)
            {
                Console.WriteLine("Barang mudah pecah! maksimal 10 unit per transaksi.");
                return false;
            }
            return base.KurangiStok(jumlah);
        }

        public override void InfoBarang()
        {
            Console.WriteLine($"[Barang Mudah Pecah] Kode: {Kode}, Nama: {Nama}, Stok: {Stok}");
        }
    }
    public class Aktivitas
    {
        public int KodeBarang { get; }
        public string Jenis { get; }
        public int Jumlah { get; }
        public DateTime Waktu { get; }

        public Aktivitas(int kode, string jenis, int jumlah)
        {
            KodeBarang = kode;
            Jenis = jenis;
            Jumlah = jumlah;
            Waktu = DateTime.Now;
        }

        public void Tampilkan()
        {
            Console.WriteLine($"{Waktu:dd/MM/yyyy HH:mm:ss} | {Jenis} | Barang Kode: {KodeBarang} | Jumlah: {Jumlah}");
        }
    }

    public class Gudang
    {
        private List<Item> daftarItem = new List<Item>();
        private List<Aktivitas> daftarAktivitas = new List<Aktivitas>();

        public void TambahItem()
        {
            Console.WriteLine("\n=== Tambah Barang Baru ===");
            Console.Write("Masukkan kode barang: ");
            int kode = int.Parse(Console.ReadLine());

            if (daftarItem.Any(i => i.Kode == kode))
            {
                Console.WriteLine("Kode barang sudah digunakan.");
                return;
            }

            Console.Write("Masukkan nama barang: ");
            string nama = Console.ReadLine();

            Console.Write("Masukkan stok awal: ");
            int stok = int.Parse(Console.ReadLine());

            Console.Write("Jenis barang (1 = Umum, 2 = Mudah Pecah): ");
            int jenis = int.Parse(Console.ReadLine());

            Item barang = (jenis == 2)
                ? new ItemRapuh(kode, nama, stok)
                : new ItemReguler(kode, nama, stok);

            daftarItem.Add(barang);
            Console.WriteLine("Barang berhasil ditambahkan ke gudang.");
        }

        public void EditNama()
        {
            if (daftarItem.Count == 0)
            {
                Console.WriteLine("Belum ada barang di gudang.");
                return;
            }

            Console.Write("Masukkan kode barang yang ingin diubah: ");
            int kode = int.Parse(Console.ReadLine());
            Item item = daftarItem.FirstOrDefault(i => i.Kode == kode);

            if (item == null)
            {
                Console.WriteLine("Barang tidak ditemukan!");
                return;
            }

            Console.Write("Masukkan nama baru: ");
            string namaBaru = Console.ReadLine();
            item.Nama = namaBaru;
            Console.WriteLine("Nama barang berhasil diperbarui!");
        }

        public void LihatDaftarBarang()
        {
            if (daftarItem.Count == 0)
            {
                Console.WriteLine("Belum ada barang di gudang.");
                return;
            }

            Console.WriteLine("\n=== DAFTAR BARANG ===");
            foreach (var item in daftarItem)
                item.InfoBarang();
        }

        public void ProsesTransaksi()
        {
            if (daftarItem.Count == 0)
            {
                Console.WriteLine("Tidak ada barang untuk transaksi.");
                return;
            }

            Console.Write("Masukkan kode barang: ");
            int kode = int.Parse(Console.ReadLine());
            Item item = daftarItem.FirstOrDefault(i => i.Kode == kode);

            if (item == null)
            {
                Console.WriteLine("Barang tidak ditemukan!");
                return;
            }

            Console.Write("Transaksi (IN/OUT): ");
            string jenis = Console.ReadLine().Trim().ToUpper();

            Console.Write("Masukkan jumlah: ");
            int jumlah = int.Parse(Console.ReadLine());

            bool berhasil = false;

            if (jenis == "IN")
            {
                item.TambahStok(jumlah);
                berhasil = true;
            }
            else if (jenis == "OUT")
            {
                berhasil = item.KurangiStok(jumlah);
            }
            else
            {
                Console.WriteLine("Jenis transaksi tidak valid (gunakan IN atau OUT).");
            }

            if (berhasil)
            {
                daftarAktivitas.Add(new Aktivitas(item.Kode, jenis, jumlah));
                Console.WriteLine("Transaksi berhasil dicatat!");
            }
        }

        public void TampilkanRiwayat()
        {
            if (daftarAktivitas.Count == 0)
            {
                Console.WriteLine("Belum ada riwayat transaksi.");
                return;
            }

            Console.WriteLine("\n=== RIWAYAT TRANSAKSI ===");
            foreach (var a in daftarAktivitas)
                a.Tampilkan();
        }

        public void RingkasanStok()
        {
            if (daftarItem.Count == 0)
            {
                Console.WriteLine("Belum ada barang di gudang.");
                return;
            }

            int totalStok = daftarItem.Sum(i => i.Stok);
            Console.WriteLine($"\nTotal jenis barang: {daftarItem.Count}");
            Console.WriteLine($"Total seluruh stok: {totalStok}");
        }
    }

    public class Program
    {
        static void Main(string[] args)
        {
            Gudang gudang = new Gudang();

            while (true)
            {
                Console.WriteLine("\n=== MENU SISTEM GUDANG ===");
                Console.WriteLine("1. Tambah Barang");
                Console.WriteLine("2. Ubah Nama Barang");
                Console.WriteLine("3. Lihat Daftar Barang");
                Console.WriteLine("4. Transaksi Barang (IN/OUT)");
                Console.WriteLine("5. Lihat Riwayat Transaksi");
                Console.WriteLine("6. Lihat Ringkasan Stok");
                Console.WriteLine("7. Keluar");
                Console.Write("Pilih menu: ");
                string pilihan = Console.ReadLine();

                switch (pilihan)
                {
                    case "1": gudang.TambahItem(); break;
                    case "2": gudang.EditNama(); break;
                    case "3": gudang.LihatDaftarBarang(); break;
                    case "4": gudang.ProsesTransaksi(); break;
                    case "5": gudang.TampilkanRiwayat(); break;
                    case "6": gudang.RingkasanStok(); break;
                    case "7":
                        Console.WriteLine("Terima kasih telah menggunakan sistem ini.");
                        return;
                    default:
                        Console.WriteLine("Pilihan tidak valid. Silakan coba lagi.");
                        break;
                }
            }
        }
    }
}
