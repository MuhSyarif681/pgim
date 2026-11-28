using System;
using System.Text;
using TheSending.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    // Puzzle aksara Jawa (Game Story Malam 2): tulisan di boneka dibaca suku demi suku dengan tabel Halaman 2.
    // Tombol 1-4 memilih bacaan suku yang ditandai. Esc menutup tanpa kehilangan kemajuan (dibuka lagi dari boneka).
    // Gambar aksara belum ada (tools/render-aksara.sh belum dijalankan): suku tampil sebagai bacaannya dalam kurung
    // siku dan tabel sebagai teks, supaya alur tetap bisa diuji.
    public class PanelAksara : MonoBehaviour
    {
        static readonly Color Tinta = new Color32(0x2A, 0x1D, 0x12, 255), Darah = new Color32(0x8A, 0x1A, 0x12, 255), Kayu = new Color32(0x7B, 0x5B, 0x3A, 255);
        const string Petunjuk = "[1-4] pilih bacaan aksara yang ditandai     [Esc] tutup";
        const string TabelPengganti =
            "ha  na  ca  ra  ka\nda  ta  sa  wa  la\npa  dha  ja  ya  nya\nma  ga  ba  tha  nga\n\n" +
            "wulu = i, taling = e, taling tarung = o,\npangkon = mati, pasangan = dua konsonan\n\n(gambar tabel belum dipasang)";

        [SerializeField] Texture2D tabel;
        [SerializeField] Texture2D[] gambarSuku = new Texture2D[0];   // urutan BacaanAksara.Kata, 9 gambar

        VisualElement panel;
        VisualElement[] bingkai;
        Label[] bacaanSuku;
        Label pilihan, pesan;
        readonly BacaanAksara bacaan = new BacaanAksara();
        string[] pilihanSekarang = new string[0];
        Action saatSelesai;
        int frameBuka;

        public bool Terbuka => panel != null && panel.style.display == DisplayStyle.Flex;

        static void Garis(VisualElement e, float tebal, Color warna)
        {
            e.style.borderTopWidth = e.style.borderBottomWidth = e.style.borderLeftWidth = e.style.borderRightWidth = tebal;
            e.style.borderTopColor = e.style.borderBottomColor = e.style.borderLeftColor = e.style.borderRightColor = warna;
        }

        void Awake()
        {
            var akar = UiTk.BuatDokumen(transform, "Aksara", 16);
            panel = UiTk.Kotak(akar);
            panel.style.position = Position.Absolute;
            panel.style.left = panel.style.top = panel.style.right = panel.style.bottom = 0;
            panel.style.backgroundColor = new Color(0f, 0f, 0f, 0.67f);
            panel.style.alignItems = Align.Center;
            panel.style.justifyContent = Justify.Center;
            var kertas = UiTk.Kotak(panel, "kertas");
            kertas.style.width = 1700;
            kertas.style.maxWidth = Length.Percent(95);
            var judul = UiTk.Teks(kertas, "Tulisan di Boneka", "judul-besar");
            judul.style.fontSize = 46;
            judul.style.marginBottom = 20;

            var isi = UiTk.Kotak(kertas);
            isi.style.flexDirection = FlexDirection.Row;
            var kiri = UiTk.Kotak(isi);
            kiri.style.flexGrow = 1;
            kiri.style.flexBasis = 0;
            var kanan = UiTk.Kotak(isi);
            kanan.style.width = 520;
            kanan.style.marginLeft = 32;
            if (tabel != null)
            {
                var g = UiTk.Kotak(kanan);
                g.style.height = 560;
                Warnai(g, tabel);
            }
            else UiTk.Teks(kanan, TabelPengganti).style.whiteSpace = WhiteSpace.Normal;

            bingkai = new VisualElement[BacaanAksara.JumlahSuku];
            bacaanSuku = new Label[BacaanAksara.JumlahSuku];
            int i = 0;
            for (int k = 0; k < BacaanAksara.Kata.Length; k++)
            {
                var baris = UiTk.Kotak(kiri);
                baris.style.flexDirection = FlexDirection.Row;
                baris.style.marginBottom = 16;
                for (int n = 0; n < BacaanAksara.Kata[k].Length; n++, i++)
                    Suku(baris, i, BacaanAksara.Kata[k][n]);
            }

            pilihan = UiTk.Teks(kiri, "");
            pilihan.style.whiteSpace = WhiteSpace.Normal;
            pilihan.style.fontSize = 30;
            pilihan.style.paddingTop = pilihan.style.paddingBottom = pilihan.style.paddingLeft = pilihan.style.paddingRight = 14;
            Garis(pilihan, 2, Kayu);
            pesan = UiTk.Teks(kiri, "");
            pesan.style.whiteSpace = WhiteSpace.Normal;
            pesan.style.fontSize = 24;
            pesan.style.marginTop = 12;
            panel.style.display = DisplayStyle.None;
        }

        // Gambar aksara berwarna putih: diwarnai tinta supaya terbaca di kertas.
        static void Warnai(VisualElement e, Texture2D tekstur)
        {
            e.style.backgroundImage = new StyleBackground(tekstur);
            e.style.unityBackgroundImageTintColor = Tinta;
            e.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit;
        }

        // Kata pertama di baris atas, kata kedua di baris bawah. Kotak berisi gambar aksara; bacaannya tampil di bawah kotak.
        void Suku(VisualElement baris, int i, string suku)
        {
            var kolom = UiTk.Kotak(baris);
            kolom.style.width = 110;
            kolom.style.marginRight = 14;
            bingkai[i] = UiTk.Kotak(kolom);
            bingkai[i].style.height = 130;
            bingkai[i].style.justifyContent = Justify.Center;
            if (i < gambarSuku.Length && gambarSuku[i] != null) Warnai(bingkai[i], gambarSuku[i]);
            else
            {
                var l = UiTk.Teks(bingkai[i], $"[{suku}]");
                l.style.unityTextAlign = TextAnchor.MiddleCenter;
                l.style.color = Tinta;
            }
            bacaanSuku[i] = UiTk.Teks(kolom, "", "tangan");
            bacaanSuku[i].style.unityTextAlign = TextAnchor.MiddleCenter;
            bacaanSuku[i].style.color = Darah;
            bacaanSuku[i].style.minHeight = 40;
        }

        public void Buka(Action selesai)
        {
            var gm = GameManager.Instance;
            if (Terbuka || gm == null || gm.Dijeda || bacaan.Selesai) return;
            saatSelesai = selesai;
            frameBuka = Time.frameCount;   // tombol E yang membuka panel tidak ikut terbaca
            pesan.text = Petunjuk;
            panel.style.display = DisplayStyle.Flex;
            gm.Jeda(true);
            Perbarui();
        }

        void Update()
        {
            if (!Terbuka || Time.frameCount == frameBuka) return;
            var gm = GameManager.Instance;
            if (gm == null) return;
            var k = gm.Kontrol;
            if (k.JedaMenu.WasPressedThisFrame())
            {
                Tutup();
                return;
            }
            for (int i = 0; i < pilihanSekarang.Length && i < k.PilihanAngka.Length; i++)
            {
                if (!k.PilihanAngka[i].WasPressedThisFrame()) continue;
                Pilih(pilihanSekarang[i]);
                return;
            }
        }

        void Pilih(string suku)
        {
            if (!bacaan.Pilih(suku))
            {
                pesan.text = "Bukan itu. Cocokkan bentuknya dengan tabel.\n" + Petunjuk;
                return;
            }
            pesan.text = Petunjuk;
            Perbarui();
            if (!bacaan.Selesai) return;
            Tutup();
            var selesai = saatSelesai;
            saatSelesai = null;
            selesai?.Invoke();
        }

        void Perbarui()
        {
            int i = 0;
            foreach (var kata in BacaanAksara.Kata)
                foreach (var suku in kata)
                {
                    Garis(bingkai[i], 3, i == bacaan.Terbaca ? Darah : new Color(0.48f, 0.36f, 0.23f, 0.35f));
                    bacaanSuku[i].text = i < bacaan.Terbaca ? suku : "";
                    i++;
                }
            if (bacaan.Selesai)
            {
                pilihanSekarang = new string[0];
                pilihan.text = "";
                return;
            }
            pilihanSekarang = AksaraJawa.Pilihan(bacaan.SukuSekarang);
            var sb = new StringBuilder("Aksara yang ditandai dibaca:\n");
            for (int n = 0; n < pilihanSekarang.Length; n++) sb.Append($"{n + 1}. {pilihanSekarang[n]}     ");
            pilihan.text = sb.ToString();
        }

        // Panel dimatikan atau dihancurkan saat terbuka (misalnya ganti scene): lepaskan jeda.
        void OnDisable() => Tutup();

        void Tutup()
        {
            if (!Terbuka) return;
            panel.style.display = DisplayStyle.None;
            if (GameManager.Instance != null) GameManager.Instance.Jeda(false);
        }
    }
}
