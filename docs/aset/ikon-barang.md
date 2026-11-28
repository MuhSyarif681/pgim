# Ikon barang inventaris

Ikon ada di `Assets/_Project/Art/UI/Ikon/<IdBarang>.png`, dibuat oleh menu The Sending > Buat Ikon Barang (juga dipanggil Bangun Ulang Semua). Pembuat tidak menimpa PNG yang sudah ada: untuk mengganti ikon, timpa file PNG-nya (nama sama), lalu Bangun Ulang Semua.

Spesifikasi: PNG 256 x 256 px, latar transparan, benda di tengah dilihat sedikit dari atas, cahaya hangat dari kiri atas. Impor: Filter Point, tanpa mipmap, Alpha Is Transparency.

## Barang yang digambar dari bentuk dasar (tanpa model, atau modelnya tidak terbaca sebagai ikon)

| File | Barang | Kata kunci (Inggris) | Kata kunci (Indonesia) | Pengganti sekarang |
|---|---|---|---|---|
| `ObatIbu.png` | Obat dan oralit | medicine bottle, oral rehydration sachet, low poly | botol obat, oralit sachet | botol cokelat + sachet oranye |
| `MapSertifikat.png` | Map fotokopi sertifikat tanah | paper folder, document folder, low poly | map kertas, map dokumen | balok tipis cokelat + kertas |
| `KunciGudang.png` | Kunci gudang | old brass key, skeleton key, low poly | kunci kuningan lama | kunci kuningan dari silinder + cincin |
| `KunciLaci.png` | Kunci laci kecil | small drawer key, low poly | kunci laci kecil | kunci besi kecil |

Model 3D (prefab di `Prefabs/Asli/` atau `Prefabs/Pengganti/`) atau gambar PNG langsung sama-sama boleh. Lisensi dicatat di `docs/aset/KREDIT.md`.

| `Linggis.png` | Linggis | crowbar, pry bar, low poly | linggis | batang besi + pegangan merah (prefab Asli terlalu gelap di ikon) |
| `Galah.png` | Galah bambu | bamboo pole, low poly | galah bambu | bambu pendek beruas (prefab terlalu tipis) |
| `TanggaBambu.png` | Tangga kayu | wooden ladder, low poly | tangga kayu | tangga kayu 5 anak tangga |
| `TaliTambang.png` | Tali tambang | rope coil, low poly | gulungan tali tambang | gulungan tali |
| `TehHangat.png` | Teh hangat | tea cup with saucer, low poly | gelas teh, cangkir teh | cangkir putih + lepek |
| `BukuHarianAyah.png` | Buku harian Bapak | old diary, leather notebook, low poly | buku harian tua | buku bersampul cokelat |

## Barang dengan model

Dirender dari prefab `Prefabs/Asli/<Nama>` bila ada, selain itu `Prefabs/Pengganti/<Nama>`: Tang, Pacul, Pengait (PengaitBesi), SisaMakanan.
