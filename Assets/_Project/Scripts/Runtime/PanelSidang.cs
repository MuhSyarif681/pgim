using System.Collections;
using System.Collections.Generic;
using TheSending.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    public enum JawabanSidang { Item, Diam, Menuduh }

    // Sidang Warga (Malam 6): satu tuduhan, pemain memilih item Papan Bukti, diam, atau ikut menuduh. Esc tidak menutup.
    public class PanelSidang : MonoBehaviour
    {
        VisualElement panel;
        Label label, judul;
        ScrollView daftar;
        bool dijawab;

        public bool Terbuka => panel != null && panel.style.display == DisplayStyle.Flex;
        public JawabanSidang Jawaban { get; private set; }
        public ItemPapan Item { get; private set; }

        void Awake()
        {
            var akar = UiTk.BuatDokumen(transform, "Sidang", 22);   // di atas panel dialog
            panel = UiTk.Kotak(akar);
            panel.style.position = Position.Absolute;
            panel.style.left = panel.style.top = panel.style.right = panel.style.bottom = 0;
            panel.style.backgroundColor = new Color(0f, 0f, 0f, 0.8f);
            panel.style.alignItems = Align.Center;
            panel.style.justifyContent = Justify.Center;
            var kertas = UiTk.Kotak(panel);
            kertas.style.width = Length.Percent(84);
            kertas.style.height = Length.Percent(86);
            label = UiTk.Teks(kertas, "");
            label.style.fontSize = 22;
            label.style.letterSpacing = 4;
            label.style.color = (Color)new Color32(0xCD, 0xBF, 0x9F, 255);
            judul = UiTk.Teks(kertas, "", "judul-besar");
            judul.style.fontSize = 40;
            judul.style.whiteSpace = WhiteSpace.Normal;
            judul.style.unityTextAlign = TextAnchor.UpperLeft;
            judul.style.marginBottom = 20;
            daftar = UiTk.Gulir(kertas);
            daftar.style.flexGrow = 1;
            daftar.style.flexBasis = 0;
            daftar.contentContainer.style.flexDirection = FlexDirection.Row;
            daftar.contentContainer.style.flexWrap = Wrap.Wrap;
            panel.style.display = DisplayStyle.None;
        }

        public IEnumerator Tanya(string tuduhan, IReadOnlyList<ItemPapan> pilihan, GameState s, DataJurnal jurnal)
        {
            var gm = GameManager.Instance;
            if (Terbuka || gm == null) yield break;
            daftar.contentContainer.Clear();
            judul.text = tuduhan;
            dijawab = false;

            Button pertama = null;
            foreach (var item in pilihan)
            {
                var it = item;
                var t = KartuBukti(it, s, jurnal, () => Jawab(JawabanSidang.Item, it));
                pertama ??= t;
            }
            Pilihan("Diam saja", () => Jawab(JawabanSidang.Diam, default));
            Pilihan("Ikut menuduh", () => Jawab(JawabanSidang.Menuduh, default));

            panel.style.display = DisplayStyle.Flex;
            gm.Jeda(true);
            gm.KursorBebas = true;
            panel.schedule.Execute(() => UiTk.Pilih(pertama ?? daftar.Q<Button>()));
            while (!dijawab) yield return null;
        }

        static void Ukuran(Button t)
        {
            t.style.width = Length.Percent(32);
            t.style.marginRight = Length.Percent(0.5f);
            t.style.marginBottom = 14;
        }

        Button KartuBukti(ItemPapan item, GameState s, DataJurnal jurnal, System.Action klik)
        {
            string cap, kelas, judulTeks, isi;
            var entri = item.IsKatanya ? (jurnal != null ? jurnal.Katanya : null) : (jurnal != null ? jurnal.Bukti : null);
            judulTeks = Judul(entri, item.Indeks);
            isi = entri != null && item.Indeks < entri.Length && entri[item.Indeks] != null ? entri[item.Indeks].Isi : "";
            bool pudar = false;
            if (!item.IsKatanya) { cap = "BUKTI"; kelas = "cap-bukti"; judulTeks = $"B{item.Indeks + 1} {judulTeks}"; }
            else
            {
                var st = s.StatusKatanya[item.Indeks];
                cap = st == StatusInfo.Bukti ? "BUKTI" : st == StatusInfo.Terbantahkan ? "<s>TERBANTAHKAN</s>" : "KATANYA";
                kelas = st == StatusInfo.Bukti ? "cap-bukti" : st == StatusInfo.Terbantahkan ? "cap-terbantah" : "cap-katanya";
                pudar = st != StatusInfo.Bukti;
                judulTeks = $"K{item.Indeks + 1} {judulTeks}";
            }
            var t = UiTk.Tombol(daftar, "", klik, "tombol-kertas");
            Ukuran(t);
            t.style.alignItems = Align.FlexStart;
            t.style.unityTextAlign = TextAnchor.UpperLeft;
            if (pudar) t.style.opacity = 0.7f;
            UiTk.Teks(t, cap, "cap", kelas);
            var j = UiTk.Teks(t, judulTeks, "tangan");
            j.style.fontSize = 30;
            j.style.whiteSpace = WhiteSpace.Normal;
            var l = UiTk.Teks(t, isi ?? "");
            l.style.fontSize = 22;
            l.style.whiteSpace = WhiteSpace.Normal;
            foreach (var e in new[] { j, l }) e.style.color = (Color)new Color32(0x2A, 0x1D, 0x12, 255);
            return t;
        }

        void Pilihan(string teks, System.Action klik)
        {
            var t = UiTk.Tombol(daftar, teks, klik, "tombol");
            Ukuran(t);
            t.style.color = (Color)new Color32(0xE6, 0xE0, 0xD1, 255);
            t.style.backgroundColor = (Color)new Color32(0x8A, 0x1A, 0x12, 255);
        }

        static string Judul(EntriJurnal[] entri, int i) =>
            entri != null && i < entri.Length && entri[i] != null && !string.IsNullOrEmpty(entri[i].Judul) ? entri[i].Judul : "(belum ditulis)";

        void Jawab(JawabanSidang jawaban, ItemPapan item)
        {
            if (!Terbuka) return;
            Jawaban = jawaban;
            Item = item;
            Tutup();
        }

        // Panel dimatikan atau dihancurkan saat terbuka (misalnya ganti scene): lepaskan jeda.
        void OnDisable() => Tutup();

        void Tutup()
        {
            if (!Terbuka) return;
            panel.style.display = DisplayStyle.None;
            UiTk.Pilih(null);
            dijawab = true;
            if (GameManager.Instance != null) { GameManager.Instance.KursorBebas = false; GameManager.Instance.Jeda(false); }
        }
    }
}
