using System.IO;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Daftar Ending yang pernah dicapai (PlayerPrefs) dan gambar bidikannya (persistentDataPath). Terpisah dari save,
    // jadi tetap ada setelah save dihapus di akhir epilog atau saat Mulai Baru.
    public static class PenyimpanEnding
    {
        public const string Kunci = "TheSending.Ending";

        public static int Muat() => PlayerPrefs.GetInt(Kunci, 0);

        public static void Catat(Ending e)
        {
            PlayerPrefs.SetInt(Kunci, CatatanEnding.Tambah(Muat(), e));
            PlayerPrefs.Save();
        }

        public static string JalurGambar(Ending e) => Path.Combine(Application.persistentDataPath, $"ending-{e}.png");
    }
}
