using System;
using System.Collections.Generic;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace Mohamad_Madanul_Fawaid_2004_D_UTSPBO_F
{
    public abstract class PinjamBuku
    {
        //private string namaAnggota { get; set; }
        //private string idAnggota { get; set; }
        //private string judulBuku { get; set; }

        public string namaAnggota { get; set; }
        public string idAnggota { get; set; }
        public string judulBuku { get; set; }

        public virtual void hitungBiayaPinjam()
        {
           
        }

        public void tampilInfo()
        {
            Console.WriteLine($"Anggota: {namaAnggota} || ID: {idAnggota} || Buku: {judulBuku}");
        }
    }

    public class BukuLeguler : PinjamBuku
    {
        public int BiayaPerHari;
        public int lamaHari;

        //public BukuLeguler(string namaAnggota, string idAnggota, string judulBuku, int BiayaPerhari, int lamaHari) : base(string namaAnggota, string idAnggota, string judulBuku)
        //{ 
        //    namaAnggota = namaAnggota; 
        //    idAnggota = idAnggota; 
        //    judulBuku = judulBuku; 
        //}

        public override void hitungBiayaPinjam()
        {
            Console.WriteLine($"total: {lamaHari * BiayaPerHari}");
        }
    }
    public class BukuReferensi : PinjamBuku
    {
        public int BiayaPerHari;
        public int lamaHari;
        public int biayaAsuransi;

        //public BukuReferensi(string namaAnggota, string idAnggota, string judulBuku, int BiayaPerhari, int lamaHari) : base(string namaAnggota, string idAnggota, string judulBuku)
        //{ 
        //    namaAnggota = namaAnggota; 
        //    idAnggota = idAnggota; 
        //    judulBuku = judulBuku; 
        //}

        public override void hitungBiayaPinjam()
        {
           Console.WriteLine($"total: {lamaHari * BiayaPerHari + biayaAsuransi}");
        }
    }

    //public class riwayat : PinjamBuku
    //{
    //    public void tambahpinjam()
    //    {

    //    }

    //    public void cetakriwayat()
    //    {
    //        Console.WriteLine()
    //    }
    //}

    public class program
    {
        static void Main()
        {
            BukuReferensi buku1 = new BukuReferensi();
            buku1.namaAnggota = "joko";
            buku1.idAnggota = "A102";
            buku1.judulBuku = "Ensiklopedia";
            buku1.tampilInfo();
            buku1.BiayaPerHari = 20000;
            buku1.lamaHari = 2;
            buku1.biayaAsuransi = 10000;
            buku1.hitungBiayaPinjam();
            Console.WriteLine();
            BukuLeguler buku2 = new BukuLeguler();
            buku2.namaAnggota = "wowo";
            buku2.idAnggota = "G202";
            buku2.judulBuku = "TEKNIK MENANAM SAWIT";
            buku2.tampilInfo();
            buku2.BiayaPerHari = 10000;
            buku2.lamaHari = 6;
            buku2.hitungBiayaPinjam();

        }
    }
}
