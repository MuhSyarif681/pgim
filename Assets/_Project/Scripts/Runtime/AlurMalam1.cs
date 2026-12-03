using System.Collections;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Sutradara Malam 1 (Game Story, Malam 1): kartu bab, aktivitas berurutan (tas, mandi, masak, makan, tidur),
    // terbangun pukul 23.00, adegan dari ambang pintu kamar Ibu, listrik padam, saklar, tutorial memotret, penutup bab, kursi.
    // Obat (PemberiObat, JadwalObat) dan gembok (LemariAyah) berjalan sendiri.
    public class AlurMalam1 : MonoBehaviour
    {
        const float LamaKejang = 2.5f, LamaKartuAktivitas = 3f;
        // Nama SignalAsset di Timeline Malam1_Cutscene23 (PembuatRumahKeluarga memakai konstanta yang sama).
        public const string SinyalKejang = "Kejang", SinyalPaku = "Paku";

        [SerializeField] KameraAdegan adegan;
        [SerializeField] KartuTeks kartu;
        [SerializeField] PanelDialog dialog;
        [SerializeField] Hud hud;
        [SerializeField] PemainGerak pemain;
        [SerializeField] DataDialog dialogPenutup;
        [SerializeField] Transform titikMulai, titikBangun, bidikAmbang, ibu;
        [SerializeField] ZonaPemicu zonaAmbang;
        [SerializeField] PemberiObat pemberiObat;
        [SerializeField] KursiTunggu kursi;
        [SerializeField] PemutarTimeline timeline23;
        [SerializeField] GameObject larasRuangTengah, larasBerdoa, paku, darah, teplok;
        // Aktivitas: benda hanya berprompt saat gilirannya (InteraktifAlur.Aktif).
        [SerializeField] InteraktifAlur tas, bak, kompor, larasMakan, ranjang, saklar;
        [SerializeField] Transform titikSofa, bidikSofa, titikLarasSofa;
        [SerializeField] GameObject[] mangkuk = new GameObject[0];
        [SerializeField] DataDialog dialogMakan, dialogPanik, dialogIbuDiam, dialogListrik, dialogTeplok;
        [SerializeField] Light[] lampuListrik = new Light[0];
        [SerializeField] Suara suaraBatuk, suaraPaku, suaraListrik, suaraLangkah, musikDrone;   // tanpa bisikan doa: suara tokoh ditunda

        bool berjalan, sibuk, penutupSudah, sudahMasak, obatDiumumkan;   // shortcut: sudahMasak tidak disimpan, kompor ulang setelah Lanjutkan
        bool bangunMulai, cutsceneMulai, padamBerjalan, padamSelesai, ibuDiamSudah, ibuBicara;

        void Awake()
        {
            foreach (var b in new[] { tas, bak, kompor, larasMakan, ranjang, saklar }) b.Aktif = false;   // Prolog: belum waktunya
        }

        void OnEnable()
        {
            timeline23.Sinyal += SaatSinyal;
            tas.Ditekan += SaatTas;
            bak.Ditekan += SaatMandi;
            kompor.Ditekan += SaatMasak;
            larasMakan.Ditekan += SaatMakan;
            ranjang.Ditekan += SaatRanjang;
            saklar.Ditekan += SaatSaklar;
            zonaAmbang.Masuk += SaatAmbang;
            pemberiObat.Sela = SelaIbu;
        }

        void OnDisable()
        {
            timeline23.Sinyal -= SaatSinyal;
            tas.Ditekan -= SaatTas;
            bak.Ditekan -= SaatMandi;
            kompor.Ditekan -= SaatMasak;
            larasMakan.Ditekan -= SaatMakan;
            ranjang.Ditekan -= SaatRanjang;
            saklar.Ditekan -= SaatSaklar;
            zonaAmbang.Masuk -= SaatAmbang;
            pemberiObat.Sela = null;
        }

        void SaatSinyal(string nama)
        {
            switch (nama)
            {
                case SinyalKejang: suaraBatuk.Putar(); StartCoroutine(Kejang()); break;
                case SinyalPaku: darah.SetActive(true); paku.SetActive(true); suaraPaku.Putar(); break;
                default: Debug.LogWarning($"AlurMalam1: sinyal tidak dikenal '{nama}'.", this); break;
            }
        }

        void Start()
        {
            var gm = GameManager.Instance;
            if (gm == null)
            {
                Debug.LogError("AlurMalam1 butuh GameManager di scene.", this);
                enabled = false;
                return;
            }
            if (gm.State.MalamKe == 1)
            {
                kartu.HitamSeketika();   // "Lanjutkan" di Malam 1
                Mulai();
            }
        }

        // Dipanggil saat layar hitam: dari akhir Prolog, atau saat scene dimuat di Malam 1.
        public void Mulai()
        {
            if (berjalan) return;
            berjalan = true;
            StartCoroutine(Pembuka());
        }

        IEnumerator Pembuka()
        {
            sibuk = true;
            pemain.Pindah(titikMulai);
            obatDiumumkan = GameManager.Instance.State.ObatSudahDiberikan;
            // Save yang dibuat setelah cutscene (tombol uji F5): rumah langsung dalam keadaan sesudahnya.
            var st = GameManager.Instance.State;
            if (TujuanMalam.Sudah(st, TujuanMalam.Cutscene23))
            {
                KeadaanSetelahAdegan();
                if (TujuanMalam.Sudah(st, TujuanMalam.NyalakanListrik)) { Padamkan(); padamSelesai = true; }
                else StartCoroutine(PadamSetelahAdegan());   // padam dan langkah di atap belum sempat terjadi
            }
            yield return kartu.StartCoroutine(kartu.Tampilkan(
                "Malam 1: Paku Pertama",
                "Malam Rabu Wage\n\nTujuan: Mengenal rumah, memberi obat, dan mencari tahu apa yang terjadi", 5f));
            hud.Tampilkan("Obat Ibu harus diberikan pukul 21.00. Lihat jam di kanan atas.");
            sibuk = false;
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (!berjalan || sibuk || gm == null || gm.Dijeda) return;
            var s = gm.State;
            if (s.MalamKe != 1 || s.Ending != Ending.Belum) return;

            SelarasAktivitas(s);
            if (!obatDiumumkan && s.ObatSudahDiberikan)
            {
                obatDiumumkan = true;
                hud.Tampilkan("Ibu sudah minum obat. Aku istirahat sebentar di kamar.");
            }
            if (!TujuanMalam.Sudah(s, TujuanMalam.Cutscene23))
            {
                if (TujuanMalam.Sudah(s, TujuanMalam.Tidur)) MulaiBangun();   // save/checkpoint sesudah tidur
                return;
            }
            if (!TujuanMalam.Sudah(s, TujuanMalam.PotretPaku) || !TujuanMalam.Sudah(s, TujuanMalam.NyalakanListrik)) return;
            if (!penutupSudah) StartCoroutine(Penutup());
            else if (PergantianMalam.BisaLanjut(s)) StartCoroutine(GantiMalam(s));
        }

        // Benda aktivitas berprompt hanya saat gilirannya (spec 5.2 "Aturan urutan"); sebelum itu tanpa prompt.
        void SelarasAktivitas(GameState s)
        {
            var id = TujuanMalam.BerikutnyaBelumSelesai(s);
            tas.Aktif = id == TujuanMalam.TaruhTas;
            bak.Aktif = id == TujuanMalam.Mandi;
            kompor.Aktif = id == TujuanMalam.MakanBersama && !sudahMasak;
            larasMakan.Aktif = id == TujuanMalam.MakanBersama && sudahMasak;
            ranjang.Aktif = TujuanMalam.Sudah(s, TujuanMalam.MakanBersama) && !TujuanMalam.Sudah(s, TujuanMalam.Tidur);
            saklar.Aktif = id == TujuanMalam.NyalakanListrik && padamSelesai;
        }

        void SaatTas() => StartCoroutine(Aktivitas(TujuanMalam.TaruhTas, 5f, "Raka menaruh tasnya.",
            "Kamarku masih sama seperti waktu aku berangkat kuliah. Cuma lebih berdebu.",
            "Badanku lengket semua habis perjalanan. Mandi dulu."));

        void SaatMandi() => StartCoroutine(Aktivitas(TujuanMalam.Mandi, 20f, "Raka mandi. Air sumurnya dingin sekali.",
            "Segar juga. Tapi kepalaku masih penuh soal Ibu.",
            "Perutku keroncongan. Dari siang belum makan. Laras pasti juga belum."));

        void SaatMasak() => StartCoroutine(Aktivitas(null, 15f, "Raka memasak dua bungkus mi instan.",
            "Mi sudah matang. Ajak Laras makan di ruang tengah."));

        // Satu aktivitas: kartu transisi (judul = jam sesudah lompatan), jam maju, lalu monolog. id null = bagian masak.
        IEnumerator Aktivitas(string id, float menit, string isiKartu, params string[] monolog)
        {
            sibuk = true;
            var s = GameManager.Instance.State;
            adegan.Mulai();
            try
            {
                JamGim.LompatAktivitas(s, menit);
                if (id != null) TujuanMalam.Selesaikan(s, id); else sudahMasak = true;
                yield return kartu.StartCoroutine(kartu.Tampilkan(JamGim.Format(s.MenitGim), isiKartu, LamaKartuAktivitas));
            }
            finally { adegan.Selesai(); sibuk = false; }
            foreach (var m in monolog) hud.Tampilkan(m);
        }

        // Makan bersama: layar hitam, Raka dan Laras di sofa, dialog, kartu +30 menit, lalu kembali.
        void SaatMakan() => StartCoroutine(Makan());

        IEnumerator Makan()
        {
            sibuk = true;
            var s = GameManager.Instance.State;
            var laras = larasRuangTengah.transform;
            var posisiAsal = laras.position;
            var putarAsal = laras.rotation;
            adegan.Mulai();
            try
            {
                yield return kartu.StartCoroutine(kartu.KeHitam());
                laras.SetPositionAndRotation(titikLarasSofa.position, titikLarasSofa.rotation);
                foreach (var m in mangkuk) m.SetActive(true);
                pemain.Pindah(titikSofa);
                adegan.Bidik(bidikSofa);
                yield return kartu.StartCoroutine(kartu.DariHitam());
                yield return dialog.MulaiDanTunggu(dialogMakan);
                JamGim.LompatAktivitas(s, 30f);
                yield return kartu.StartCoroutine(kartu.Tampilkan(JamGim.Format(s.MenitGim), "Mereka makan dalam diam.", LamaKartuAktivitas, true));
                foreach (var m in mangkuk) m.SetActive(false);
                laras.SetPositionAndRotation(posisiAsal, putarAsal);
                TujuanMalam.Selesaikan(s, TujuanMalam.MakanBersama);
                yield return kartu.StartCoroutine(kartu.DariHitam());
            }
            finally { adegan.Selesai(); sibuk = false; }
            hud.Tampilkan("Laras kelihatan lega ada aku di rumah.");
            hud.Tampilkan("Lemari Bapak di kamar Ibu masih digembok. Mungkin ada catatan Bapak di sana.");
        }

        void SaatRanjang()
        {
            var s = GameManager.Instance.State;
            if (!TujuanMalam.Sudah(s, TujuanMalam.BukaLemari))
                hud.Tampilkan("Lemari Bapak belum kubuka. Kodenya tahun rumah ini berdiri.");
            else if (!JamGim.ObatSelesai(s))
                hud.Tampilkan("Nanti dulu. Obat Ibu jam sembilan.");
            else StartCoroutine(Tidur());
        }

        IEnumerator Tidur()
        {
            sibuk = true;
            var s = GameManager.Instance.State;
            adegan.Mulai();
            try
            {
                TujuanMalam.Selesaikan(s, TujuanMalam.Tidur);
                JamGim.TidurSampai23(s);
                yield return kartu.StartCoroutine(kartu.Tampilkan(JamGim.Format(s.MenitGim), "Raka tertidur...", LamaKartuAktivitas, true));
                pemain.Pindah(titikBangun);
                yield return kartu.StartCoroutine(kartu.DariHitam());
            }
            finally { adegan.Selesai(); sibuk = false; }
            MulaiBangun();
        }

        // Dipanggil setelah tidur (atau saat save sesudah tidur dimuat): batuk, teriakan Laras, kontrol kembali.
        // Masuk zona ambang pintu kamar Ibu lalu memicu Cutscene23.
        public void MulaiBangun()
        {
            if (bangunMulai || TujuanMalam.Sudah(GameManager.Instance.State, TujuanMalam.Cutscene23)) return;
            bangunMulai = true;
            StartCoroutine(Bangun());
        }

        IEnumerator Bangun()
        {
            sibuk = true;
            try
            {
                pemain.Pindah(titikBangun);
                suaraBatuk.Putar();
                yield return dialog.MulaiDanTunggu(dialogPanik);
                hud.Tampilkan("Ibu?! Itu suara Laras!");
            }
            finally { sibuk = false; }
        }

        void SaatAmbang()
        {
            var s = GameManager.Instance.State;
            if (s.MalamKe != 1 || sibuk || cutsceneMulai || !bangunMulai) return;
            if (!TujuanMalam.Sudah(s, TujuanMalam.Tidur) || TujuanMalam.Sudah(s, TujuanMalam.Cutscene23)) return;
            StartCoroutine(Cutscene23(s));
        }

        // Game Story: Ibu kejang lalu memuntahkan darah dan paku berkarat. Adegan sekitar 2,5 detik dari ambang pintu
        // (Timeline Malam1_Cutscene23: sinyal Kejang dan Paku). Listrik padam sesudahnya (PadamSetelahAdegan).
        IEnumerator Cutscene23(GameState s)
        {
            sibuk = true;
            cutsceneMulai = true;
            adegan.Mulai(bidikAmbang);
            try
            {
                larasRuangTengah.SetActive(false);
                larasBerdoa.SetActive(true);   // Laras berlutut menangis di samping ranjang
                musikDrone.Putar();
                yield return timeline23.PutarDanTunggu();
                KeadaanSetelahAdegan();        // juga menjadi cadangan jika ada sinyal yang tidak terpicu
            }
            finally { adegan.Selesai(); sibuk = false; }
            TujuanMalam.Selesaikan(s, TujuanMalam.Cutscene23);
            hud.Tampilkan("Ibu... Ya Allah, Ibu muntah darah.");
            hud.Tampilkan("Itu... paku? Ada paku di darahnya.");
            StartCoroutine(PadamSetelahAdegan());
        }

        // E pada Ibu setelah adegan, sebelum listrik padam: Ibu tidak menjawab.
        bool SelaIbu()
        {
            var s = GameManager.Instance.State;
            if (s.MalamKe != 1 || !TujuanMalam.Sudah(s, TujuanMalam.Cutscene23) || TujuanMalam.Sudah(s, TujuanMalam.NyalakanListrik)
                || sibuk || ibuDiamSudah || ibuBicara) return false;   // sibuk: urutan padam berjalan, E jatuh ke perilaku obat biasa
            StartCoroutine(IbuDiam());
            return true;
        }

        IEnumerator IbuDiam()
        {
            ibuBicara = true;
            try { yield return dialog.MulaiDanTunggu(dialogIbuDiam); }
            finally { ibuBicara = false; ibuDiamSudah = true; }
        }

        // Padam setelah dialog Ibu atau 3 detik waktu gim (urutan GS: padam, lalu langkah di atap).
        IEnumerator PadamSetelahAdegan()
        {
            if (padamBerjalan) yield break;
            padamBerjalan = true;
            while (sibuk) yield return null;
            for (float t = 0f; t < 3f && !ibuDiamSudah; t += Time.deltaTime) yield return null;
            while (ibuBicara) yield return null;
            sibuk = true;
            try
            {
                suaraBatuk.Hentikan();
                suaraListrik.Putar();
                foreach (var lampu in lampuListrik) lampu.enabled = false;
                yield return Tunggu(1.5f);
                suaraLangkah.Putar();
                yield return Tunggu(2f);
                yield return dialog.MulaiDanTunggu(dialogListrik);
                hud.Tampilkan("Tadi itu... langkah di atap? Ah, nanti dulu. Nyalakan listrik.");
                padamSelesai = true;
            }
            finally { sibuk = false; }
        }

        // Tunggu dalam waktu gim (berhenti saat jeda); tanpa WaitForSeconds.
        static IEnumerator Tunggu(float detik)
        {
            for (float t = 0f; t < detik; t += Time.deltaTime) yield return null;
        }

        void SaatSaklar()
        {
            if (!sibuk) StartCoroutine(Saklar());
        }

        // Lampu menyala sekitar 1 detik, berkedip tiga kali, lalu padam lagi; Laras menyalakan teplok.
        IEnumerator Saklar()
        {
            sibuk = true;
            var s = GameManager.Instance.State;
            try
            {
                void Lampu(bool nyala) { foreach (var l in lampuListrik) l.enabled = nyala; }
                suaraListrik.Putar();
                Lampu(true);
                yield return Tunggu(1f);
                for (int i = 0; i < 3; i++)
                {
                    Lampu(false);
                    yield return Tunggu(0.15f);
                    Lampu(true);
                    yield return Tunggu(0.15f);
                }
                Lampu(false);
                suaraListrik.Putar();
                hud.Tampilkan("Nyala... eh, mati lagi. Saklarnya turun sendiri.");
                yield return Tunggu(1f);
                yield return dialog.MulaiDanTunggu(dialogTeplok);
                Padamkan();
                TujuanMalam.Selesaikan(s, TujuanMalam.NyalakanListrik);
                if (!TujuanMalam.Sudah(s, TujuanMalam.PotretPaku))
                {
                    hud.Tampilkan("Paku itu... aku harus memotretnya. Nggak ada yang bakal percaya kalau nggak ada buktinya.");
                    hud.Tampilkan("Arahkan kamera ke paku di lantai, lalu tekan [Q] untuk memotret.");
                    hud.Tampilkan("Foto petunjuk masuk Papan Bukti di Jurnal [Tab].");
                }
            }
            finally { sibuk = false; }
        }

        // Pengganti animasi kejang sampai model Mixamo datang: tubuh Ibu berguncang.
        IEnumerator Kejang()
        {
            var awal = ibu.localRotation;
            for (float t = 0f; t < LamaKejang; t += Time.unscaledDeltaTime)
            {
                ibu.localRotation = awal * Quaternion.Euler(Random.Range(-6f, 6f), 0f, Random.Range(-6f, 6f));
                yield return null;
            }
            ibu.localRotation = awal;
        }

        void KeadaanSetelahAdegan()
        {
            darah.SetActive(true);
            paku.SetActive(true);
            larasRuangTengah.SetActive(false);
            larasBerdoa.SetActive(true);   // Laras menangis sambil berdoa di samping ranjang
        }

        void Padamkan()
        {
            foreach (var lampu in lampuListrik) lampu.enabled = false;
            teplok.SetActive(true);
        }

        IEnumerator Penutup()
        {
            sibuk = true;
            penutupSudah = true;
            try
            {
                yield return dialog.MulaiDanTunggu(dialogPenutup);
                adegan.Mulai();
                try
                {
                    yield return kartu.StartCoroutine(kartu.KeHitam());
                    larasBerdoa.SetActive(false);   // Laras ke kamarnya
                    yield return kartu.StartCoroutine(kartu.DariHitam());
                }
                finally { adegan.Selesai(); }
                hud.Tampilkan("Aku tidur di kursi saja, dekat Ibu.");
                kursi.IstirahatDibuka = true;
            }
            finally { sibuk = false; }
        }

        IEnumerator GantiMalam(GameState s)
        {
            sibuk = true;
            var gm = GameManager.Instance;
            bool dimuat = false;
            adegan.Mulai();
            try
            {
                yield return kartu.StartCoroutine(kartu.KeHitam());
                musikDrone.Hentikan();
                PergantianMalam.Lanjut(s);        // Malam 2, Kondisi Ibu -12
                if (s.Ending != Ending.Belum)     // catatan 0B: -12 bisa langsung memicu ending
                {
                    gm.MuatScene(gm.SceneUntukState);   // Epilog
                    dimuat = true;
                    yield break;
                }
                gm.SimpanCheckpoint();            // checkpoint awal Malam 2
                // Rumah dimuat ulang untuk Malam 2: lampu menyala lagi, paku dan teplok hilang. Kartu bab ditampilkan AlurMalam2.
                gm.MuatScene(gm.SceneUntukState);
                dimuat = true;
            }
            finally { if (!dimuat) adegan.Selesai(); }   // jeda dilepas KameraAdegan.OnDisable saat scene dibongkar
        }
    }
}
