namespace TheSending.Core
{
    // Daftar ending yang pernah dicapai, disimpan sebagai bitmask (bit = 1 << (int)Ending).
    public static class CatatanEnding
    {
        public const int JumlahEnding = 4;
        public static readonly Ending[] Urutan = { Ending.Sejati, Ending.Fitnah, Ending.BalasDendam, Ending.Terlambat };

        public static int Tambah(int catatan, Ending e) => e == Ending.Belum ? catatan : catatan | (1 << (int)e);

        public static bool Sudah(int catatan, Ending e) => e != Ending.Belum && (catatan & (1 << (int)e)) != 0;

        public static int Jumlah(int catatan)
        {
            int n = 0;
            foreach (var e in Urutan) if (Sudah(catatan, e)) n++;
            return n;
        }

        public static string Judul(Ending e) => e switch
        {
            Ending.Sejati => "Ending Sejati",
            Ending.Fitnah => "Ending Fitnah",
            Ending.BalasDendam => "Ending Balas Dendam",
            Ending.Terlambat => "Ending Terlambat",
            _ => "",
        };

        public static string Subjudul(Ending e) => e switch
        {
            Ending.Sejati => "Terang",
            Ending.Fitnah => "Api",
            Ending.BalasDendam => "Santet Balik",
            Ending.Terlambat => "Malam Ketujuh",
            _ => "",
        };
    }
}
