using System;

namespace TheSending.Core
{
    // Efek ketik dialog: berapa huruf yang sudah tampil setelah sekian detik.
    public static class EfekKetik
    {
        public const float HurufPerDetik = 40f;

        public static int HurufTampil(float detik, int panjang) =>
            Math.Max(0, Math.Min(panjang, (int)Math.Floor(detik * HurufPerDetik)));

        public static bool Selesai(float detik, int panjang) => HurufTampil(detik, panjang) >= panjang;
    }
}
