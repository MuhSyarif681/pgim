using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    // Perbandingan tanah kendi dengan sampel makam (Malam 5): tabel Warna/Tekstur/Bau. E atau Esc menutup.
    public class PanelTanah : MonoBehaviour
    {
        static readonly string[] NamaBaris = { "Warna", "Tekstur", "Bau" };

        VisualElement panel;
        Label judulSampel;
        readonly Label[] kendiSel = new Label[3], sampelSel = new Label[3];
        Action saatSelesai;
        int frameBuka;

        public bool Terbuka => panel != null && panel.style.display == DisplayStyle.Flex;

        void Awake()
        {
            var akar = UiTk.BuatDokumen(transform, "Tanah", 16);
            panel = UiTk.Kotak(akar);
            panel.style.position = Position.Absolute;
            panel.style.left = panel.style.top = panel.style.right = panel.style.bottom = 0;
            panel.style.backgroundColor = new Color(0f, 0f, 0f, 0.67f);
            panel.style.alignItems = Align.Center;
            panel.style.justifyContent = Justify.Center;
            var kertas = UiTk.Kotak(panel, "kertas");
            kertas.style.width = 1200;
            kertas.style.paddingLeft = kertas.style.paddingRight = 48;
            var judul = UiTk.Teks(kertas, "Perbandingan Tanah", "judul-besar");
            judul.style.fontSize = 46;
            judul.style.marginBottom = 24;

            var tabel = UiTk.Kotak(kertas);
            Baris(tabel, "", "Tanah kendi", null, true);
            judulSampel = (Label)tabel[0][2];
            for (int i = 0; i < NamaBaris.Length; i++)
            {
                var b = Baris(tabel, NamaBaris[i], "", null, false);
                kendiSel[i] = (Label)b[1];
                sampelSel[i] = (Label)b[2];
            }
            var hasil = UiTk.Teks(kertas, "Tidak cocok.", "cap", "cap-terbantah");
            hasil.style.fontSize = 40;
            hasil.style.alignSelf = Align.FlexStart;
            hasil.style.marginTop = 24;
            hasil.style.unityFontStyleAndWeight = FontStyle.Italic;
            hasil.style.color = (Color)new Color32(0x8A, 0x1A, 0x12, 255);
            var petunjuk = UiTk.Teks(kertas, "[E] / [Esc] tutup");
            petunjuk.style.fontSize = 22;
            petunjuk.style.marginTop = 16;
            panel.style.display = DisplayStyle.None;
        }

        static VisualElement Baris(VisualElement induk, string nama, string kendi, string sampel, bool kepala)
        {
            var b = UiTk.Kotak(induk);
            b.style.flexDirection = FlexDirection.Row;
            b.style.paddingTop = b.style.paddingBottom = 10;
            b.style.borderBottomWidth = 1;
            b.style.borderBottomColor = (Color)new Color32(0x7B, 0x5B, 0x3A, 255);
            for (int i = 0; i < 3; i++)
            {
                var l = UiTk.Teks(b, i == 0 ? nama : i == 1 ? kendi : "", kepala ? "tangan" : "teks");
                l.style.flexBasis = 0;
                l.style.flexGrow = i == 0 ? 0.6f : 1;
                l.style.whiteSpace = WhiteSpace.Normal;
                l.style.color = (Color)new Color32(0x2A, 0x1D, 0x12, 255);
            }
            return b;
        }

        public void Buka(int sampel, string[] kendi, string[] sampelTeks, Action selesai)
        {
            var gm = GameManager.Instance;
            if (Terbuka || gm == null) return;
            saatSelesai = selesai;
            frameBuka = Time.frameCount;   // tombol E yang membuka panel tidak ikut terbaca
            judulSampel.text = $"Sampel {sampel + 1}";
            for (int i = 0; i < 3; i++)
            {
                kendiSel[i].text = i < kendi.Length ? kendi[i] : "";
                sampelSel[i].text = i < sampelTeks.Length ? sampelTeks[i] : "";
            }
            panel.style.display = DisplayStyle.Flex;
            gm.Jeda(true);
        }

        void Update()
        {
            if (!Terbuka || Time.frameCount == frameBuka) return;
            var kb = Keyboard.current;
            if (kb != null && (kb.eKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame)) Tutup();
        }

        // Panel dimatikan atau dihancurkan saat terbuka (misalnya ganti scene): lepaskan jeda.
        void OnDisable() => Tutup();

        void Tutup()
        {
            if (!Terbuka) return;
            panel.style.display = DisplayStyle.None;
            if (GameManager.Instance != null) GameManager.Instance.Jeda(false);
            var selesai = saatSelesai;
            saatSelesai = null;
            selesai?.Invoke();
        }
    }
}
