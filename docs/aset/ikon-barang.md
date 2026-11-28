# Ikon barang inventaris

Ikon ada di `Assets/_Project/Art/UI/Ikon/<IdBarang>.png`, dibuat oleh menu The Sending > Buat Ikon Barang (juga dipanggil Bangun Ulang Semua). Pembuat tidak menimpa PNG yang sudah ada: untuk mengganti ikon, timpa file PNG-nya (nama sama), lalu Bangun Ulang Semua.

Spesifikasi: PNG 256 x 256 px, latar transparan, benda di tengah dilihat sedikit dari atas, cahaya hangat dari kiri atas. Impor: Filter Point, tanpa mipmap, Alpha Is Transparency.

## Barang tanpa model (sekarang pengganti dari bentuk dasar)

| File | Barang | Kata kunci (Inggris) | Kata kunci (Indonesia) | Pengganti sekarang |
|---|---|---|---|---|
| `ObatIbu.png` | Obat dan oralit | medicine bottle, oral rehydration sachet, low poly | botol obat, oralit sachet | botol cokelat + sachet oranye |
| `MapSertifikat.png` | Map fotokopi sertifikat tanah | paper folder, document folder, low poly | map kertas, map dokumen | balok tipis cokelat + kertas |
| `KunciGudang.png` | Kunci gudang | old brass key, skeleton key, low poly | kunci kuningan lama | kunci kuningan dari silinder + cincin |
| `KunciLaci.png` | Kunci laci kecil | small drawer key, low poly | kunci laci kecil | kunci besi kecil |

Model 3D (prefab di `Prefabs/Asli/` atau `Prefabs/Pengganti/`) atau gambar PNG langsung sama-sama boleh. Lisensi dicatat di `docs/aset/KREDIT.md`.

## Barang dengan model

Dirender dari prefab `Prefabs/Asli/<Nama>` bila ada, selain itu `Prefabs/Pengganti/<Nama>`: Linggis, Tang, TanggaBambu, Pacul, Galah, TaliTambang, Pengait (PengaitBesi), SisaMakanan, TehHangat (GelasTeh), BukuHarianAyah (BukuCatatan). Galah tampil sebagai garis tipis karena bentuknya panjang; tim boleh menggantinya.
