using System.Collections;
using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Sutradara Malam 3 (Game Story, Malam 3): Pakde Darmo datang membujuk menjual tanah, Halaman 3 di kotak sepatu,
    // Ibu menjerit setiap jam berdentang, kompas ke saka guru, tujuh paku (salah urutan: Sosok Santet muncul), pintu depan
    // ke jalan desa menuju rumah Bu Sumi, lalu Ritual Penangkal. Ketukan saka (KetukSaka), paku (PakuDiSaka), tang
    // (AmbilBarang), bahan (AmbilBahan), ritual (RitualDapur, BendaRitual), abu (KuburAbu), obat, dan kursi berjalan sendiri.
    public class AlurMalam3 : MonoBehaviour
    {
        const float LamaJerit = 2.5f, KuatJerit = 0.02f;
        const float LamaSosok = 40f;   // detik waktu gim; nilai awal, disetel dari daftar cek (R5)
        // Game Story, Malam 3 dan Malam 4, "Ringkasan siang" dan tujuan bab (dikutip persis).
        const string RingkasanMalam3 =
            "Raka mencari informasi di desa. Sebagian warga menyapanya ramah, sebagian menghindar.";
        const string TujuanBab = "Tujuan: Menghentikan jeritan Ibu dan mencari sekutu";

        [SerializeField] KameraAdegan adegan;
        [SerializeField] KartuTeks kartu;
        [SerializeField] PanelDialog dialog;
        [SerializeField] Hud hud;
        [SerializeField] PemainGerak pemain;
        [SerializeField] DataDialog dialogPakde, dialogLarasSetelahPakde;
        [SerializeField] Transform titikMulai, titikTamu, titikKamarRaka, titikGudang, titikRuangTengah, titikPulang, titikMunculSosok, bidikPakde, bidikIbu;
        [SerializeField] Transform ibu;   // visual Ibu di ranjang; diguncang saat menjerit
        [SerializeField] GameObject pakde, laras, buahTangan, dempul, pakuSaka;
        [SerializeField] PakuDiSaka[] paku = new PakuDiSaka[0];
        [SerializeField] InteraktifAlur pintuDepan;
        [SerializeField] SosokSantet sosok;
        [SerializeField] Suara suaraMotorDatang, suaraMotorPergi, suaraKetuk, suaraDentang, suaraJerit, suaraCabut, suaraPintuDepan;
        [SerializeField] Suara suaraStinger, suaraDetak, musikTegang;

        bool berjalan, sibuk, petunjukKalender, jeritanPertama, petunjukBuSumi, petunjukObat, gantiDimulai, sosokBerjalan, detakBerbunyi;
        float menitTerakhir, sisaSosok;

        static GameState State => GameManager.Instance.State;

        void OnEnable()
        {
            foreach (var p in paku) p.Dicabut += SaatPakuDicabut;
            pintuDepan.Ditekan += SaatPintuDepan;
            sosok.Menangkap += SaatTertangkap;
            if (GameManager.Instance != null) GameManager.Instance.Berubah += SaatBerubah;
        }

        void OnDisable()
        {
            foreach (var p in paku) p.Dicabut -= SaatPakuDicabut;
            pintuDepan.Ditekan -= SaatPintuDepan;
            sosok.Menangkap -= SaatTertangkap;
            if (GameManager.Instance != null) GameManager.Instance.Berubah -= SaatBerubah;
        }

        void Start()
        {
            var gm = GameManager.Instance;
            if (gm == null)
            {
                Debug.LogError("AlurMalam3 butuh GameManager di scene.", this);
                enabled = false;
                return;
            }
            var s = gm.State;
            if (s.MalamKe != 3) return;
            berjalan = true;
            PakuDiSaka.PeringatanTampil = false;
            kartu.HitamSeketika();
            KeadaanSesuaiState(s);
            if (s.BaruTertangkapMalam3) { s.BaruTertangkapMalam3 = false; StartCoroutine(DiGudang()); }
            else if (!TujuanMalam.Sudah(s, TujuanMalam.PakdeDatang)) StartCoroutine(Pembuka());
            else if (TujuanMalam.Sudah(s, TujuanMalam.KunjungiSumi)) StartCoroutine(Pulang(s));
            else StartCoroutine(Lanjut());
        }

        // Isi rumah mengikuti state: awal malam, kembali dari rumah Bu Sumi, "Lanjutkan", atau muat ulang setelah tertangkap.
        void KeadaanSesuaiState(GameState s)
        {
            pakde.SetActive(false);
            buahTangan.SetActive(TujuanMalam.Sudah(s, TujuanMalam.PakdeDatang));
            TampilkanPaku(s.MediaDitemukan[Kode.M2]);
            jeritanPertama = s.HalamanDiary[Kode.H3];  // sudah terjadi sebelum save ini
            petunjukKalender = s.HalamanDiary[Kode.H4];
            petunjukBuSumi = TujuanMalam.Sudah(s, TujuanMalam.CabutPaku);
            sosok.gameObject.SetActive(false);
            menitTerakhir = s.MenitGim;
            PerbaruiPromptPintu(s);
        }

        void TampilkanPaku(bool ditemukan)
        {
            dempul.SetActive(!ditemukan);
            pakuSaka.SetActive(ditemukan);
        }

        void PerbaruiPromptPintu(GameState s) =>
            pintuDepan.UbahPrompt(TujuanMalam.Sudah(s, TujuanMalam.CabutPaku) && !TujuanMalam.Sudah(s, TujuanMalam.KunjungiSumi)
                ? "Pergi ke rumah Bu Sumi" : null);

        void SaatBerubah(Perubahan p)
        {
            if (!berjalan) return;
            var s = State;
            // Game Story Malam 3 butir 4: di saka yang benar, tujuh paku berkarat tertutup dempul hitam.
            if (p == Perubahan.Media && s.MediaDitemukan[Kode.M2] && !pakuSaka.activeSelf)
            {
                TampilkanPaku(true);
                hud.Tampilkan("Paku lagi... berkarat, persis paku yang Ibu muntahkan kemarin.");
                hud.Tampilkan("Tiap jam berdentang Ibu menjerit, dan kompas berputar paling kencang di tiang ini. Paku-paku ini yang menyakiti Ibu.");
                hud.Tampilkan("Tapi jangan asal cabut. Bapak pasti pernah mencatat soal beginian. Cari di gudang.");
            }
            if (p == Perubahan.Diary && !petunjukKalender && s.HalamanDiary[Kode.H4])
            {
                petunjukKalender = true;
                hud.Tampilkan("Kalender di dapur. Cek dulu hari apa sekarang.");
            }
            if (p == Perubahan.Tujuan) PerbaruiPromptPintu(s);
        }

        IEnumerator Pembuka()
        {
            sibuk = true;
            pemain.Pindah(titikMulai);
            yield return kartu.StartCoroutine(kartu.Tampilkan(
                "Malam 3: Tujuh Paku di Tiang", KalenderJawa.NamaMalam(3) + "\n\n" + RingkasanMalam3 + "\n\n" + TujuanBab, 8f));
            yield return PakdeDatang(State);
            sibuk = false;
        }

        // Game Story Malam 3 butir 1: Pakde Darmo datang membawa buah, bersikap sangat peduli, lalu membujuk Raka menjual
        // tanah "untuk biaya rumah sakit". Raka menolak. Desain Bagian 5: adegan berskrip (dialog).
        IEnumerator PakdeDatang(GameState s)
        {
            suaraMotorDatang.Putar();
            adegan.Mulai();
            try
            {
                suaraKetuk.Putar();
                yield return kartu.StartCoroutine(kartu.KeHitam());
                pemain.Pindah(titikTamu);
                pakde.SetActive(true);
                buahTangan.SetActive(true);
                adegan.Bidik(bidikPakde);
                yield return kartu.StartCoroutine(kartu.DariHitam());
                yield return dialog.MulaiDanTunggu(dialogPakde);   // efek: katanya:K4, tujuan:PakdeDatang
                hud.Tampilkan("\"Sudah ada pembeli\"... Pakde buru-buru sekali soal tanah itu.");
                hud.Tampilkan("Itu baru omongan Pakde, belum ada buktinya. Kucatat di Jurnal sebagai KATANYA.");
                yield return kartu.StartCoroutine(kartu.KeHitam());
                pakde.SetActive(false);
                suaraMotorPergi.Putar();
                // M3-2: Laras muncul sebentar di ruang tengah (tempat Pakde tadi berdiri).
                laras.SetActive(true);
                yield return kartu.StartCoroutine(kartu.DariHitam());
                yield return dialog.MulaiDanTunggu(dialogLarasSetelahPakde);
                yield return kartu.StartCoroutine(kartu.KeHitam());
                laras.SetActive(false);
                pemain.Pindah(titikKamarRaka);
            }
            finally { adegan.Selesai(); }
            if (!TujuanMalam.Sudah(s, TujuanMalam.PakdeDatang))
            {
                Debug.LogError("Dialog Pakde selesai tanpa efek tujuan:PakdeDatang; ditandai sekarang.", this);
                TujuanMalam.Selesaikan(s, TujuanMalam.PakdeDatang);
            }
            yield return kartu.StartCoroutine(kartu.DariHitam());
            hud.Tampilkan("Nyimpen apa Bapak di kotak sepatuku? Cek di kamarku.");
        }

        // M3-8: tertangkap, paku tertancap lagi dan tang kembali ke rak. Raka siuman di gudang menghadap rak tang.
        IEnumerator DiGudang()
        {
            sibuk = true;
            pemain.Pindah(titikGudang);
            yield return kartu.StartCoroutine(kartu.DariHitam());
            hud.Tampilkan("Kepalaku pusing... Aku di gudang? Paku-paku itu tertancap lagi.");
            hud.Tampilkan("Ambil tang lagi. Kali ini urutannya harus benar: mulai Jumat.");
            sibuk = false;
        }

        // "Lanjutkan" atau muat ulang setelah tertangkap, sesudah Pakde pergi.
        IEnumerator Lanjut()
        {
            sibuk = true;
            pemain.Pindah(titikRuangTengah);
            yield return kartu.StartCoroutine(kartu.Tampilkan(KalenderJawa.NamaMalam(3), TujuanBab, 3f));
            sibuk = false;
        }

        // Kembali dari jalan desa setelah berkunjung ke Bu Sumi (K17-B; desa dan rumah Bu Sumi tidak punya checkpoint).
        IEnumerator Pulang(GameState s)
        {
            sibuk = true;
            GameManager.Instance.SimpanCheckpoint(); // hasil kunjungan (kepercayaan, bahan, pintu tertutup) tidak hilang saat keluar gim
            pemain.Pindah(titikPulang);
            yield return kartu.StartCoroutine(kartu.DariHitam());
            if (!s.RitualDiketahui) hud.Tampilkan("Aku belum tahu cara menetralkan paku ini. Cari catatan Bapak di gudang.");
            else if (!RitualPenangkal.BahanLengkap(s)) hud.Tampilkan("Bahan ritual belum lengkap. Tempatnya ada di Halaman 4 (Jurnal [Tab]).");
            else hud.Tampilkan("Bahan ritual sudah lengkap. Mulai ritual di anglo dapur [E].");
            sibuk = false;
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (!berjalan || sibuk || gm == null || gm.Dijeda) return;
            var s = gm.State;
            if (s.MalamKe != 3 || s.Ending != Ending.Belum) return;
            if (sosokBerjalan) AturSosok();
            JamBerdentang(s);
            if (!jeritanPertama && s.HalamanDiary[Kode.H3])
            {
                StartCoroutine(JeritanPertama());
                return;
            }
            if (!petunjukBuSumi && TujuanMalam.Sudah(s, TujuanMalam.CabutPaku))
            {
                petunjukBuSumi = true;
                hud.Tampilkan("Akhirnya... Ibu sudah diam.");
                hud.Tampilkan("Paku ketujuh tercabut. Jeritan Ibu berhenti.");
                hud.Tampilkan("Aku teringat Bu Sumi, peracik jamu dekat jembatan. Keluar lewat pintu depan.");
            }
            if (sosokBerjalan || !TujuanMalam.MalamSelesai(s)) return;
            if (!JamGim.ObatSelesai(s))   // K19-A
            {
                if (!petunjukObat)
                {
                    petunjukObat = true;
                    hud.Tampilkan($"Obat Ibu pukul {JamGim.Format(JamGim.MulaiJendelaObat(3))}. Duduk di kursi kamar Ibu [E] untuk menunggu.");
                }
                return;
            }
            if (!gantiDimulai && PergantianMalam.BisaLanjut(s)) StartCoroutine(GantiMalam(s));
        }

        // Game Story Malam 3 butir 3: setiap kali jam dinding berdentang, Ibu menjerit seperti ditusuk (sampai paku dicabut).
        void JamBerdentang(GameState s)
        {
            bool dentang = JamGim.JamBerdentang(menitTerakhir, s.MenitGim);
            menitTerakhir = s.MenitGim;
            if (!dentang || !jeritanPertama || TujuanMalam.Sudah(s, TujuanMalam.CabutPaku)) return;
            suaraDentang.Putar();
            suaraJerit.Putar();
            hud.Tampilkan("Ibu! Tiap jam berdentang, Ibu menjerit lagi.");
            hud.Tampilkan("Jam berdentang. Ibu menjerit seperti ditusuk.");
        }

        // Jeritan pertama setelah Halaman 3 dibaca (desain Bagian 5: adegan berskrip). Jam dentang berikutnya hanya bunyi.
        IEnumerator JeritanPertama()
        {
            sibuk = true;
            jeritanPertama = true;
            adegan.Mulai(bidikIbu);
            try
            {
                suaraDentang.Putar();
                suaraJerit.Putar();
                yield return Guncang.Posisi(ibu, LamaJerit, KuatJerit);
            }
            finally { adegan.Selesai(); }
            hud.Tampilkan("Setiap kali jam dinding berdentang, Ibu menjerit seperti ditusuk.");
            hud.Tampilkan("Tekan [C] untuk membuka kompas. Jarumnya berputar dekat salah satu tiang kayu besar di ruang tengah.");
            sibuk = false;
        }

        // Game Story Malam 3: salah urutan membuat Sosok Santet muncul. Kondisi Ibu -5 sudah diberikan TujuhPaku.Cabut.
        void SaatPakuDicabut(HasilCabut hasil)
        {
            if (!berjalan) return;
            if (hasil == HasilCabut.Benar)
            {
                suaraCabut.Putar();
                return;
            }
            var gm = GameManager.Instance;
            hud.Tampilkan("Nggak mau lepas... salah urutan! Ibu mengerang dari kamarnya.");
            hud.Tampilkan("Bodoh, bodoh... harusnya aku lebih teliti. Maaf, Bu.");
            hud.Tampilkan("...Kenapa tengkukku dingin? Rasanya ada yang memperhatikan dari dapur.");
            if (KeEpilogJikaEnding(gm)) return;
            // K21-A: checkpoint sesudah penalti dan sebelum Sosok muncul (desain 2.6), supaya penalti dan paku yang sudah
            // dicabut tidak hilang saat tertangkap.
            gm.SimpanCheckpoint();
            if (!sosokBerjalan) SosokMuncul();
        }

        void SosokMuncul()
        {
            sosokBerjalan = true;
            sisaSosok = LamaSosok;
            suaraStinger.Putar();
            sosok.transform.SetPositionAndRotation(titikMunculSosok.position, titikMunculSosok.rotation);
            sosok.gameObject.SetActive(true);   // SosokSantet.OnEnable menaruhnya di NavMesh dan mulai berpatroli
            musikTegang.Putar();
            hud.Tampilkan("Gemerincing paku dari dapur! Sembunyi di lemari [E], tahan napas [Spasi].");
        }

        // Sosok pergi setelah LamaSosok detik waktu gim (berhenti saat jeda). Detak jantung selama Raka bersembunyi.
        void AturSosok()
        {
            if (pemain.Bersembunyi != detakBerbunyi)
            {
                detakBerbunyi = pemain.Bersembunyi;
                if (detakBerbunyi) suaraDetak.Putar();
                else suaraDetak.Hentikan();
            }
            sisaSosok -= Time.deltaTime;
            if (sisaSosok > 0f) return;
            sosokBerjalan = false;
            sosok.gameObject.SetActive(false);
            musikTegang.Hentikan();
            suaraDetak.Hentikan();
            detakBerbunyi = false;
            hud.Tampilkan("Gemerincing paku itu menjauh, lalu hilang.");
        }

        void SaatTertangkap()
        {
            if (!sosokBerjalan) return;
            sosokBerjalan = false;
            StartCoroutine(Tertangkap());
        }

        // Desain 4.2: muat checkpoint (salah cabut terakhir, K21-A), lalu Kondisi Ibu -5. Scene dimuat ulang dari state itu.
        IEnumerator Tertangkap()
        {
            sibuk = true;
            var gm = GameManager.Instance;
            adegan.Mulai();
            musikTegang.Hentikan();
            suaraDetak.Hentikan();
            suaraStinger.Putar();
            yield return kartu.StartCoroutine(kartu.Tampilkan("", "Sosok itu menemukan Raka.", 2f));
            yield return kartu.StartCoroutine(kartu.KeHitam());
            gm.Tertangkap();
            // Jeda dilepas KameraAdegan.OnDisable saat scene dibongkar.
            gm.MuatScene(gm.SceneUntukState);
        }

        // Game Story Malam 3 butir 7: Raka pergi ke rumah Bu Sumi (K17-B: berjalan lewat Scene_Desa).
        void SaatPintuDepan()
        {
            if (!berjalan || sibuk) return;
            var s = State;
            if (!TujuanMalam.Sudah(s, TujuanMalam.CabutPaku))
                hud.Tampilkan("Aku tak bisa pergi selama Ibu menjerit. Cabut dulu paku di tiang kayu.");
            else if (TujuanMalam.Sudah(s, TujuanMalam.KunjungiSumi))
                hud.Tampilkan("Sudah larut. Aku tidak keluar lagi malam ini.");
            else if (sosokBerjalan)
                hud.Tampilkan("Gemerincing paku masih terdengar. Jangan keluar sekarang.");
            else
                StartCoroutine(KeRumahBuSumi());
        }

        IEnumerator KeRumahBuSumi()
        {
            sibuk = true;
            adegan.Mulai();
            suaraPintuDepan.Putar();
            yield return kartu.StartCoroutine(kartu.KeHitam());
            GameManager.Instance.MuatScene(PetaScene.Desa);   // AlurDesaMalam3 menaruh Raka di depan rumah keluarga
        }

        // Ending: muat Epilog (PetaScene.Untuk memilihnya saat Ending terisi).
        bool KeEpilogJikaEnding(GameManager gm)
        {
            if (gm.State.Ending == Ending.Belum) return false;
            gm.MuatScene(gm.SceneUntukState);
            return true;
        }

        IEnumerator GantiMalam(GameState s)
        {
            gantiDimulai = true;
            sibuk = true;
            var gm = GameManager.Instance;
            bool dimuat = false;
            adegan.Mulai();
            try
            {
                yield return kartu.StartCoroutine(kartu.KeHitam());
                PergantianMalam.Lanjut(s);        // Malam 4, Kondisi Ibu -12
                if (KeEpilogJikaEnding(gm))         // catatan 0B: -12 bisa langsung memicu ending
                {
                    dimuat = true;
                    yield break;
                }
                gm.SimpanCheckpoint();            // checkpoint awal Malam 4
                gm.MuatScene(gm.SceneUntukState);   // AlurMalam4 memulai Malam 4
                dimuat = true;
            }
            finally { if (!dimuat) adegan.Selesai(); }   // jeda dilepas KameraAdegan.OnDisable saat scene dibongkar
        }
    }
}
