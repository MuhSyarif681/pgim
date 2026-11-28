using System.Collections.Generic;
using TheSending.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    // Jurnal (Tab): buku terbuka dua halaman, tiga pembatas. Kiri daftar entri, kanan isi lengkap; keduanya bisa digulir.
    public class PanelJurnal : MonoBehaviour
    {
        enum Tab { PapanBukti, BukuHarian, Catatan }

        // Satu baris daftar kiri. Header/pudar tidak bisa dipilih.
        class Baris
        {
            public string Cap, KelasCap, Nomor, Judul, Isi;
            public bool Tangan, Header, Pudar;
            public bool Bisa => !Header && !Pudar;
        }

        static readonly EntriJurnal Kosong = new EntriJurnal { Judul = "(belum ditulis)", Isi = "" };
        static readonly Color Tinta = new Color32(0x2A, 0x1D, 0x12, 255);
        static readonly Color Karat = new Color32(0x6B, 0x2A, 0x1A, 255);
        static readonly Color Darah = new Color32(0x8A, 0x1A, 0x12, 255);
        static readonly string[] NamaTab = { "1 PAPAN BUKTI", "2 BUKU HARIAN", "3 CATATAN" };

        [SerializeField] DataJurnal data;

        VisualElement layar, kiri, kanan;
        VisualElement[] pembatas = new VisualElement[3];
        Label judulKiri, ketKiri, nomorKanan, judulKanan, isiKanan;
        VisualElement legenda;
        ScrollView gulirKiri, gulirKanan;
        readonly List<Baris> baris = new List<Baris>();
        readonly List<VisualElement> elemen = new List<VisualElement>();
        Tab tab;
        int pilih = -1;

        public bool Terbuka => layar != null && layar.style.display == DisplayStyle.Flex;

        void Awake()
        {
            var akar = UiTk.BuatDokumen(transform, "Jurnal", 15);
            layar = UiTk.Kotak(akar);
            Penuh(layar);
            layar.style.backgroundColor = new Color(0f, 0f, 0f, 0.67f);

            var buku = UiTk.Kotak(layar, "kertas");
            buku.style.position = Position.Absolute;
            buku.style.left = Length.Percent(6);
            buku.style.right = 230; // ruang kolom pembatas (label ~190 px + geser 8 px) agar tidak keluar layar
            buku.style.top = Length.Percent(7);
            buku.style.bottom = Length.Percent(9);
            buku.style.flexDirection = FlexDirection.Row;
            buku.style.paddingLeft = buku.style.paddingRight = buku.style.paddingTop = buku.style.paddingBottom = 0;
            buku.style.overflow = Overflow.Visible;
            buku.style.rotate = new Rotate(0);

            kiri = Halaman(buku);
            judulKiri = UiTk.Teks(kiri, "");
            Syne(judulKiri, 30);
            ketKiri = UiTk.Teks(kiri, "");
            Isi(ketKiri, 22, new Color32(0x5A, 0x46, 0x30, 255));
            ketKiri.style.marginBottom = 10;
            legenda = UiTk.Kotak(kiri);
            legenda.style.flexDirection = FlexDirection.Row;
            legenda.style.marginBottom = 14;
            legenda.style.flexShrink = 0;
            Cap(legenda, "BUKTI", "cap-bukti").style.marginRight = 14;
            Cap(legenda, "KATANYA", "cap-katanya").style.marginRight = 14;
            Cap(legenda, "<s>TERBANTAHKAN</s>", "cap-terbantah");
            gulirKiri = Gulir(kiri);

            kanan = Halaman(buku);
            nomorKanan = UiTk.Teks(kanan, "");
            Syne(nomorKanan, 22);
            nomorKanan.style.color = Karat;
            judulKanan = UiTk.Teks(kanan, "");
            Isi(judulKanan, 30, Tinta);
            judulKanan.enableRichText = false;
            judulKanan.style.marginBottom = 14;
            gulirKanan = Gulir(kanan);
            isiKanan = UiTk.Teks(gulirKanan, "");
            Isi(isiKanan, 24, Tinta);
            isiKanan.enableRichText = false;

            // Pembatas di tepi kanan buku.
            var kolom = UiTk.Kotak(buku);
            kolom.style.position = Position.Absolute;
            kolom.style.left = Length.Percent(100);
            kolom.style.top = Length.Percent(8);
            for (int i = 0; i < 3; i++)
            {
                int nomor = i;
                var p = UiTk.Kotak(kolom);
                p.style.paddingTop = p.style.paddingBottom = 18;
                p.style.paddingLeft = p.style.paddingRight = 14;
                p.style.marginBottom = 8;
                p.style.borderLeftWidth = 2;
                p.style.borderLeftColor = new Color(0, 0, 0, 0.2f);
                p.RegisterCallback<ClickEvent>(_ => KeTab(nomor));
                var t = UiTk.Teks(p, NamaTab[i]);
                t.pickingMode = PickingMode.Ignore;
                Syne(t, 20);
                pembatas[i] = p;
            }

            var kaki = UiTk.Teks(layar, "[1] [2] [3] pembatas    [W/S] pilih    [Tab]/[Esc] tutup");
            kaki.style.position = Position.Absolute;
            kaki.style.left = kaki.style.right = 0;
            kaki.style.bottom = Length.Percent(3);
            kaki.style.unityTextAlign = TextAnchor.MiddleCenter;
            Syne(kaki, 22);
            kaki.style.opacity = 0.7f;

            if (data == null)
                Debug.LogWarning("PanelJurnal tanpa DataJurnal: semua entri tampil sebagai '(belum ditulis)'.", this);
            layar.style.display = DisplayStyle.None;
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            var k = gm.Kontrol;

            // Tab membuka dan menutup; Esc juga menutup (K3).
            bool tombolJurnal = k.Jurnal.WasPressedThisFrame();
            if (Terbuka && (tombolJurnal || k.JedaMenu.WasPressedThisFrame())) Tutup();
            else if (tombolJurnal && !gm.Dijeda)
            {
                layar.style.display = DisplayStyle.Flex;
                gm.Jeda(true);
                Gambar(gm.State);
            }
            if (!Terbuka) return;

            for (int i = 0; i < 3; i++)
                if (k.PilihanAngka[i].WasPressedThisFrame()) KeTab(i);

            var kb = Keyboard.current;
            if (kb == null) return;
            if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame) Geser(-1);
            else if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame) Geser(1);
        }

        // Panel dimatikan atau dihancurkan saat Jurnal terbuka (misalnya ganti scene): lepaskan jeda.
        void OnDisable() => Tutup();

        void Tutup()
        {
            if (!Terbuka) return;
            layar.style.display = DisplayStyle.None;
            if (GameManager.Instance != null) GameManager.Instance.Jeda(false);
        }

        void KeTab(int i)
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            tab = (Tab)i;
            Gambar(gm.State);
        }

        void Geser(int arah)
        {
            for (int i = pilih + arah; i >= 0 && i < baris.Count; i += arah)
                if (baris[i].Bisa) { Pilih(i); return; }
        }

        void Gambar(GameState s)
        {
            baris.Clear();
            elemen.Clear();
            gulirKiri.Clear();
            gulirKiri.scrollOffset = Vector2.zero;
            if (tab == Tab.PapanBukti) IsiPapan(s);
            else if (tab == Tab.BukuHarian) IsiDiary(s);
            else IsiCatatan();

            for (int i = 0; i < 3; i++)
            {
                bool aktif = i == (int)tab;
                pembatas[i].style.backgroundColor = aktif ? Darah : (Color)new Color32(0xCD, 0xBB, 0x90, 255);
                pembatas[i].style.translate = new Translate(aktif ? 8 : 0, 0);
                pembatas[i][0].style.color = aktif ? Color.white : Tinta;
            }
            legenda.style.display = tab == Tab.PapanBukti ? DisplayStyle.Flex : DisplayStyle.None;
            judulKiri.text = tab == Tab.PapanBukti ? "Papan Bukti" : tab == Tab.BukuHarian ? "Buku Harian Bapak" : "Catatan";
            ketKiri.text = tab == Tab.PapanBukti
                ? "Semua yang Raka temukan dan dengar. Hanya BUKTI yang bisa dipakai membela seseorang. KATANYA hanya gosip, dan bisa terbantahkan oleh bukti."
                : tab == Tab.BukuHarian ? "Halaman-halaman yang sobek dan ditemukan kembali." : "Catatan Bapak dan catatan Raka.";

            bool ada = baris.Exists(b => b.Bisa);
            if (tab != Tab.Catatan && !ada)
            {
                var kosong = UiTk.Teks(gulirKiri, tab == Tab.PapanBukti ? "Belum ada informasi." : "Belum ada halaman yang ditemukan.");
                Isi(kosong, 24, Tinta);
            }
            foreach (var b in baris) elemen.Add(BuatBaris(b));

            pilih = -1;
            int pertama = baris.FindIndex(b => b.Bisa);
            if (pertama >= 0) Pilih(pertama);
            else
            {
                nomorKanan.text = judulKanan.text = isiKanan.text = "";
                gulirKanan.scrollOffset = Vector2.zero;
            }
        }

        void IsiPapan(GameState s)
        {
            var d = data;
            for (int m = 0; m < Kode.JumlahMedia; m++)
            {
                if (!s.MediaDitemukan[m]) continue;
                string status = s.MediaDinetralkan[m] ? " (dinetralkan)" : s.MediaDiserahkan[m] ? " (diserahkan)" : "";
                var e = Entri(d != null ? d.Media : null, m);
                baris.Add(new Baris { Cap = "MEDIA", KelasCap = "cap-media", Nomor = $"MEDIA M{m + 1}", Judul = $"M{m + 1} {e.Judul}{status}", Isi = e.Isi });
            }
            for (int b = 0; b < Kode.JumlahBukti; b++)
            {
                if (!s.BuktiKunci[b]) continue;
                var e = Entri(d != null ? d.Bukti : null, b);
                baris.Add(new Baris { Cap = "BUKTI", KelasCap = "cap-bukti", Nomor = $"BUKTI B{b + 1}", Judul = $"B{b + 1} {e.Judul}", Isi = e.Isi });
            }
            foreach (var id in s.Foto)
                baris.Add(new Baris { Cap = "FOTO", KelasCap = "cap-foto", Nomor = "FOTO", Judul = PapanBukti.JudulFoto(id), Isi = "" });
            for (int k = 0; k < Kode.JumlahKatanya; k++)
            {
                if (!s.KatanyaDiketahui[k]) continue;
                var st = s.StatusKatanya[k];
                var e = Entri(d != null ? d.Katanya : null, k);
                string cap = LabelStatus(st);
                baris.Add(new Baris
                {
                    Cap = cap,
                    KelasCap = st == StatusInfo.Bukti ? "cap-bukti" : st == StatusInfo.Terbantahkan ? "cap-terbantah" : "cap-katanya",
                    Nomor = $"{cap} K{k + 1}",
                    Judul = $"K{k + 1} {e.Judul}",
                    Isi = e.Isi,
                });
            }
        }

        void IsiDiary(GameState s)
        {
            for (int h = 0; h < Kode.JumlahHalaman; h++)
            {
                bool ada = s.HalamanDiary[h];
                var e = Entri(data != null ? data.HalamanDiary : null, h);
                baris.Add(new Baris
                {
                    Nomor = $"HALAMAN {h + 1}",
                    Judul = ada ? e.Judul : "(belum ditemukan)",
                    Isi = ada ? e.Isi : "",
                    Tangan = true,
                    Pudar = !ada,
                });
            }
        }

        void IsiCatatan()
        {
            baris.Add(new Baris { Header = true, Judul = "CATATAN BAPAK" });
            if (data != null) foreach (var e in data.CatatanBapak) Catat(e ?? Kosong, "CATATAN BAPAK");
            baris.Add(new Baris { Header = true, Judul = "CATATAN RAKA" });
            if (data != null) foreach (var e in data.CatatanRaka) Catat(e ?? Kosong, "CATATAN RAKA");
        }

        void Catat(EntriJurnal e, string nomor) =>
            baris.Add(new Baris { Nomor = nomor, Judul = e.Judul, Isi = e.Isi });

        VisualElement BuatBaris(Baris b)
        {
            var kotak = UiTk.Kotak(gulirKiri);
            kotak.style.flexDirection = FlexDirection.Row;
            kotak.style.alignItems = Align.Center;
            kotak.style.paddingTop = kotak.style.paddingBottom = 10;
            kotak.style.paddingLeft = kotak.style.paddingRight = 8;
            kotak.style.borderBottomWidth = 1;
            kotak.style.borderBottomColor = new Color(0.48f, 0.35f, 0.16f, 0.27f);
            if (b.Header)
            {
                var h = UiTk.Teks(kotak, b.Judul);
                Syne(h, 20);
                h.style.color = Karat;
                kotak.style.marginTop = 10;
                return kotak;
            }
            if (b.Cap != null)
            {
                string teks = b.KelasCap == "cap-terbantah" ? $"<s>{b.Cap}</s>" : b.Cap;
                Cap(kotak, teks, b.KelasCap).style.marginRight = 14;
            }
            else if (b.Nomor != null && b.Tangan)
            {
                var n = UiTk.Teks(kotak, b.Nomor);
                Syne(n, 18);
                n.style.color = Karat;
                n.style.marginRight = 14;
            }
            var j = UiTk.Teks(kotak, b.Judul, b.Tangan ? new[] { "tangan" } : new string[0]);
            Isi(j, 24, Tinta);
            j.style.flexShrink = 1;
            j.enableRichText = false;
            j.style.flexGrow = 1;
            if (b.Pudar) kotak.style.opacity = 0.35f;
            else
            {
                int i = baris.IndexOf(b);
                kotak.RegisterCallback<ClickEvent>(_ => Pilih(i));
            }
            return kotak;
        }

        void Pilih(int i)
        {
            pilih = i;
            for (int n = 0; n < elemen.Count; n++)
                elemen[n].style.backgroundColor = n == i ? new Color(0.54f, 0.1f, 0.07f, 0.12f) : Color.clear;
            var b = baris[i];
            nomorKanan.text = b.Nomor ?? "";
            judulKanan.text = b.Judul;
            judulKanan.EnableInClassList("tangan", b.Tangan);
            isiKanan.EnableInClassList("tangan", b.Tangan);
            isiKanan.text = b.Isi ?? "";
            gulirKanan.scrollOffset = Vector2.zero;
            gulirKiri.ScrollTo(elemen[i]);
        }

        // ---- Bantu tampilan ----

        VisualElement Halaman(VisualElement induk)
        {
            var h = UiTk.Kotak(induk);
            h.style.flexGrow = 1;
            h.style.flexBasis = 0;
            h.style.paddingLeft = h.style.paddingRight = 48;
            h.style.paddingTop = 36;
            h.style.paddingBottom = 32;
            return h;
        }

        ScrollView Gulir(VisualElement induk)
        {
            var g = UiTk.Gulir(induk);
            g.style.flexGrow = 1;
            g.style.flexBasis = 0;
            g.verticalScrollerVisibility = ScrollerVisibility.AlwaysVisible;
            return g;
        }

        static Label Cap(VisualElement induk, string teks, string kelas) =>
            UiTk.Teks(induk, teks, "cap", kelas);

        static void Penuh(VisualElement e)
        {
            e.style.position = Position.Absolute;
            e.style.left = e.style.top = e.style.right = e.style.bottom = 0;
        }

        static void Isi(Label l, int ukuran, Color warna)
        {
            l.style.fontSize = ukuran;
            l.style.color = warna;
            l.style.whiteSpace = WhiteSpace.Normal;
        }

        static void Syne(Label l, int ukuran)
        {
            l.style.fontSize = ukuran;
            var syne = Resources.Load<UnityEngine.TextCore.Text.FontAsset>("Font_SyneMono");
            if (syne != null) l.style.unityFontDefinition = FontDefinition.FromSDFFont(syne);
        }

        static EntriJurnal Entri(EntriJurnal[] daftar, int i) =>
            daftar != null && i < daftar.Length && daftar[i] != null ? daftar[i] : Kosong;

        static string LabelStatus(StatusInfo status) =>
            status == StatusInfo.Bukti ? "BUKTI" : status == StatusInfo.Terbantahkan ? "TERBANTAHKAN" : "KATANYA";
    }
}
