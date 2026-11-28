# Desain: Perombakan Tampilan (branch `ui-design`)

Tanggal: 28 Nov 2026. Sumber: feedback playtest di `docs/acceptance-criteria-keseluruhan.docx` (Catatan Perbaikan Utama, Menu Utama, Malam 3) dan percakapan dengan tim. Preview yang disetujui: `Prototyping/ui-design/01`–`05` (HTML + PDF). Preview adalah acuan rupa; angka di dokumen ini yang mengikat.

## 1. Maksud

Tampilan gim sekarang berupa teks polos VT323 di atas kotak gelap. Playtest menilai tampilan belum terasa jadi: ukuran teks Jurnal tidak konsisten, kartu cutscene lewat sendiri sebelum terbaca, dialog muncul sekaligus, Papan Bukti tidak menjelaskan dirinya, dan keadaan Ibu tidak terasa. Branch ini merombak **seluruh tampilan** menjadi satu gaya yang konsisten ("Buku Bapak": kertas kuno, tinta, tulisan tangan, merah darah) tanpa mengubah aturan gim.

## 2. Tujuan, bukan tujuan, anti-tujuan

**Tujuan**
- Semua layar UI memakai gaya A "Buku Bapak" sesuai preview 01–05.
- Font: judul besar SyneMono putih bergaris merah darah (termasuk judul menu utama); teks umum Playfair Display (menggantikan seluruh VT323); Buku Harian tetap Kalam.
- Bar Keadaan Ibu (HP) tanpa angka.
- Dialog dengan efek ketik; kartu cutscene menunggu Spasi dengan teks "[ Spasi ] untuk melanjutkan".
- Jurnal dengan ukuran teks tetap dan scroll bar.
- Inventaris dengan gambar barang.
- Layar Daftar Ending di menu utama.
- Slot suara latar menu utama (file dari tim).

**Bukan tujuan (dikerjakan di branch lain)**
- Tambahan dialog, monolog, aktivitas Prolog/Malam 1, bridging cerita Malam 2–3, penulisan ulang teks kartu "bahasa robot", bug pintu terbalik, SFX pintu, kunci gudang dicari, Mbah Wiryo mengetuk, ukuran Sosok, bug paku Rabu. Teks yang tampil di preview hanya contoh; isi teks tidak diubah di branch ini.

**Anti-tujuan (gagal walau tampak jadi)**
- Aturan, tombol, atau waktu puzzle berubah (gembok, aksara, tanah, sidang, kerekan, persembunyian).
- Jeda/kursor rusak: panel lupa melepas `GameManager.Jeda`, kursor terkunci di panel yang butuh mouse, Esc membuka menu jeda di atas panel.
- Teks kutipan Game Story berubah atau terpotong.
- UI tampak "modern halus" sehingga lepas dari layar PSX berpiksel.
- Gagal di build Windows (DirectX) walau benar di Mac.

## 3. Batasan

- Tenggat proyek 6 Des 2026; branch ini harus selesai jauh sebelum Fase 8.
- Konvensi CLAUDE.md tetap berlaku: jeda lewat `GameManager.Jeda` (penghitung, lepas tepat sekali termasuk `OnDisable`), animasi UI saat jeda memakai `Time.unscaledDeltaTime`, input hanya Input System, kursor hanya diatur `GameManager`, Spasi melewati kartu, field `static` baru dibersihkan sendiri, logika Core baru ditulis TDD dengan EditMode test.
- Scene dibuat skrip dan ditimpa "Bangun Ulang Semua": panel tetap membangun tampilannya sendiri saat runtime (seperti sekarang di `Awake`), sehingga tidak ada referensi UI yang harus disambung di scene.
- API publik yang dipanggil sutradara tidak berubah (`KartuTeks.Tampilkan/KeHitam/DariHitam/HitamSeketika`, `PanelDialog.Mulai/MulaiDanTunggu`, `Hud.Tampilkan`, `PanelSidang.Tanya`, dan lain-lain), supaya 15 sutradara tidak perlu disentuh.

## 4. Pendekatan

| | Pendekatan | Untung | Rugi |
|---|---|---|---|
| A | uGUI yang ada, dirombak di tempat | Diff terkecil, pola tim | Outline teks kasar, layout manual |
| B | TextMeshPro | Teks halus, outline bagus | Ganti semua `Text`, aset SDF per font |
| **C** | **UI Toolkit (UXML/USS)** | **Paling mirip preview HTML (flex, border, scroll bawaan), satu file tema USS untuk semua layar** | **Semua panel ditulis ulang** |

**Dipilih tim: C (UI Toolkit).** Rekomendasi awal Claude adalah A demi risiko; tim memilih C.

## 5. Keputusan rupa (disetujui tim di preview)

Palet: kertas `#D9CBA6`, kertas gelap `#CDBB90`, tinta `#2A1D12`, karat `#6B2A1A`, darah `#8A1A12`, kayu `#7B5B3A`, teks terang `#E6E0D1`. Judul besar: SyneMono putih, outline merah darah gelap (`#6E1010`).

**HUD (preview 02)**
- Kiri atas: bar "Keadaan Ibu" (Kalam), tanpa angka, isi = `KondisiIbu / 100`, pita merah darah berbingkai kayu. Di bawahnya hitung mundur Selasa Kliwon / warga berkumpul / tengah malam (teks yang sama dengan sekarang).
- Bar Ibu **tidak tampil** sampai dialog sambutan Laras di rumah (Prolog, `AlurPrologRumah.dialogLaras`) selesai; sesudah itu **selalu tampil** di semua malam dan setelah "Lanjutkan" (Malam ≥ 1 selalu tampil; di Prolog rumah tampil setelah sambutan, yang diputar ulang saat Lanjutkan).
- Tengah atas: jam (SyneMono) + nama malam pasaran (Kalam), mis. "Malam Kamis Kliwon".
- Kanan atas: "TUJUAN" di sobekan kertas kuno (Kalam).
- Kanan bawah: "Senter" + bar baterai; bar merah saat ≤ 20%. Kompas (C) tampil di atas senter: piringan kertas/kuningan berbingkai kayu, jarum merah.
- Kiri bawah: notifikasi dengan garis merah di kiri.
- Tengah: titik bidik, prompt `[E] ...` dengan tombol berkotak.
- Bersembunyi: prompt `[E] Keluar [Spasi] Tahan napas` dan bar napas biru dingin di tengah bawah.
- Kerekan (preview 05): bar "Tarik" + bar "Tempo" berzona (hijau aman, kuning hati-hati, merah terlalu cepat; batas dari `Core.KerekanSumur.KecepatanTarikMaks`), menggantikan teks `TempoUI` dari `PembuatMalam4`.
- Saat `Sinematik` hanya notifikasi yang tampil (aturan sekarang dipertahankan).

**Dialog (preview 02)**
- Kotak gelap bergaris kayu di bawah layar, nama pembicara di sobekan kertas.
- Efek ketik huruf demi huruf (waktu unscaled). E/klik saat mengetik = tampilkan seluruh kalimat; E/klik lagi = lanjut. Terjemahan miring dalam kurung muncul setelah kalimat selesai. Petunjuk "[E] lanjut >" berkedip setelah kalimat selesai.
- Pilihan bernomor 1–4, terpilih ditandai garis merah. Tombol 1–4 tetap.

**Kartu cutscene / pergantian malam (preview 02)**
- Layar hitam, judul SyneMono besar, nama pasaran (Kalam), garis merah tipis, deskripsi Playfair.
- **Semua kartu** `KartuTeks.Tampilkan` (keputusan tim 28 Nov, opsi A) **tidak lanjut sendiri**: menunggu Spasi, dengan "[ Spasi ] untuk melanjutkan" berkedip. Ini mencakup kartu malam, kartu bab, "Sosok itu menemukan Raka.", kartu tugas kecil dan jam, kartu tiap bidikan epilog, dan pesan penutup. Parameter `detik` tetap ada di API (sutradara tidak disentuh) tetapi tidak lagi dipakai untuk menahan kartu. Pudar masuk/keluar tetap.
- Cutscene Timeline (`PemutarTimeline`) tetap berjalan sendiri dan tetap bisa dilewati Spasi seperti sekarang; tidak berhenti menunggu Spasi di akhir (keputusan Claude: menjaga tempo ketegangan).

**Inventaris (preview 03)**: kiri kotak-kotak tas (3 kolom), kanan kertas keterangan barang terpilih (gambar, "BARANG", nama Kalam, keterangan). Pilih dengan mouse atau panah/WASD. **Gambar barang, bukan inisial.**

**Jurnal (preview 03)**: buku terbuka, tiga pembatas di kanan (1/2/3, bisa diklik). Halaman kiri daftar entri, halaman kanan isi lengkap entri terpilih. Ukuran teks tetap; scroll bar (roda mouse atau W/S memilih entri, isi panjang digulir).
- Papan Bukti: keterangan singkat arti cap di atas daftar; cap BUKTI hijau, KATANYA kuning tua, TERBANTAHKAN merah dicoret, MEDIA, FOTO. Status media (dinetralkan/diserahkan) tetap tampil.
- Buku Harian: Kalam; halaman belum ditemukan tampil pudar "(belum ditemukan)".
- Catatan: Catatan Bapak dan Catatan Raka.

**Menu (preview 04)**
- Menu utama: latar desa 3D yang ada, judul "THE SENDING", tagline Kalam, tombol Playfair dengan sapuan merah pada tombol terpilih. Urutan: Lanjutkan (jika ada save), Mulai Baru, Daftar Ending, Pengaturan, Keluar.
- Daftar Ending: empat kartu foto (Sejati "Terang", Fitnah "Api", Balas Dendam "Santet Balik", Terlambat "Malam Ketujuh"). Belum dicapai: "?" dan "???". Penghitung "N dari 4 ending ditemukan".
- Peringatan konten: teks sama persis dengan `MenuUtama.TeksPeringatan`.
- Menu jeda dan pengaturan: kertas kuno di atas layar gelap; pengaturan memakai slider untuk lima volume dan sensitivitas, kotak centang untuk balik Y dan layar penuh. Nilai dan langkah sama dengan sekarang.
- Konfirmasi "Mulai Baru": kertas yang sama.

**Panel puzzle (preview 05)**
- Gembok: empat roda angka **cokelat gelap satu warna** (`#3B2716`), angka terang, roda aktif bergaris merah.
- Perbandingan tanah: tabel dua kolom, cap merah "Tidak cocok."
- Aksara: sembilan kotak gambar aksara **diwarnai tinta gelap** (gambar asli putih), bacaan benar merah di bawah kotak, kotak aktif bergaris merah, pilihan 1–4, tabel Halaman 2 di kanan.
- Sidang: tuduhan besar di atas (cahaya obor), bukti sebagai kartu dengan cap seperti Jurnal; KATANYA/TERBANTAHKAN pudar tetapi tetap bisa dipilih; "Diam saja" dan "Ikut menuduh" merah di bawah; daftar bisa digulir, teks ukuran tetap.

## 6. Bentuk teknis yang sudah diputuskan

- UI Toolkit: satu `PanelSettings` bersama (skala acuan 1920×1080, sama dengan sekarang), satu USS tema (palet, font, kelas kertas/cap/tombol), UXML atau kode per layar. Urutan tumpuk mengikuti `sortingOrder` canvas sekarang (HUD 10, Kompas 11, AlatUji 12, Jurnal/Inventaris 15, puzzle 16, Dialog 20, Sidang 22, Kilatan 30, Kartu 40, Jeda 50, Pengaturan 60).
- Setiap komponen panel (`Hud`, `PanelDialog`, `KartuTeks`, ...) tetap membangun UI-nya sendiri saat runtime; `UiPabrik` diganti helper UI Toolkit (memuat PanelSettings/tema/font dari `Resources`, tombol dengan bunyi klik radio). Bunyi klik tombol tetap.
- Font untuk UI Toolkit: Font Asset (SDF) dari SyneMono, Playfair Display, Kalam, karena outline teks UI Toolkit butuh SDF. `UiPabrik.Font`/`FontTulisan` hilang; `docs/style-guide.md` bagian Font diperbarui; lisensi SyneMono dan Playfair (OFL) dicatat di `docs/aset/KREDIT.md`.
- Logika baru di Core dengan TDD:
  - efek ketik: jumlah huruf tampil dari waktu dan kecepatan;
  - Daftar Ending: ending yang pernah dicapai (disimpan Runtime di PlayerPrefs, terpisah dari save; tidak terhapus oleh `HapusSave` atau "Mulai Baru"; dicatat saat `Scene_Epilog` dimuat);
  - zona bar tempo kerekan dari konstanta yang ada.
- Ikon barang: skrip editor merender prefab barang yang ada ke PNG di `Art/UI/Ikon/` (latar transparan, prasetel PSX); barang tanpa model (obat dan oralit, buku harian, map sertifikat, teh hangat, sisa makanan, kunci laci) didaftarkan ke tim di `docs/aset/` dengan nama dan kata kunci; sampai ada, Claude membuat pengganti.
- Gambar Daftar Ending: tangkapan bidikan epilog tiap ending.
- Suara latar menu: slot `MenuSuasanaMalam` di `Audio/Resources` (grup Ambience), dicari tim (kata kunci: *night ambience crickets wind bamboo loop* / *suasana malam jangkrik angin bambu*); tanpa file, menu tetap senyap.
- Semua aksi di menu dan panel puzzle tetap bisa dengan keyboard seperti sekarang; mouse tambahan di menu, inventaris, Jurnal (pembatas), dan sidang.

## 7. Keputusan Claude (dari pemeriksaan pembangun, bisa dikoreksi tim)

- UI tetap tajam di resolusi layar di atas gambar PSX (seperti sekarang dan seperti preview); rasa retro dari palet, font, dan kertas, bukan dari menurunkan resolusi UI.
- Migrasi panel demi panel di dalam branch ini; branch digabung ke `main` setelah semua panel selesai. Urutan: kartu, dialog, HUD; lalu Jurnal dan inventaris; lalu menu, Daftar Ending, dan panel puzzle. Jika terlambat, dilaporkan ke tim, tidak dipotong.
- Zona kuning bar tempo kerekan mulai 75% dari `KecepatanTarikMaks` (tampilan saja; batas jatuh tidak berubah).
- Baris uji `AlatUji` (angka Kondisi Ibu, F5/F6/F9) tetap ada di editor dan development build untuk daftar cek tim; di build rilis tidak ada angka Kondisi Ibu.
- Tagline menu "Tujuh malam sebelum hari lahir Ibu" ditulis Claude, diganti tim menjadi "Tujuh malam sebelum hari lahir Ibu" (28 Nov). Label versi hanya di development build.

## 8. Diserahkan ke pembangun

Struktur file UXML/USS, pembagian `UIDocument` per panel atau satu dokumen bersama, cara input UI Toolkit tersambung ke Input System, animasi pudar/kedip, ukuran px tiap elemen (ikuti preview), cara merender ikon dan gambar ending, urutan migrasi panel.

## 9. Cek

- EditMode test untuk logika Core baru; semua test lama tetap lulus.
- Daftar cek Play Mode baru di CLAUDE.md untuk tim: setiap layar dibandingkan dengan preview 01–05, plus regresi jeda/kursor/Esc di setiap panel, Spasi di kartu, kutipan GS utuh, dan build uji Windows.
