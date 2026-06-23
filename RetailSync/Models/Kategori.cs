// ============================================================
//  MATERI: ENKAPSULASI + POLIMORFISME (Overloading)
//  FILE  : Kategori.cs
//  TOPIK : - Enkapsulasi properti dengan validasi
//          - Overloading constructor (2 versi)
//          - Overloading method deskripsi
// ============================================================

using System;

namespace RetailSync.Models
{
    /// Kategori produk — menerapkan enkapsulasi dan overloading constructor.
    public class Kategori
    {
        // ENKAPSULASI — field private, akses via property
        private int    _idKategori;
        private string _namaKategori;
        private string _deskripsi;
        private bool   _isAktif;

        public int IdKategori
        {
            get => _idKategori;
            private set
            {
                if (value < 0) throw new ArgumentException("IdKategori tidak boleh negatif.");
                _idKategori = value;
            }
        }

        public string NamaKategori
        {
            get => _namaKategori;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nama kategori tidak boleh kosong.");
                _namaKategori = value.Trim();
            }
        }

        public string Deskripsi
        {
            get => _deskripsi;
            set => _deskripsi = value ?? string.Empty;
        }

        public bool IsAktif
        {
            get => _isAktif;
            private set => _isAktif = value;
        }

        // OVERLOADING CONSTRUCTOR — versi 1: lengkap
        public Kategori(int id, string namaKategori, string deskripsi, bool isAktif = true)
        {
            IdKategori    = id;
            NamaKategori  = namaKategori;
            Deskripsi     = deskripsi;
            IsAktif       = isAktif;
        }

        // OVERLOADING CONSTRUCTOR — versi 2: tanpa deskripsi
        public Kategori(int id, string namaKategori)
            : this(id, namaKategori, deskripsi: string.Empty)
        { }

        // OVERLOADING CONSTRUCTOR — versi 3: hanya nama (untuk kategori baru draft)
        public Kategori(string namaKategori)
            : this(id: 0, namaKategori)
        { }

        // ENKAPSULASI — method mengontrol perubahan status
        public void Aktifkan()   => IsAktif = true;
        public void Nonaktifkan() => IsAktif = false;

        // OVERLOADING METHOD — GetInfo() tanpa parameter
        public string GetInfo() => $"[{IdKategori}] {NamaKategori} ({(IsAktif ? "Aktif" : "Nonaktif")})";

        // OVERLOADING METHOD — GetInfo(bool) dengan parameter: tampilkan deskripsi atau tidak
        public string GetInfo(bool tampilDeskripsi)
            => tampilDeskripsi
               ? $"{GetInfo()} — {Deskripsi}"
               : GetInfo();

        public override string ToString() => GetInfo();
    }
}
