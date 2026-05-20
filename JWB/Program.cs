using System;
using System.Collections.Generic;

abstract class PesananKopi
{
    private string namaPelanggan;
    private string nomorAntrian;
    private string menuKopi;

    public PesananKopi(string namaPelanggan, string nomorAntrian,  string menuKopi)
    {
        this.namaPelanggan = namaPelanggan;
        this.nomorAntrian = nomorAntrian;
        this.menuKopi = menuKopi;

    }

    public string NamaPelanggan
    {
        get { return namaPelanggan; }
        set { namaPelanggan = value; }
    }

    public string NomorAntrian
    {
        get { return nomorAntrian; }
        set { nomorAntrian = value; }
    }
    
    public string MenuKopi
    {
        get { return menuKopi; }
        set { menuKopi = value; }
    }

    public void tampilInfo()
    {
        Console.WriteLine($"Nama: {namaPelanggan} | No: {nomorAntrian} | Menu: {menuKopi}");
        Console.WriteLine($"Total: Rp {HitungTotalBayar()}");
    }

    public abstract int HitungTotalBayar();

    class PesananDineIn : PesananKopi
    {
        private int hargaPerCup;
        private int jumlahCup;

        public PesananDineIn(string namaPelanggan, string nomorAntrian, string menuKopi, int jumlahCup, int hargaPerCup): base(namaPelanggan, nomorAntrian, menuKopi)
        {
            this.jumlahCup = jumlahCup;
            this.hargaPerCup = hargaPerCup;
        }
        public override int HitungTotalBayar()
        {
            return jumlahCup * hargaPerCup;
        }

        public int JumlahCup { get { return jumlahCup; } }
    }

    class PesananTakeAway : PesananKopi
    {
        private int hargaPerCup;
        public int biayaKemasan;
        private int jumlahCup;

        public PesananTakeAway(string namaPelanggan, string nomorAntrian, string menuKopi, int jumlahCup, int hargaPerCup, int biayaKemasan) : base(namaPelanggan, nomorAntrian, menuKopi)
        {
            this.jumlahCup = jumlahCup;
            this.hargaPerCup = hargaPerCup;
            this.biayaKemasan = biayaKemasan;
        }
        public override int HitungTotalBayar()
        {
            return (jumlahCup * hargaPerCup) + biayaKemasan;
        }

        public int JumlahCup { get { return jumlahCup; } }
    }

    class RiwayatTransaksi
    {
        private List<string> daftarTransaksi = new List<string>();
        private int nomor = 1;

        public void TambahTransaksi(PesananKopi pesanan, string jenis, int jumlahCup, string tanggal)
        {
            string data = $"{nomor}. {jenis} | {jumlahCup} cup | {tanggal}";
            daftarTransaksi.Add(data);
            nomor++;
        }

        public void CetakRiwayat()
        {
            foreach (string t in daftarTransaksi)
            {
                Console.WriteLine(t);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            PesananTakeAway pesanan1 = new PesananTakeAway("Siti", "A01", "Latte", 2, 25000, 3000);

            RiwayatTransaksi riwayat = new RiwayatTransaksi();
            riwayat.TambahTransaksi(pesanan1, "Take Away", pesanan1.JumlahCup, "11-10-2025");

            pesanan1.tampilInfo();
            riwayat.CetakRiwayat();
        }
    }
}

