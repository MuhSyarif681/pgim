using System.Collections.Generic;
using System.Text.RegularExpressions;
using TheSending.Core;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    // Titik bidik, prompt interaksi, bar Keadaan Ibu, jam, tujuan, senter, notifikasi, napas, dan kerekan.
    public class Hud : MonoBehaviour
    {
        const float LamaNotifikasi = 3f;
        static readonly Color Terang = new Color32(0xE8, 0xDC, 0xC0, 255);
        static readonly Color Redup = new Color32(0xCD, 0xBF, 0x9F, 255);
        static readonly Color Darah = new Color32(0x8A, 0x1A, 0x12, 255);

        [SerializeField] PemainInteraksi interaksi;
        [SerializeField] PemainGerak pemain;   // bar napas dan prompt saat bersembunyi; boleh kosong (scene tanpa pemain)

        VisualElement blokIbu, jamBlok, kertasTujuan, senterBaris, prompt, notifikasi, blokNapas, blokKerekan, titik;
        VisualElement isiIbu, isiBaterai, isiNapas, isiTarik, penandaTempo;
        Label jam, malam, hitungMundur, tujuan, teksNotifikasi;
        string promptTerakhir;
        bool barIbuDipanggil;   // instance, bukan static: bar Ibu tampil di prolog sejak sambutan Laras
        bool kerekanAktif;
        float kerekanProgres, kerekanKecepatan;
        readonly Queue<string> antrean = new Queue<string>();
        bool obatSelesaiTerakhir;   // Perubahan.Jam datang tiap frame; baris tujuan hanya dihitung ulang saat status obat berubah
        float sisaNotifikasi;
        string pesanTerakhir;   // pesan terakhir yang masuk antrean; null setelah semua selesai tampil

        public void TampilkanBarIbu() => barIbuDipanggil = true;

        // Dipanggil sutradara Malam 4 tiap frame. Sumbu bar tempo 0..1,25 x KecepatanTarikMaks: aman sampai 0,75, hati-hati sampai 1,0, bahaya di atasnya.
        public void Kerekan(bool menarik, float progres01, float kecepatan)
        {
            kerekanAktif = menarik;
            kerekanProgres = progres01;
            kerekanKecepatan = kecepatan;
        }

        static void Pos(VisualElement e, float kiri = -1, float atas = -1, float kanan = -1, float bawah = -1)
        {
            e.style.position = Position.Absolute;
            if (kiri >= 0) e.style.left = kiri;
            if (atas >= 0) e.style.top = atas;
            if (kanan >= 0) e.style.right = kanan;
            if (bawah >= 0) e.style.bottom = bawah;
        }

        static void Bayang(Label l) => l.style.textShadow = new TextShadow { offset = new Vector2(2, 2), color = Color.black };

        // HUD tidak boleh menelan klik.
        static void Abaikan(VisualElement e) => e.Query<VisualElement>().ForEach(x => x.pickingMode = PickingMode.Ignore);

        static VisualElement Bar(VisualElement induk, out VisualElement isi, float tinggi, Color warna)
        {
            var b = UiTk.Kotak(induk, "bar");
            b.style.height = tinggi;
            isi = UiTk.Kotak(b, "bar-isi");
            isi.style.backgroundColor = warna;
            return b;
        }

        static void LebarTengah(VisualElement e)
        {
            e.style.left = Length.Percent(35);
            e.style.right = Length.Percent(35);
        }

        void Awake()
        {
            var akar = UiTk.BuatDokumen(transform, "HUD", 10);
            var syne = Resources.Load<FontAsset>("Font_SyneMono");

            var t = UiTk.Teks(akar, "·");
            titik = t;
            Pos(t, kiri: 0, kanan: 0, atas: 518);
            t.style.unityTextAlign = TextAnchor.MiddleCenter;
            t.style.fontSize = 44;

            blokIbu = UiTk.Kotak(akar);
            Pos(blokIbu, kiri: 58, atas: 54);
            blokIbu.style.width = 460;
            var lbl = UiTk.Teks(blokIbu, "Keadaan Ibu", "tangan");
            lbl.style.fontSize = 32; lbl.style.color = Terang; Bayang(lbl);
            Bar(blokIbu, out isiIbu, 24, Darah);
            hitungMundur = UiTk.Teks(akar, "", "tangan");
            Pos(hitungMundur, kiri: 58, atas: 140);
            hitungMundur.style.fontSize = 28; hitungMundur.style.color = Redup; Bayang(hitungMundur);

            jamBlok = UiTk.Kotak(akar);
            Pos(jamBlok, kiri: 0, kanan: 0, atas: 43);
            jamBlok.style.alignItems = Align.Center;
            jam = UiTk.Teks(jamBlok, "");
            jam.style.fontSize = 34; jam.style.color = Terang; Bayang(jam);
            if (syne != null) jam.style.unityFontDefinition = FontDefinition.FromSDFFont(syne);
            malam = UiTk.Teks(jamBlok, "", "tangan");
            malam.style.fontSize = 28; malam.style.color = Redup; Bayang(malam);

            kertasTujuan = UiTk.Kotak(akar, "kertas-sobek");
            Pos(kertasTujuan, kanan: 58, atas: 54);
            kertasTujuan.style.width = 520;
            kertasTujuan.style.paddingTop = 8; kertasTujuan.style.paddingBottom = 12;
            var kecil = UiTk.Teks(kertasTujuan, "TUJUAN");
            kecil.style.fontSize = 20; kecil.style.color = (Color)new Color32(0x6B, 0x2A, 0x1A, 255);
            kecil.style.letterSpacing = 3;
            tujuan = UiTk.Teks(kertasTujuan, "");
            tujuan.style.whiteSpace = WhiteSpace.Normal;
            tujuan.style.maxWidth = Length.Percent(100);

            senterBaris = UiTk.Kotak(akar);
            Pos(senterBaris, kanan: 58, bawah: 54);
            senterBaris.style.flexDirection = FlexDirection.Row;
            senterBaris.style.alignItems = Align.Center;
            var sl = UiTk.Teks(senterBaris, "Senter", "tangan");
            sl.style.fontSize = 30; sl.style.color = Terang; sl.style.marginRight = 12; Bayang(sl);
            Bar(senterBaris, out isiBaterai, 18, Terang).style.width = 150;

            prompt = UiTk.Kotak(akar);
            Pos(prompt, kiri: 0, kanan: 0, atas: 605);
            prompt.style.flexDirection = FlexDirection.Row;
            prompt.style.justifyContent = Justify.Center;
            prompt.style.alignItems = Align.Center;

            notifikasi = UiTk.Kotak(akar);
            Pos(notifikasi, kiri: 58, bawah: 54);
            notifikasi.style.maxWidth = Length.Percent(40);
            notifikasi.style.borderLeftWidth = 5;
            notifikasi.style.borderLeftColor = Darah;
            notifikasi.style.backgroundColor = new Color(0f, 0f, 0f, 0.65f);
            notifikasi.style.paddingLeft = 14; notifikasi.style.paddingRight = 14;
            notifikasi.style.paddingTop = 6; notifikasi.style.paddingBottom = 6;
            teksNotifikasi = UiTk.Teks(notifikasi, "");
            teksNotifikasi.style.fontSize = 28;
            notifikasi.style.display = DisplayStyle.None;

            blokNapas = UiTk.Kotak(akar);
            Pos(blokNapas, bawah: 194);
            LebarTengah(blokNapas);
            var nl = UiTk.Teks(blokNapas, "Napas", "tangan");
            nl.style.fontSize = 30; nl.style.unityTextAlign = TextAnchor.MiddleCenter; Bayang(nl);
            Bar(blokNapas, out isiNapas, 12, (Color)new Color32(0x6D, 0x86, 0xA8, 255));
            blokNapas.style.display = DisplayStyle.None;

            blokKerekan = UiTk.Kotak(akar);
            Pos(blokKerekan, bawah: 151);
            LebarTengah(blokKerekan);
            var tl = UiTk.Teks(blokKerekan, "Tarik", "tangan");
            tl.style.fontSize = 30; tl.style.unityTextAlign = TextAnchor.MiddleCenter; Bayang(tl);
            var barTarik = Bar(blokKerekan, out isiTarik, 18, Terang);
            barTarik.style.marginTop = 4; barTarik.style.marginBottom = 14;
            var tl2 = UiTk.Teks(blokKerekan, "Tempo", "tangan");
            tl2.style.fontSize = 24; tl2.style.opacity = 0.8f; Bayang(tl2);
            var zona = UiTk.Kotak(blokKerekan);
            zona.style.flexDirection = FlexDirection.Row;
            zona.style.height = 16;
            var kayu = (Color)new Color32(0x7B, 0x5B, 0x3A, 255);
            zona.style.borderTopWidth = zona.style.borderBottomWidth = zona.style.borderLeftWidth = zona.style.borderRightWidth = 1;
            zona.style.borderTopColor = zona.style.borderBottomColor = zona.style.borderLeftColor = zona.style.borderRightColor = kayu;
            // 0..0,75 = 60%, 0,75..1,0 = 20%, sisanya 20% dari sumbu 0..1,25
            AddZona(zona, 60f, new Color32(0x2D, 0x5A, 0x35, 255));
            AddZona(zona, 20f, new Color32(0x8A, 0x5A, 0x10, 255));
            AddZona(zona, 20f, Darah);
            penandaTempo = UiTk.Kotak(zona);
            Pos(penandaTempo, atas: -8);
            penandaTempo.style.width = 5; penandaTempo.style.height = 32;
            penandaTempo.style.backgroundColor = Color.white;
            var petunjuk = UiTk.Kotak(blokKerekan);
            petunjuk.style.flexDirection = FlexDirection.Row;
            petunjuk.style.justifyContent = Justify.Center;
            petunjuk.style.marginTop = 14;
            UiTk.Teks(petunjuk, "tahan E", "tombol-kunci");
            UiTk.Teks(petunjuk, "menarik kerekan");
            blokKerekan.style.display = DisplayStyle.None;

            Abaikan(akar);
        }

        static void AddZona(VisualElement zona, float persen, Color warna)
        {
            var z = UiTk.Kotak(zona);
            z.style.width = Length.Percent(persen);
            z.style.backgroundColor = warna;
        }

        void OnEnable()
        {
            var gm = GameManager.Instance;
            if (gm == null)
            {
                Debug.LogWarning("Hud tidak menemukan GameManager; notifikasi perubahan tidak akan muncul.", this);
                return;
            }
            gm.Berubah += SaatBerubah;
            gm.StateDiganti += SaatStateDiganti;
            PerbaruiTujuan();
        }

        void OnDisable()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            gm.Berubah -= SaatBerubah;
            gm.StateDiganti -= SaatStateDiganti;
        }

        // Notifikasi milik state lama tidak berlaku lagi setelah save dimuat.
        void SaatStateDiganti()
        {
            antrean.Clear();
            AturNotifikasi("");
            sisaNotifikasi = 0f;
            pesanTerakhir = null;
            PerbaruiTujuan();
        }

        void PerbaruiTujuan()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            obatSelesaiTerakhir = JamGim.ObatSelesai(gm.State);
            tujuan.text = TujuanMalam.BarisHud(gm.State);
            // Tujuan panjang mengecil (min 22 px) supaya tetap di dalam kertas; sisanya dibungkus ke baris berikutnya.
            tujuan.style.fontSize = Mathf.Clamp(30f * 55f / Mathf.Max(1, tujuan.text.Length), 22f, 30f);
        }

        // Pesan kembar berurutan (memotret ulang, perubahan ganda dari satu aksi) cukup tampil sekali.
        public void Tampilkan(string pesan)
        {
            if (string.IsNullOrEmpty(pesan) || pesan == pesanTerakhir) return;
            pesanTerakhir = pesan;
            antrean.Enqueue(pesan);
        }

        void SaatBerubah(Perubahan p)
        {
            if (p == Perubahan.Jam) { if (JamGim.ObatSelesai(GameManager.Instance.State) != obatSelesaiTerakhir) PerbaruiTujuan(); }
            else PerbaruiTujuan();
            switch (p)
            {
                case Perubahan.Bukti: Tampilkan("Bukti baru masuk Papan Bukti (Jurnal [Tab])."); break;
                case Perubahan.Katanya: Tampilkan("Papan Bukti diperbarui (Jurnal [Tab])."); break;
                case Perubahan.Diary: Tampilkan("Halaman buku harian ditemukan. Baca di Jurnal [Tab]."); break;
                case Perubahan.Media: Tampilkan("Catatan media santet diperbarui."); break;
                case Perubahan.Barang: Tampilkan("Barang baru masuk inventaris [I]."); break;
                case Perubahan.Foto: Tampilkan("Foto masuk Papan Bukti (Jurnal [Tab])."); break;
            }
        }

        void AturNotifikasi(string teks)
        {
            teksNotifikasi.text = teks;
            notifikasi.style.display = teks.Length == 0 ? DisplayStyle.None : DisplayStyle.Flex;
        }

        // "[E] Buka pintu" menjadi kotak tombol + teks; dibangun ulang hanya saat teks prompt berubah.
        void AturPrompt(string teks)
        {
            if (teks == promptTerakhir) return;
            promptTerakhir = teks;
            prompt.Clear();
            foreach (Match m in Regex.Matches(teks, @"\[([^\]]+)\]\s*([^\[]*)"))
            {
                UiTk.Teks(prompt, m.Groups[1].Value, "tombol-kunci");
                var l = UiTk.Teks(prompt, m.Groups[2].Value.TrimEnd());
                l.style.fontSize = 30; l.style.marginRight = 28; Bayang(l);
            }
            Abaikan(prompt);
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            var s = gm.State;

            // Saat adegan berskrip hanya notifikasi yang tampil (teks pengganti suara harus tetap terbaca).
            var tampil = gm.Sinematik ? DisplayStyle.None : DisplayStyle.Flex;
            bool barIbu = s.MalamKe >= 1 || barIbuDipanggil;
            blokIbu.style.display = barIbu ? tampil : DisplayStyle.None;
            titik.style.display = jamBlok.style.display = senterBaris.style.display = prompt.style.display = tampil;
            kertasTujuan.style.display = tujuan.text.Length == 0 ? DisplayStyle.None : tampil;
            isiIbu.style.width = Length.Percent(Mathf.Clamp(s.KondisiIbu, 0, 100));
            string mundur = TeksHitungMundur(s);
            hitungMundur.text = mundur;
            hitungMundur.style.display = mundur.Length == 0 ? DisplayStyle.None : tampil;

            AturPrompt(pemain != null && pemain.Bersembunyi ? "[E] Keluar     [Spasi] Tahan napas"
                : interaksi != null && interaksi.Sasaran != null ? $"[E] {interaksi.Sasaran.Prompt}" : "");
            jam.text = JamGim.Format(s.MenitGim);
            malam.text = s.MalamKe >= 1 ? KalenderJawa.NamaMalam(s.MalamKe) : "";
            malam.style.display = malam.text.Length == 0 ? DisplayStyle.None : DisplayStyle.Flex;

            isiBaterai.style.width = Length.Percent(Mathf.Clamp(s.BateraiPersen, 0f, 100f));
            isiBaterai.style.backgroundColor = s.BateraiPersen <= 20f ? Darah : Terang;

            float napas = SisaNapas();
            blokNapas.style.display = napas >= 0f && !gm.Sinematik ? DisplayStyle.Flex : DisplayStyle.None;
            if (napas >= 0f) isiNapas.style.width = Length.Percent(napas * 100f);

            blokKerekan.style.display = kerekanAktif && !gm.Sinematik ? DisplayStyle.Flex : DisplayStyle.None;
            if (kerekanAktif)
            {
                isiTarik.style.width = Length.Percent(Mathf.Clamp01(kerekanProgres) * 100f);
                penandaTempo.style.left = Length.Percent(Mathf.Clamp01(kerekanKecepatan / (1.25f * Core.KerekanSumur.KecepatanTarikMaks)) * 100f);
            }

            if (sisaNotifikasi > 0f)
            {
                sisaNotifikasi -= Time.unscaledDeltaTime;
                if (sisaNotifikasi > 0f) return;
                AturNotifikasi("");
                if (antrean.Count == 0) pesanTerakhir = null;   // pesan yang sama boleh tampil lagi nanti
            }
            else if (antrean.Count > 0)
            {
                AturNotifikasi(antrean.Dequeue());
                sisaNotifikasi = LamaNotifikasi;
            }
        }

        // Bar napas tampil selama menahan napas dan selama napas belum pulih penuh; -1 = sembunyi.
        float SisaNapas()
        {
            if (pemain == null) return -1f;
            var n = pemain.Napas;
            if (!n.SedangMenahan && n.Sisa >= Napas.BatasDetik) return -1f;
            return n.Sisa / Napas.BatasDetik;
        }

        // Game Story Malam 2: hitung mundur menuju weton Ibu, Selasa Kliwon (Malam 7).
        static string TeksHitungMundur(GameState s)
        {
            if (!KalenderJawa.HitungMundurBerjalan(s)) return "";
            int sisa = KalenderJawa.SisaMalamKeSelasaKliwon(s.MalamKe);
            string teks = sisa == 0 ? "Malam ini Selasa Kliwon" : $"Selasa Kliwon: {sisa} malam lagi";
            if (s.MalamKe == 7)
                return $"Malam ini Selasa Kliwon\nTengah malam: {Mathf.CeilToInt(JamGim.SisaDetikMalam7(s) / 60f)} menit lagi";
            if (s.MalamKe != 6 || s.HasilSidang != HasilSidang.Belum) return teks;
            // Menit nyata sampai warga berkumpul pukul 21.00 (Malam 6 punya laju jam sendiri).
            int menit = Mathf.CeilToInt((JamGim.Batas(6) - s.MenitGim) * JamGim.DetikPerJamGim(6) / 60f / 60f);
            return teks + "\n" + (menit <= 0 ? "Warga berkumpul sekarang!" : $"Warga berkumpul pukul 21.00: {menit} menit lagi");
        }
    }
}
