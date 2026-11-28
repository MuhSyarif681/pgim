using TheSending.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    // Gembok 4 angka lemari ayah (Game Story Malam 1). Angka diketik; kode dicek oleh GembokLemari di Core.
    public class PanelGembok : MonoBehaviour
    {
        const int JumlahAngka = 4;
        const string Petunjuk = "Ketik 4 angka.   [Backspace] hapus   [Esc] batal";

        [SerializeField] Hud hud;

        VisualElement panel;
        readonly Label[] roda = new Label[JumlahAngka];
        Label petunjuk;
        string kode = "";

        public bool Terbuka => panel != null && panel.style.display == DisplayStyle.Flex;

        void Awake()
        {
            var akar = UiTk.BuatDokumen(transform, "Gembok", 16);
            panel = UiTk.Kotak(akar);
            panel.style.position = Position.Absolute;
            panel.style.left = panel.style.top = panel.style.right = panel.style.bottom = 0;
            panel.style.backgroundColor = new Color(0f, 0f, 0f, 0.67f);
            panel.style.alignItems = Align.Center;
            panel.style.justifyContent = Justify.Center;
            var kertas = UiTk.Kotak(panel, "kertas");
            kertas.style.width = 900;
            kertas.style.alignItems = Align.Center;
            var judul = UiTk.Teks(kertas, "Gembok Lemari Bapak", "judul-besar");
            judul.style.fontSize = 46;
            var baris = UiTk.Kotak(kertas);
            baris.style.flexDirection = FlexDirection.Row;
            baris.style.marginTop = baris.style.marginBottom = 36;
            for (int i = 0; i < JumlahAngka; i++)
            {
                var r = UiTk.Teks(baris, "_");
                r.style.width = 130;
                r.style.height = 190;
                r.style.marginLeft = r.style.marginRight = 12;
                r.style.unityTextAlign = TextAnchor.MiddleCenter;
                r.style.fontSize = 110;
                r.style.color = (Color)new Color32(0xE6, 0xE0, 0xD1, 255);
                r.style.backgroundColor = (Color)new Color32(0x3B, 0x27, 0x16, 255);   // satu warna, tanpa gradasi
                r.style.borderTopWidth = r.style.borderBottomWidth = r.style.borderLeftWidth = r.style.borderRightWidth = 4;
                var syne = Resources.Load<UnityEngine.TextCore.Text.FontAsset>("Font_SyneMono");
                if (syne != null) r.style.unityFontDefinition = FontDefinition.FromSDFFont(syne);
                roda[i] = r;
            }
            petunjuk = UiTk.Teks(kertas, "");
            petunjuk.style.whiteSpace = WhiteSpace.Normal;
            petunjuk.style.unityTextAlign = TextAnchor.MiddleCenter;
            petunjuk.style.fontSize = 24;
            panel.style.display = DisplayStyle.None;
        }

        public void Buka()
        {
            var gm = GameManager.Instance;
            if (Terbuka || gm == null || gm.Dijeda) return;
            kode = "";
            petunjuk.text = Petunjuk;
            panel.style.display = DisplayStyle.Flex;
            gm.Jeda(true);
            Gambar();
        }

        void Update()
        {
            if (!Terbuka) return;
            var gm = GameManager.Instance;
            var kb = Keyboard.current;
            if (gm == null || kb == null) return;

            if (gm.Kontrol.JedaMenu.WasPressedThisFrame())
            {
                Tutup();
                return;
            }
            if (kb.backspaceKey.wasPressedThisFrame && kode.Length > 0) kode = kode.Substring(0, kode.Length - 1);
            for (int d = 0; d <= 9 && kode.Length < JumlahAngka; d++)
            {
                // Di enum Key, Digit1..Digit9 berurutan lalu Digit0; Numpad0..Numpad9 berurutan.
                Key atas = d == 0 ? Key.Digit0 : Key.Digit1 + (d - 1);
                if (kb[atas].wasPressedThisFrame || kb[Key.Numpad0 + d].wasPressedThisFrame) kode += d;
            }
            if (kode.Length == JumlahAngka) Coba(gm);
            Gambar();
        }

        void Coba(GameManager gm)
        {
            if (GembokLemari.Buka(gm.State, kode))
            {
                Tutup();
                if (hud != null) hud.Tampilkan("Gembok terbuka.");
                return;
            }
            kode = "";
            petunjuk.text = "Gembok tidak terbuka.\n" + Petunjuk;
        }

        // Panel dimatikan atau dihancurkan saat terbuka: lepaskan jeda.
        void OnDisable() => Tutup();

        void Tutup()
        {
            if (!Terbuka) return;
            panel.style.display = DisplayStyle.None;
            if (GameManager.Instance != null) GameManager.Instance.Jeda(false);
        }

        void Gambar()
        {
            for (int i = 0; i < JumlahAngka; i++)
            {
                roda[i].text = i < kode.Length ? kode[i].ToString() : "_";
                var w = i == kode.Length ? (Color)new Color32(0x8A, 0x1A, 0x12, 255) : (Color)new Color32(0x1C, 0x12, 0x0A, 255);
                roda[i].style.borderTopColor = roda[i].style.borderBottomColor = roda[i].style.borderLeftColor = roda[i].style.borderRightColor = w;
            }
        }
    }
}
