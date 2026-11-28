using TheSending.Core;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    // Jarum menunjuk utara (+Z dunia); di dekat media santet jarum berputar makin kencang.
    public class KompasHP : MonoBehaviour
    {
        const float Ukuran = 170f;

        [SerializeField] Transform pemain;

        VisualElement akar, putar;
        float putaran;
        bool terbuka;

        void Awake()
        {
            if (pemain == null) pemain = transform;
            akar = UiTk.BuatDokumen(transform, "Kompas", 11);
            var piringan = UiTk.Kotak(akar);
            piringan.style.position = Position.Absolute;
            piringan.style.right = 58;
            piringan.style.bottom = 125;
            piringan.style.width = piringan.style.height = Ukuran;
            piringan.style.backgroundColor = (Color)new Color32(0xD9, 0xCB, 0xA6, 255);
            piringan.style.borderTopLeftRadius = piringan.style.borderTopRightRadius = Ukuran / 2;
            piringan.style.borderBottomLeftRadius = piringan.style.borderBottomRightRadius = Ukuran / 2;
            piringan.style.borderTopWidth = piringan.style.borderBottomWidth = piringan.style.borderLeftWidth = piringan.style.borderRightWidth = 6;
            piringan.style.borderTopColor = piringan.style.borderBottomColor = piringan.style.borderLeftColor = piringan.style.borderRightColor = (Color)new Color32(0x7B, 0x5B, 0x3A, 255);

            var u = UiTk.Teks(piringan, "U");
            u.style.position = Position.Absolute;
            u.style.left = u.style.right = 0;
            u.style.top = 4;
            u.style.unityTextAlign = TextAnchor.UpperCenter;
            u.style.fontSize = 24;
            u.style.color = (Color)new Color32(0x2A, 0x1D, 0x12, 255);
            var syne = Resources.Load<FontAsset>("Font_SyneMono");
            if (syne != null) u.style.unityFontDefinition = FontDefinition.FromSDFFont(syne);

            // Wadah seukuran isi piringan berputar di tengahnya; jarum dari tepi atas sampai pusat.
            putar = UiTk.Kotak(piringan);
            putar.style.position = Position.Absolute;
            putar.style.left = putar.style.right = putar.style.top = putar.style.bottom = 0;
            var jarum = UiTk.Kotak(putar);
            jarum.style.position = Position.Absolute;
            jarum.style.left = Ukuran / 2 - 6 - 3;
            jarum.style.top = 34;
            jarum.style.width = 6;
            jarum.style.height = Ukuran / 2 - 6 - 34;
            jarum.style.backgroundColor = (Color)new Color32(0x8A, 0x1A, 0x12, 255);

            akar.Query<VisualElement>().ForEach(x => x.pickingMode = PickingMode.Ignore);
            akar.style.display = DisplayStyle.None;   // dokumen tetap aktif; hanya disembunyikan
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            if (!gm.Dijeda && gm.Kontrol.Kompas.WasPressedThisFrame())
            {
                terbuka = !terbuka;
                akar.style.display = terbuka ? DisplayStyle.Flex : DisplayStyle.None;
            }
            if (!terbuka) return;

            float jarak = PenandaMedia.JarakTerdekat(pemain.position, gm.State);
            float kecepatan = Kompas.KecepatanPutar(jarak);
            putaran = kecepatan > 0f ? (putaran + kecepatan * Time.deltaTime) % 360f : 0f;   // jauh dari media: kembali menunjuk utara
            // uGUI memutar berlawanan arah jarum jam untuk sudut positif; USS searah, jadi dibalik.
            putar.style.rotate = new Rotate(new Angle(-(pemain.eulerAngles.y + putaran), AngleUnit.Degree));
        }
    }
}
