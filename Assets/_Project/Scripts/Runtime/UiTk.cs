using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    // Membangun UI Toolkit lewat kode dengan tema "Buku Bapak" (TemaSending.uss, PanelSending).
    public static class UiTk
    {
        static PanelSettings panel;
        static StyleSheet tema;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Bersihkan() { panel = null; tema = null; klipKlik = null; grupKlik = null; }

        // Semua dokumen berbagi satu PanelSettings, jadi sortingOrder mengurutkan dokumen di dalam panel itu.
        public static VisualElement BuatDokumen(Transform induk, string nama, int urutan)
        {
            if (panel == null) panel = Resources.Load<PanelSettings>("PanelSending");
            if (tema == null) tema = Resources.Load<StyleSheet>("TemaSending");
            if (panel == null) Debug.LogWarning("PanelSending belum ada; jalankan The Sending > Buat Tema UI.");

            // Navigasi keyboard/mouse lewat EventSystem + InputSystemUIInputModule, sama dengan UiPabrik.BuatCanvasMenu.
            if (EventSystem.current == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var go = new GameObject(nama);
            go.SetActive(false);   // panelSettings diisi sebelum OnEnable membuat root
            go.transform.SetParent(induk, false);
            var dok = go.AddComponent<UIDocument>();
            dok.panelSettings = panel;
            dok.sortingOrder = urutan;
            go.SetActive(true);

            var root = dok.rootVisualElement;
            if (tema != null) root.styleSheets.Add(tema);
            root.AddToClassList("tema-sending");
            root.pickingMode = PickingMode.Ignore;
            root.style.position = Position.Absolute;
            root.style.left = 0; root.style.top = 0; root.style.right = 0; root.style.bottom = 0;

            // Elemen berkelas "kedip" berkedip; penjadwal panel memakai waktu nyata, jadi tetap jalan saat timeScale 0.
            bool redup = false;
            root.schedule.Execute(() =>
            {
                redup = !redup;
                root.Query(className: "kedip").ForEach(e => e.EnableInClassList("kedip-redup", redup));
            }).Every(500);
            return root;
        }

        public static Label Teks(VisualElement induk, string teks, params string[] kelas)
        {
            var l = new Label(teks);
            Tambah(induk, l, kelas);
            return l;
        }

        public static VisualElement Kotak(VisualElement induk, params string[] kelas)
        {
            var v = new VisualElement();
            Tambah(induk, v, kelas);
            return v;
        }

        public static Button Tombol(VisualElement induk, string label, System.Action klik, params string[] kelas)
        {
            var b = new Button { text = label };
            b.RemoveFromClassList(Button.ussClassName);   // buang rupa tombol bawaan tema; rupa dari kelas kita
            b.clicked += MainkanKlik;
            if (klik != null) b.clicked += klik;
            Tambah(induk, b, kelas);
            return b;
        }

        // Fokus keyboard ke tombol; null melepas fokus di semua dokumen.
        public static void Pilih(Button tombol)
        {
            if (tombol != null) { tombol.Focus(); return; }
            foreach (var d in Object.FindObjectsByType<UIDocument>())
                d.rootVisualElement?.panel?.focusController?.focusedElement?.Blur();
        }

        public static ScrollView Gulir(VisualElement induk, params string[] kelas)
        {
            var s = new ScrollView(ScrollViewMode.Vertical) { horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            s.AddToClassList("gulir");
            Tambah(induk, s, kelas);
            return s;
        }

        static void Tambah(VisualElement induk, VisualElement e, string[] kelas)
        {
            foreach (var k in kelas) e.AddToClassList(k);
            induk?.Add(e);
        }

        // Suara klik lewat grup SFX. AudioSource sementara hidup lewat pergantian scene (tombol yang memuat scene tidak memotong bunyinya).
        static AudioClip klipKlik;
        static UnityEngine.Audio.AudioMixerGroup grupKlik;

        internal static void MainkanKlik()
        {
            if (klipKlik == null) klipKlik = Resources.Load<AudioClip>("ButtonClick-OldRadio");
            var klip = klipKlik;
            if (klip == null) return;
            var go = new GameObject("KlikTombol");
            Object.DontDestroyOnLoad(go);
            var sumber = go.AddComponent<AudioSource>();
            if (grupKlik == null)
            {
                var mixer = Resources.Load<UnityEngine.Audio.AudioMixer>(PenyimpanPengaturan.JalurMixer);
                var grup = mixer != null ? mixer.FindMatchingGroups("SFX") : null;
                if (grup != null && grup.Length > 0) grupKlik = grup[0];
            }
            sumber.outputAudioMixerGroup = grupKlik;
            sumber.PlayOneShot(klip);
            Object.Destroy(go, klip.length + 0.2f);   // timeScale 0: dihapus setelah lanjut, tidak masalah
        }
    }
}
