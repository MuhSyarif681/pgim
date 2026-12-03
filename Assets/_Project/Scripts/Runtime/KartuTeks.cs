using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    // Layar hitam dengan judul dan teks: ringkasan siang di awal malam, transisi, dan dasar cutscene.
    public class KartuTeks : MonoBehaviour
    {
        const float LamaPudar = 0.8f;

        [SerializeField, TextArea] string judulSaatMulai;
        [SerializeField, TextArea(3, 8)] string isiSaatMulai;
        [SerializeField] float detikSaatMulai = 4f;

        VisualElement latar, konten, garis;
        Label judul, pasaran, isi, petunjuk;
        int nomorTerakhir;
        // Token kartu yang memegang jeda (0 = tidak ada); coroutine lama tidak boleh menyentuh kartu baru.
        int kartuAktif;

        public bool Tampil { get; private set; }

        // Musik kartu pergantian malam ("Malam N: ..."), dari Audio/Resources (sp-conjuring).
        AudioSource musik;

        void Awake()
        {
            var akar = UiTk.BuatDokumen(transform, "KartuTeks", 40);
            latar = UiTk.Kotak(akar);
            latar.style.position = Position.Absolute;
            latar.style.left = latar.style.right = latar.style.top = latar.style.bottom = 0;
            latar.style.backgroundColor = Color.black;
            latar.style.alignItems = Align.Center;
            latar.style.justifyContent = Justify.Center;
            Opasitas(0f);
            // Picking hanya aktif saat latar terlihat: latar transparan tidak boleh menelan klik UI di bawahnya.

            // Teks punya opasitas sendiri: layar hitam masuk dulu, baru teks memudar masuk/keluar.
            konten = UiTk.Kotak(latar);
            konten.style.position = Position.Absolute;
            konten.style.left = konten.style.right = konten.style.top = konten.style.bottom = 0;
            konten.style.alignItems = Align.Center;
            konten.style.justifyContent = Justify.Center;
            konten.pickingMode = PickingMode.Ignore;
            konten.style.opacity = 0f;

            judul = UiTk.Teks(konten, "", "judul-besar");
            judul.style.fontSize = 54;
            judul.style.unityTextAlign = TextAnchor.MiddleCenter;
            judul.style.whiteSpace = WhiteSpace.Normal;
            judul.style.maxWidth = Length.Percent(80);

            pasaran = UiTk.Teks(konten, "", "tangan");
            pasaran.style.fontSize = 34;
            pasaran.style.color = (Color)new Color32(0xCD, 0xBF, 0x9F, 255);
            pasaran.style.marginTop = 10;
            pasaran.style.marginBottom = 24;

            garis = UiTk.Kotak(konten);
            garis.style.width = 200;
            garis.style.height = 2;
            garis.style.backgroundColor = (Color)new Color32(0x8A, 0x1A, 0x12, 255);
            garis.style.marginBottom = 24;

            isi = UiTk.Teks(konten, "", "teks");
            isi.style.fontSize = 30;
            isi.style.unityTextAlign = TextAnchor.UpperCenter;
            isi.style.whiteSpace = WhiteSpace.Normal;
            isi.style.maxWidth = Length.Percent(60);
            isi.style.opacity = 0.9f;

            petunjuk = UiTk.Teks(konten, "[ Spasi ] untuk melanjutkan", "kedip");
            petunjuk.style.position = Position.Absolute;
            petunjuk.style.bottom = Length.Percent(6);
            petunjuk.style.left = petunjuk.style.right = 0;
            petunjuk.style.unityTextAlign = TextAnchor.MiddleCenter;
            petunjuk.style.fontSize = 22;
            var syne = Resources.Load<FontAsset>("Font_SyneMono");
            if (syne != null) petunjuk.style.unityFontDefinition = FontDefinition.FromSDFFont(syne);
            AturIsi("", "");
        }

        // Isi kartu malam diawali "Malam <hari> <pasaran>" + baris kosong: nama itu ke slot pasaran.
        void AturIsi(string teksJudul, string teksIsi)
        {
            string nama = "";
            for (int n = 0; n <= 7 && nama == ""; n++)
            {
                string kandidat = TheSending.Core.KalenderJawa.NamaMalam(n);
                if (teksIsi.StartsWith(kandidat + "\n")) { nama = kandidat; teksIsi = teksIsi.Substring(kandidat.Length).TrimStart('\n'); }
            }
            judul.text = teksJudul;
            pasaran.text = nama;
            isi.text = teksIsi;
            bool ada = teksJudul != "" || teksIsi != "" || nama != "";
            pasaran.style.display = nama != "" ? DisplayStyle.Flex : DisplayStyle.None;
            garis.style.display = petunjuk.style.display = ada ? DisplayStyle.Flex : DisplayStyle.None;
        }

        void Start()
        {
            if (!string.IsNullOrEmpty(judulSaatMulai))
                StartCoroutine(Tampilkan(judulSaatMulai, isiSaatMulai, detikSaatMulai));
        }

        // Kartu dimatikan atau dihancurkan saat tampil: sembunyikan dan lepaskan jeda tepat sekali.
        void OnDisable()
        {
            if (latar != null) { Opasitas(0f); konten.style.opacity = 0f; }
            if (musik != null) musik.Stop();
            LepasJeda();
        }

        // Melepas jeda tepat satu kali, dari jalur normal maupun OnDisable.
        void LepasJeda()
        {
            if (kartuAktif == 0) return;
            kartuAktif = 0;
            Tampil = false;
            if (GameManager.Instance != null) GameManager.Instance.Jeda(false);
        }

        // Layar memudar ke hitam, teks memudar masuk, tunggu Spasi, teks memudar keluar, lalu layar memudar ke transparan.
        // Cutscene yang butuh layar tetap hitam sesudahnya memanggil KeHitam() lagi.
        public IEnumerator Tampilkan(string teksJudul, string teksIsi, float detik, bool tetapHitam = false)
        {
            if (Tampil)
            {
                Debug.LogWarning($"KartuTeks sedang tampil; kartu '{teksJudul}' diabaikan.", this);
                yield break;
            }
            if (GameManager.Instance == null)
            {
                Debug.LogError("KartuTeks butuh GameManager di scene.", this);
                yield break;
            }
            int kartu = ++nomorTerakhir;
            kartuAktif = kartu;
            Tampil = true;
            GameManager.Instance.Jeda(true);
            konten.style.opacity = 0f;
            AturIsi(teksJudul, teksIsi);
            bool kartuMalam = teksJudul.StartsWith("Malam ") && teksJudul.Contains(":");
            if (kartuMalam) PutarMusik();
            if (latar.style.opacity.value < 1f) yield return Pudar(latar.style.opacity.value, 1f, kartu);
            yield return Pudar(0f, 1f, kartu, null, konten);
            yield return null; // Spasi dari frame terakhir memudar masuk tidak dihitung
            // Kartu menunggu Spasi, bukan waktu: `detik` dipertahankan agar 26 sutradara tidak berubah.
            // Tanpa keyboard tidak ada yang bisa menekan Spasi, jadi kartu jangan menggantung.
            while (kartuAktif == kartu && Keyboard.current != null && !Keyboard.current.spaceKey.wasPressedThisFrame) yield return null;
            if (kartuAktif == kartu) yield return Pudar(1f, 0f, kartu, null, konten);
            if (kartuAktif == kartu && !tetapHitam) yield return Pudar(1f, 0f, kartu, kartuMalam ? musik : null);   // tetapHitam: layar tetap hitam untuk adegan sesudahnya
            if (kartuMalam && musik != null && kartuAktif == kartu) musik.Stop();
            if (kartuAktif == kartu) LepasJeda();
        }

        void Opasitas(float a)
        {
            latar.style.opacity = a;
            latar.pickingMode = a > 0f ? PickingMode.Position : PickingMode.Ignore;
        }

        void PutarMusik()
        {
            if (musik == null)
            {
                var klip = Resources.Load<AudioClip>("MusikKartuMalam");
                if (klip == null) return;
                musik = gameObject.AddComponent<AudioSource>();
                musik.clip = klip;
                musik.loop = true;
                musik.playOnAwake = false;
                var mixer = Resources.Load<UnityEngine.Audio.AudioMixer>(PenyimpanPengaturan.JalurMixer);
                var grupMusik = mixer != null ? mixer.FindMatchingGroups("Music") : null;
                if (grupMusik != null && grupMusik.Length > 0) musik.outputAudioMixerGroup = grupMusik[0];
            }
            musik.volume = 1f;
            musik.Play();
        }

        // Layar langsung hitam tanpa memudar. Dipanggil sutradara di Start, sebelum frame pertama tergambar.
        public void HitamSeketika()
        {
            AturIsi("", "");
            Opasitas(1f);
        }

        public IEnumerator KeHitam()
        {
            while (Tampil) yield return null;
            AturIsi("", "");
            yield return Pudar(latar.style.opacity.value, 1f);
        }

        public IEnumerator DariHitam()
        {
            while (Tampil) yield return null;
            yield return Pudar(latar.style.opacity.value, 0f);
        }

        // suara (opsional) ikut memudar ke senyap bersama layar. elemen null = layar hitam, konten = teks kartu.
        IEnumerator Pudar(float dari, float ke, int kartu = 0, AudioSource suara = null, VisualElement elemen = null)
        {
            for (float t = 0f; t < LamaPudar; t += Time.unscaledDeltaTime)
            {
                if (latar == null || (kartu != 0 && kartu != kartuAktif)) yield break;
                float a = Mathf.Lerp(dari, ke, t / LamaPudar);
                if (elemen != null) elemen.style.opacity = a; else Opasitas(a);
                if (suara != null) suara.volume = 1f - t / LamaPudar;
                yield return null;
            }
            if (latar == null || (kartu != 0 && kartu != kartuAktif)) yield break;
            if (elemen != null) elemen.style.opacity = ke; else Opasitas(ke);
        }
    }
}
