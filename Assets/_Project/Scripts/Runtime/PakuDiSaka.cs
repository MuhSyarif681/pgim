using System;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Satu dari tujuh paku di saka guru (Game Story Malam 3), berukir nama hari. Butuh tang. Aturannya di TujuhPaku (Core);
    // sutradara menangani bunyi dan Sosok Santet setelah salah urutan. Paku yang sudah dicabut hilang, juga setelah save dimuat.
    public class PakuDiSaka : Interaktif
    {
        [SerializeField] Hari hari;
        [SerializeField] GameObject visual;
        [SerializeField] Hud hud;

        public event Action<HasilCabut> Dicabut;

        static bool PunyaTang =>
            GameManager.Instance != null && Inventaris.Punya(GameManager.Instance.State, Inventaris.Tang);

        // M3-6: peringatan sekali saat pertama memegang tang di depan saka; dibersihkan AlurMalam3.Start dan saat subsistem dimuat.
        public static bool PeringatanTampil;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => PeringatanTampil = false;

        public override string Prompt => PunyaTang ? "Cabut paku berukir " + hari : "Coba cabut paku berukir " + hari;

        public override bool BisaDiinteraksi
        {
            get
            {
                var gm = GameManager.Instance;
                return gm != null && gm.State.MalamKe == 3 && gm.State.MediaDitemukan[Kode.M2] && !TujuhPaku.SudahDicabut(gm.State, hari);
            }
        }

        public override void Interaksi()
        {
            if (!PunyaTang)
            {
                hud.Tampilkan("(Raka mencoba mencabut dengan tangan) Wah, keras banget. Nggak bisa pakai tangan kosong.");
                hud.Tampilkan("Kayaknya aku butuh tang. Di gudang mungkin ada.");
                return;
            }
            if (!PeringatanTampil)
            {
                PeringatanTampil = true;
                hud.Tampilkan("Hati-hati. Kalau salah urutan, Ibu yang menanggung sakitnya. Satu kesalahan saja bisa memperparah keadaan Ibu.");
            }
            var hasil = TujuhPaku.Cabut(GameManager.Instance.State, hari);
            if (hasil != HasilCabut.Ditolak) Dicabut?.Invoke(hasil);
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || visual == null) return;
            bool tampak = !TujuhPaku.SudahDicabut(gm.State, hari);
            if (visual.activeSelf != tampak) visual.SetActive(tampak);
        }
    }
}
