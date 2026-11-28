using TheSending.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    // Tombol uji untuk daftar cek save (CLAUDE.md). Hanya hidup di editor dan development build.
    public class AlatUji : MonoBehaviour
    {
        [SerializeField] Hud hud;

        Label info;

        void Awake()
        {
            if (!Debug.isDebugBuild)
            {
                enabled = false;
                return;
            }
            var akar = UiTk.BuatDokumen(transform, "AlatUji", 12);
            info = UiTk.Teks(akar, "");
            info.style.position = Position.Absolute;
            info.style.left = 58;
            info.style.top = 215;   // di bawah bar Ibu dan hitung mundur HUD
            info.style.fontSize = 20;
            info.pickingMode = PickingMode.Ignore;
        }

        void Update()
        {
            var gm = GameManager.Instance;
            var kb = Keyboard.current;
            if (gm == null || kb == null) return;
            info.text = $"UJI  Malam {gm.State.MalamKe}  Kondisi Ibu {gm.State.KondisiIbu}  [F5] simpan  [F6] jam +30 menit  [F9] tertangkap";
            if (gm.Dijeda) return;

            if (kb.f5Key.wasPressedThisFrame)
                Pesan(gm.SimpanCheckpoint() ? "Checkpoint disimpan." : "Checkpoint GAGAL disimpan.");
            if (kb.f6Key.wasPressedThisFrame)
            {
                JamGim.Majukan(gm.State, 30f);
                Pesan("Jam gim maju 30 menit.");
            }
            if (kb.f9Key.wasPressedThisFrame)
            {
                gm.Tertangkap();
                // Isi scene (lemari, lampu, paku) harus mengikuti state yang baru dimuat.
                gm.MuatScene(gm.SceneUntukState);
            }
        }

        void Pesan(string teks)
        {
            if (hud != null) hud.Tampilkan(teks);
            else Debug.Log(teks, this);
        }
    }
}
