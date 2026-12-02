using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Laci yang diperiksa sekali dengan E: monolog Raka (HUD), dan barang jika ada (kunci gudang Malam 2).
    // Laci berisi barang tidak tampil lagi jika barangnya sudah dimiliki (save dimuat).
    public class LaciPeriksa : Interaktif
    {
        [SerializeField] Hud hud;
        [SerializeField, TextArea] string teks;
        [SerializeField] string barang;

        bool selesai;

        public override bool BisaDiinteraksi => !selesai && !(SudahDimiliki());

        bool SudahDimiliki() => !string.IsNullOrEmpty(barang) && GameManager.Instance != null && Inventaris.Punya(GameManager.Instance.State, barang);

        public override void Interaksi()
        {
            selesai = true;
            hud.Tampilkan(teks);
            if (!string.IsNullOrEmpty(barang)) Inventaris.Tambah(GameManager.Instance.State, barang);
        }
    }
}
