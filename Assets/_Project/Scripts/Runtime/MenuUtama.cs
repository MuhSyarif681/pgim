using System.Collections.Generic;
using System.IO;
using TheSending.Core;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    // Scene_MainMenu: peringatan konten dulu, lalu Lanjutkan / Mulai Baru / Daftar Ending / Pengaturan / Keluar.
    public class MenuUtama : MonoBehaviour
    {
        // Topik dari GDD (darah, paku, kekerasan massa, kematian; nama fiksi; ritual bukan panduan). Susunan kalimat oleh pengembang.
        public const string TeksPeringatan =
            "Gim ini memuat darah, paku, kekerasan massa, dan kematian.\n\n" +
            "Seluruh nama desa dan tokoh adalah fiksi.\nRitual dalam gim tidak disajikan sebagai panduan nyata.";

        static readonly Color TeksRedup = new Color32(0xCD, 0xBF, 0x9F, 255);

        [SerializeField] PanelPengaturan pengaturan;

        VisualElement menu, layarPeringatan, layarKonfirmasi, layarEnding, kartuEnding;
        Button tombolMengerti, tombolLanjutkan, tombolMulaiBaru, tombolBatal, tombolKembali;
        Label pesan, jumlahEnding;
        FontAsset syne;
        readonly List<Texture2D> gambarEnding = new List<Texture2D>();

        void Awake()
        {
            syne = Resources.Load<FontAsset>("Font_SyneMono");
            var akar = UiTk.BuatDokumen(transform, "MenuUtama", 50);

            menu = Penuh(akar, PickingMode.Ignore);
            var judul = UiTk.Teks(menu, "THE SENDING", "judul-besar");
            judul.style.position = Position.Absolute;
            judul.style.left = judul.style.right = 0;
            judul.style.top = Length.Percent(13);
            judul.style.fontSize = 120;
            judul.style.letterSpacing = 6;
            judul.style.unityTextOutlineWidth = 3;
            var tagline = UiTk.Teks(menu, "Tujuh malam sebelum hari lahir Ibu", "tangan");
            tagline.style.position = Position.Absolute;
            tagline.style.left = tagline.style.right = 0;
            tagline.style.top = Length.Percent(33);
            tagline.style.unityTextAlign = TextAnchor.MiddleCenter;
            tagline.style.fontSize = 36;
            tagline.style.color = TeksRedup;

            var kolom = UiTk.Kotak(menu);
            kolom.style.position = Position.Absolute;
            kolom.style.left = kolom.style.right = 0;
            kolom.style.top = Length.Percent(45);
            kolom.style.alignItems = Align.Center;
            tombolLanjutkan = Tombol(kolom, "Lanjutkan", Lanjutkan, "tombol");
            tombolMulaiBaru = Tombol(kolom, "Mulai Baru", MulaiBaru, "tombol");
            Tombol(kolom, "Daftar Ending", BukaEnding, "tombol");
            Tombol(kolom, "Pengaturan", BukaPengaturan, "tombol");
            Tombol(kolom, "Keluar", Keluar, "tombol");

            pesan = UiTk.Teks(menu, "");
            pesan.style.position = Position.Absolute;
            pesan.style.left = pesan.style.right = 0;
            pesan.style.bottom = Length.Percent(6);
            pesan.style.unityTextAlign = TextAnchor.MiddleCenter;
            pesan.style.fontSize = 26;

            if (Debug.isDebugBuild)
            {
                var versi = Syne(UiTk.Teks(menu, Application.version));
                versi.style.position = Position.Absolute;
                versi.style.right = Length.Percent(2);
                versi.style.bottom = Length.Percent(2.5f);
                versi.style.fontSize = 20;
                versi.style.opacity = 0.45f;
            }

            layarKonfirmasi = LayarKertas(akar, null, "Save lama akan ditimpa.\nMulai permainan baru?", out var baris);
            baris.style.flexDirection = FlexDirection.Row;
            Tombol(baris, "Ya, mulai baru", Mulai, "tombol-kertas");
            tombolBatal = Tombol(baris, "Batal", TutupKonfirmasi, "tombol-kertas");

            layarPeringatan = LayarKertas(akar, "Peringatan Konten", TeksPeringatan, out baris);
            tombolMengerti = Tombol(baris, "Lanjut", TutupPeringatan, "tombol-kertas");

            BuatLayarEnding(akar);
        }

        VisualElement Penuh(VisualElement induk, PickingMode picking)
        {
            var v = UiTk.Kotak(induk);
            v.pickingMode = picking;
            v.style.position = Position.Absolute;
            v.style.left = v.style.right = v.style.top = v.style.bottom = 0;
            return v;
        }

        Label Syne(Label l)
        {
            if (syne != null) l.style.unityFontDefinition = FontDefinition.FromSDFFont(syne);
            return l;
        }

        // Tombol yang ikut terfokus saat disorot tetikus, supaya sapuan merah hanya ada di satu tombol.
        static Button Tombol(VisualElement induk, string label, System.Action klik, string kelas)
        {
            var b = UiTk.Tombol(induk, label, klik, kelas);
            b.RegisterCallback<PointerEnterEvent>(_ => b.Focus());
            return b;
        }

        // Layar hitam penuh di atas menu (menelan klik): judul (boleh null), teks, dan baris tombol kertas.
        VisualElement LayarKertas(VisualElement akar, string judul, string teks, out VisualElement baris)
        {
            var latar = Penuh(akar, PickingMode.Position);
            latar.style.backgroundColor = Color.black;
            latar.style.alignItems = Align.Center;
            latar.style.justifyContent = Justify.Center;
            latar.style.paddingLeft = latar.style.paddingRight = Length.Percent(18);
            if (judul != null) UiTk.Teks(latar, judul, "judul-besar").style.marginBottom = 36;
            var t = UiTk.Teks(latar, teks, "teks");
            t.style.unityTextAlign = TextAnchor.MiddleCenter;
            t.style.fontSize = 34;
            t.style.opacity = 0.9f;
            baris = UiTk.Kotak(latar);
            baris.style.marginTop = 44;
            latar.style.display = DisplayStyle.None;
            return latar;
        }

        void BuatLayarEnding(VisualElement akar)
        {
            layarEnding = Penuh(akar, PickingMode.Position);
            layarEnding.style.backgroundColor = new Color(0f, 0f, 0f, 0.8f);
            var judul = UiTk.Teks(layarEnding, "Daftar Ending", "judul-besar");
            judul.style.position = Position.Absolute;
            judul.style.left = judul.style.right = 0;
            judul.style.top = Length.Percent(6);
            judul.style.fontSize = 88;
            jumlahEnding = UiTk.Teks(layarEnding, "", "tangan");
            jumlahEnding.style.position = Position.Absolute;
            jumlahEnding.style.left = jumlahEnding.style.right = 0;
            jumlahEnding.style.top = Length.Percent(17);
            jumlahEnding.style.unityTextAlign = TextAnchor.MiddleCenter;
            jumlahEnding.style.fontSize = 34;
            jumlahEnding.style.color = TeksRedup;

            kartuEnding = UiTk.Kotak(layarEnding);
            kartuEnding.style.position = Position.Absolute;
            kartuEnding.style.left = kartuEnding.style.right = Length.Percent(8);
            kartuEnding.style.top = Length.Percent(26);
            kartuEnding.style.bottom = Length.Percent(17);
            kartuEnding.style.flexDirection = FlexDirection.Row;

            var bawah = UiTk.Kotak(layarEnding);
            bawah.style.position = Position.Absolute;
            bawah.style.left = bawah.style.right = 0;
            bawah.style.bottom = Length.Percent(5);
            bawah.style.alignItems = Align.Center;
            tombolKembali = Tombol(bawah, "Kembali", TutupEnding, "tombol");
            layarEnding.style.display = DisplayStyle.None;
        }

        // Empat kartu foto urut CatatanEnding.Urutan: tercapai = gambar + judul + subjudul; belum = "?" dan "???".
        void IsiKartuEnding()
        {
            kartuEnding.Clear();
            BuangGambar();
            int catatan = PenyimpanEnding.Muat();
            jumlahEnding.text = $"{CatatanEnding.Jumlah(catatan)} dari {CatatanEnding.JumlahEnding} ending ditemukan";
            float[] miring = { -1.5f, 1f, -0.8f, 1.6f };
            for (int i = 0; i < CatatanEnding.Urutan.Length; i++)
            {
                var e = CatatanEnding.Urutan[i];
                bool sudah = CatatanEnding.Sudah(catatan, e);
                var k = UiTk.Kotak(kartuEnding);
                k.style.flexGrow = 1;
                k.style.flexBasis = 0;
                k.style.marginLeft = k.style.marginRight = 18;
                k.style.paddingLeft = k.style.paddingRight = k.style.paddingTop = 14;
                k.style.paddingBottom = 18;
                k.style.backgroundColor = sudah ? (Color)new Color32(0xD9, 0xCB, 0xA6, 255) : (Color)new Color32(0x3A, 0x33, 0x2A, 255);
                k.style.borderRightWidth = 5;
                k.style.borderBottomWidth = 7;
                k.style.borderRightColor = k.style.borderBottomColor = new Color(0f, 0f, 0f, 0.6f);
                k.style.rotate = new Rotate(miring[i]);

                var foto = UiTk.Kotak(k);
                foto.style.flexGrow = 1;
                foto.style.backgroundColor = (Color)(sudah ? new Color32(0x1A, 0x14, 0x10, 255) : new Color32(0x15, 0x12, 0x0E, 255));
                foto.style.alignItems = Align.Center;
                foto.style.justifyContent = Justify.Center;
                foto.style.overflow = Overflow.Hidden;
                if (sudah)
                {
                    var tex = MuatGambar(e);
                    if (tex != null)
                    {
                        var g = new Image { image = tex, scaleMode = ScaleMode.ScaleAndCrop };
                        g.style.position = Position.Absolute;
                        g.style.left = g.style.right = g.style.top = g.style.bottom = 0;
                        foto.Add(g);
                    }
                }
                else
                {
                    var tanya = Syne(UiTk.Teks(foto, "?"));
                    tanya.style.fontSize = 140;
                    tanya.style.color = (Color)new Color32(0x5A, 0x4F, 0x40, 255);
                }

                var nama = Syne(UiTk.Teks(k, sudah ? CatatanEnding.Judul(e).ToUpperInvariant() : "???"));
                nama.style.fontSize = 26;
                nama.style.marginTop = 14;
                nama.style.unityTextAlign = TextAnchor.MiddleCenter;
                nama.style.whiteSpace = WhiteSpace.Normal;
                nama.style.color = sudah ? (Color)new Color32(0x2A, 0x1D, 0x12, 255) : (Color)new Color32(0x8A, 0x7D, 0x66, 255);
                var sub = UiTk.Teks(k, sudah ? CatatanEnding.Subjudul(e) : " ", "tangan");
                sub.style.fontSize = 26;
                sub.style.unityTextAlign = TextAnchor.MiddleCenter;
                sub.style.color = (Color)new Color32(0x6B, 0x2A, 0x1A, 255);
            }
        }

        Texture2D MuatGambar(Ending e)
        {
            var jalur = PenyimpanEnding.JalurGambar(e);
            try
            {
                if (!File.Exists(jalur)) return null;
                var tex = new Texture2D(2, 2);
                if (!tex.LoadImage(File.ReadAllBytes(jalur))) { Destroy(tex); return null; }
                gambarEnding.Add(tex);
                return tex;
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"Gambar ending tidak terbaca: {ex.Message}");
                return null;
            }
        }

        void BuangGambar()
        {
            foreach (var t in gambarEnding) if (t != null) Destroy(t);
            gambarEnding.Clear();
        }

        void OnDestroy() => BuangGambar();

        void Start()
        {
            var gm = GameManager.Instance;
            if (gm == null)
            {
                Debug.LogError("MenuUtama butuh GameManager di scene.", this);
                enabled = false;
                return;
            }
            PutarSuasana();
            tombolLanjutkan.style.display = gm.AdaSave ? DisplayStyle.Flex : DisplayStyle.None;
            if (gm.PeringatanSudahTampil)
            {
                FokusMenu();
                return;
            }
            Tampilkan(layarPeringatan, tombolMengerti);
        }

        // Suara latar malam (Audio/Resources/MenuSuasanaMalam) di grup Ambience; tanpa file: diam.
        void PutarSuasana()
        {
            var klip = Resources.Load<AudioClip>("MenuSuasanaMalam");
            if (klip == null) return;
            var sumber = gameObject.AddComponent<AudioSource>();
            sumber.clip = klip;
            sumber.loop = true;
            sumber.spatialBlend = 0f;
            var mixer = Resources.Load<UnityEngine.Audio.AudioMixer>(PenyimpanPengaturan.JalurMixer);
            var grup = mixer != null ? mixer.FindMatchingGroups("Ambience") : null;
            if (grup != null && grup.Length > 0) sumber.outputAudioMixerGroup = grup[0];
            sumber.Play();
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.Kontrol.JedaMenu.WasPressedThisFrame()) return;
            if (pengaturan != null && pengaturan.Terbuka) pengaturan.Tutup();
            else if (Terlihat(layarKonfirmasi)) TutupKonfirmasi();
            else if (Terlihat(layarEnding)) TutupEnding();
        }

        static bool Terlihat(VisualElement v) => v.style.display == DisplayStyle.Flex;

        // Layar di atas menu: menu dimatikan supaya fokus keyboard tidak lari ke tombol di belakang.
        void Tampilkan(VisualElement layar, Button fokus)
        {
            menu.SetEnabled(false);
            layar.style.display = DisplayStyle.Flex;
            Fokus(fokus);
        }

        void Sembunyikan(VisualElement layar)
        {
            layar.style.display = DisplayStyle.None;
            FokusMenu();
        }

        // Fokus sesudah gaya diselesaikan panel (elemen yang baru ditampilkan belum bisa difokus di frame yang sama).
        static void Fokus(Button b) => b.schedule.Execute(() => UiTk.Pilih(b));

        void FokusMenu()
        {
            menu.SetEnabled(true);
            Fokus(Terlihat(tombolLanjutkan) ? tombolLanjutkan : tombolMulaiBaru);
        }

        void TutupPeringatan()
        {
            GameManager.Instance.PeringatanSudahTampil = true;
            Sembunyikan(layarPeringatan);
        }

        void Lanjutkan()
        {
            var gm = GameManager.Instance;
            if (gm.Lanjutkan()) gm.MuatScene(gm.SceneUntukState);
            else pesan.text = "Save tidak bisa dibaca. Pilih Mulai Baru.";
        }

        void MulaiBaru()
        {
            if (!GameManager.Instance.AdaSave)
            {
                Mulai();
                return;
            }
            Tampilkan(layarKonfirmasi, tombolBatal);
        }

        void TutupKonfirmasi() => Sembunyikan(layarKonfirmasi);

        void Mulai()
        {
            var gm = GameManager.Instance;
            gm.MulaiBaru();
            gm.SimpanCheckpoint();   // langsung menimpa save lama, supaya Lanjutkan tidak memuat permainan sebelumnya
            gm.MuatScene(gm.SceneUntukState);
        }

        void BukaEnding()
        {
            IsiKartuEnding();
            Tampilkan(layarEnding, tombolKembali);
        }

        void TutupEnding() => Sembunyikan(layarEnding);

        void BukaPengaturan()
        {
            if (pengaturan == null)
            {
                Debug.LogWarning("MenuUtama tanpa PanelPengaturan.", this);
                return;
            }
            menu.SetEnabled(false);
            UiTk.Pilih(null);   // lepas fokus UI Toolkit; panel uGUI memilih tombolnya sendiri
            pengaturan.Buka(FokusMenu);
        }

        void Keluar()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
