using System;
using System.Collections.Generic;
using TheSending.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace TheSending.Runtime
{
    // Panel pengaturan untuk menu utama dan menu jeda. Setiap perubahan langsung disimpan dan diterapkan.
    public class PanelPengaturan : MonoBehaviour
    {
        const float LangkahVolume = 0.1f, LangkahSensitivitas = 0.01f;
        static readonly string[] LabelGrup = { "Volume utama", "Musik", "Efek suara", "Suasana", "Dialog" };
        static readonly Color Tinta = new Color32(0x2A, 0x1D, 0x12, 255), Karat = new Color32(0x6B, 0x2A, 0x1A, 255),
            Kayu = new Color32(0x7B, 0x5B, 0x3A, 255);

        VisualElement latar;
        Focusable pertama;
        Action saatTutup;
        readonly List<Action> segarkan = new List<Action>();

        public bool Terbuka => latar != null && latar.style.display == DisplayStyle.Flex;

        void Awake()
        {
            var akar = UiTk.BuatDokumen(transform, "Pengaturan", 60);
            latar = UiTk.Kotak(akar);
            latar.style.position = Position.Absolute;
            latar.style.left = latar.style.right = latar.style.top = latar.style.bottom = 0;
            latar.style.backgroundColor = new Color(0f, 0f, 0f, 0.8f);
            latar.style.alignItems = Align.Center;
            latar.style.justifyContent = Justify.Center;   // latar menelan klik ke menu di belakangnya (pickingMode bawaan Position)

            var kertas = UiTk.Kotak(latar, "kertas");
            kertas.style.width = 1000;
            var judul = UiTk.Teks(kertas, "Pengaturan", "judul-besar");
            judul.style.fontSize = 56;
            judul.style.alignSelf = Align.Center;
            judul.style.marginBottom = 16;

            for (int i = 0; i < Pengaturan.NamaGrup.Length; i++)
            {
                int grup = i;
                BarisSlider(kertas, LabelGrup[i], 0f, 1f, LangkahVolume,
                    p => p.Volume[grup], (p, v) => p.Volume[grup] = v, v => Mathf.RoundToInt(v * 100f) + "%");
            }
            BarisSlider(kertas, "Sensitivitas mouse", Pengaturan.SensitivitasMin, Pengaturan.SensitivitasMaks, LangkahSensitivitas,
                p => p.Sensitivitas, (p, v) => p.Sensitivitas = v, v => Mathf.RoundToInt(v * 100f).ToString());
            BarisToggle(kertas, "Balik sumbu Y", p => p.BalikY, (p, v) => p.BalikY = v);
            BarisToggle(kertas, "Layar penuh", p => p.LayarPenuh, (p, v) => p.LayarPenuh = v);

            var kembali = UiTk.Tombol(kertas, "Kembali", Tutup, "tombol-kertas");
            kembali.style.alignSelf = Align.Center;
            kembali.style.marginTop = 18;
            latar.style.display = DisplayStyle.None;
        }

        VisualElement Baris(VisualElement induk, string label)
        {
            var b = UiTk.Kotak(induk);
            b.style.flexDirection = FlexDirection.Row;
            b.style.alignItems = Align.Center;
            b.style.marginBottom = 8;
            var l = UiTk.Teks(b, label);
            l.style.color = Tinta;
            l.style.width = 330;
            return b;
        }

        void BarisSlider(VisualElement induk, string label, float min, float maks, float langkah,
            Func<Pengaturan, float> baca, Action<Pengaturan, float> tulis, Func<float, string> teks)
        {
            var baris = Baris(induk, label);
            var s = new Slider(min, maks);
            s.style.flexGrow = 1;
            s.style.marginRight = 16;
            var pelacak = s.Q(className: "unity-base-slider__tracker");
            if (pelacak != null) pelacak.style.backgroundColor = Kayu;
            var pegangan = s.Q(className: "unity-base-slider__dragger");
            if (pegangan != null) pegangan.style.backgroundColor = Karat;
            baris.Add(s);
            var nilai = UiTk.Teks(baris, "");
            nilai.style.color = Tinta;
            nilai.style.width = 80;

            s.RegisterValueChangedCallback(e =>
            {
                float v = Mathf.Round(e.newValue / langkah) * langkah;
                Ubah(p => tulis(p, v));
                segarkan.ForEach(a => a());
            });
            // Panah kiri/kanan mengubah satu langkah (bawaan slider memakai langkah lain).
            s.RegisterCallback<NavigationMoveEvent>(e =>
            {
                if (e.direction != NavigationMoveEvent.Direction.Left && e.direction != NavigationMoveEvent.Direction.Right) return;
                s.value = Mathf.Clamp(s.value + (e.direction == NavigationMoveEvent.Direction.Right ? langkah : -langkah), min, maks);
                e.PreventDefault();
                e.StopPropagation();
            }, TrickleDown.TrickleDown);
            segarkan.Add(() =>
            {
                float v = baca(GameManager.Instance.Pengaturan);
                s.SetValueWithoutNotify(v);
                nilai.text = teks(v);
            });
            pertama ??= s;
        }

        void BarisToggle(VisualElement induk, string label, Func<Pengaturan, bool> baca, Action<Pengaturan, bool> tulis)
        {
            var baris = Baris(induk, label);
            var t = new Toggle();
            baris.Add(t);
            t.RegisterValueChangedCallback(e => Ubah(p => tulis(p, e.newValue)));
            segarkan.Add(() => t.SetValueWithoutNotify(baca(GameManager.Instance.Pengaturan)));
        }

        static void Ubah(Action<Pengaturan> ubah)
        {
            var gm = GameManager.Instance;
            ubah(gm.Pengaturan);
            gm.SimpanPengaturan();   // merapikan nilai (batas), menyimpan, dan menerapkan
        }

        public void Buka(Action saatTutup = null)
        {
            if (GameManager.Instance == null)
            {
                Debug.LogError("PanelPengaturan butuh GameManager di scene.", this);
                return;
            }
            this.saatTutup = saatTutup;
            latar.style.display = DisplayStyle.Flex;
            segarkan.ForEach(a => a());
            // Fokus setelah gaya diselesaikan panel (elemen yang baru ditampilkan belum bisa difokus di frame yang sama).
            latar.schedule.Execute(() => pertama.Focus());
        }

        public void Tutup()
        {
            if (!Terbuka) return;
            latar.style.display = DisplayStyle.None;
            var selesai = saatTutup;
            saatTutup = null;
            selesai?.Invoke();
        }
    }
}
