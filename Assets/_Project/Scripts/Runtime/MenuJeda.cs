using UnityEngine;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    // Menu jeda di scene gameplay. Esc membuka dan menutup; saat pengaturan terbuka, Esc kembali ke menu jeda.
    // Jalan lebih dulu dari panel lain: Esc yang menutup Jurnal, inventaris, atau gembok dibaca di sini saat gim
    // masih dijeda, jadi Esc yang sama tidak ikut membuka menu jeda.
    [DefaultExecutionOrder(-50)]
    public class MenuJeda : MonoBehaviour
    {
        [SerializeField] PanelPengaturan pengaturan;

        VisualElement latar, kertas;
        Button tombolLanjut;

        public bool Terbuka => latar != null && latar.style.display == DisplayStyle.Flex;

        void Awake()
        {
            var akar = UiTk.BuatDokumen(transform, "MenuJeda", 50);
            latar = UiTk.Kotak(akar);   // menelan klik ke dunia di belakangnya
            latar.style.position = Position.Absolute;
            latar.style.left = latar.style.right = latar.style.top = latar.style.bottom = 0;
            latar.style.backgroundColor = new Color(0f, 0f, 0f, 0.8f);
            latar.style.alignItems = Align.Center;
            latar.style.justifyContent = Justify.Center;

            kertas = UiTk.Kotak(latar, "kertas");
            kertas.style.alignItems = Align.Center;
            kertas.style.paddingLeft = kertas.style.paddingRight = 90;
            var judul = UiTk.Teks(kertas, "Jeda", "judul-besar");
            judul.style.fontSize = 72;
            judul.style.marginBottom = 20;
            tombolLanjut = Opsi("Lanjut", Tutup);
            Opsi("Pengaturan", BukaPengaturan);
            Opsi("Keluar ke Menu Utama", KeMenuUtama);
            latar.style.display = DisplayStyle.None;
        }

        Button Opsi(string label, System.Action klik)
        {
            var b = UiTk.Tombol(kertas, label, klik, "opsi-kertas");
            b.RegisterCallback<PointerEnterEvent>(_ => b.Focus());   // sorotan hanya di satu tombol
            return b;
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.Kontrol.JedaMenu.WasPressedThisFrame()) return;
            if (pengaturan != null && pengaturan.Terbuka) pengaturan.Tutup();
            else if (Terbuka) Tutup();
            else if (!gm.Dijeda) Buka();   // dialog, Jurnal, dan kartu teks tidak ditimpa menu jeda
        }

        // Panel dimatikan atau dihancurkan saat terbuka (misalnya pindah scene): lepaskan jeda.
        void OnDisable() => Tutup();

        void Buka()
        {
            latar.style.display = DisplayStyle.Flex;
            GameManager.Instance.Jeda(true);
            Fokus();
        }

        // Fokus setelah gaya diselesaikan panel (elemen yang baru ditampilkan belum bisa difokus di frame yang sama).
        void Fokus()
        {
            kertas.SetEnabled(true);
            tombolLanjut.schedule.Execute(() => UiTk.Pilih(tombolLanjut));
        }

        void Tutup()
        {
            if (!Terbuka) return;
            latar.style.display = DisplayStyle.None;
            UiTk.Pilih(null);
            if (GameManager.Instance != null) GameManager.Instance.Jeda(false);
        }

        void BukaPengaturan()
        {
            if (pengaturan == null)
            {
                Debug.LogWarning("MenuJeda tanpa PanelPengaturan.", this);
                return;
            }
            kertas.SetEnabled(false);   // navigasi keyboard tidak boleh pindah ke tombol di balik pengaturan
            UiTk.Pilih(null);
            pengaturan.Buka(Fokus);
        }

        // Jeda dilepas oleh OnDisable saat scene ini dibongkar.
        void KeMenuUtama() => GameManager.Instance.MuatScene(GameManager.SceneMenuUtama);
    }
}
