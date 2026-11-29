# Finishing 1: Prolog sampai Malam 3 terasa lebih hidup (desain)

Branch: `finishing-1` (dari `main` setelah UI design). Sumber: feedback playtest `docs/acceptance-criteria-keseluruhan.docx` (Prolog, Malam 1, Malam 2, Malam 3). Eksekusi: subagent-driven.

## 1. Maksud

Playtest Prolog sampai Malam 3 lulus secara aturan, tetapi terasa kosong dan seperti robot. Ada tiga keluhan:

- jeda panjang tanpa aktivitas;
- puzzle dikerjakan karena baris "Tujuan:", bukan karena cerita;
- Raka "tiba-tiba kepikiran" tanpa jembatan cerita.

Putaran ini menambah aktivitas sehari-hari, monolog, dialog, dan jembatan cerita, serta memperbaiki bug yang ditemukan tester. Alur utama Game Story (GS) dan aturan Bagian 4 dokumen desain tidak berubah.

## 2. Tujuan, bukan tujuan, anti-tujuan

**Tujuan**
- Prolog dan Malam 1 mengalir sebagai cerita:
  1. telepon dramatis;
  2. monolog perjalanan;
  3. aktivitas di rumah (taruh tas, mandi, masak mi, makan bersama Laras);
  4. obat;
  5. tidur;
  6. terbangun oleh batuk Ibu;
  7. saklar PCB;
  8. foto paku;
  9. istirahat di kursi, lalu Malam 2.
- Malam 2:
  - kunci gudang dicari;
  - pintu gudang terbuka seperti pintu biasa;
  - adegan celah lebih menegangkan;
  - Mbah Wiryo mengetuk tepat setelah puzzle aksara;
  - Raka menenangkan Laras di kamarnya, lalu sekuens Sosok;
  - Sosok lebih kecil supaya tidak tersangkut.
- Malam 3:
  - jembatan cerita Pakde → Papan Bukti → kotak sepatu;
  - alasan mencabut paku;
  - dialog mencari tahu hari ini;
  - dialog butuh tang;
  - ocehan Raka saat salah cabut;
  - peringatan bahwa salah cabut memperparah Ibu.
- Lintas malam:
  - suara buka/tutup pintu (placeholder sampai file dari tim datang);
  - gagang pintu kamar di sisi yang benar.

**Bukan tujuan**
- Malam 4–7 dan ending tidak disentuh, kecuali regresi dari perubahan bersama (pintu, ukuran Sosok).
- Enam catatan Jurnal kosong (Hukum, Waris, dan lain-lain) tidak dikerjakan di sini; ditawarkan terpisah.
- Suara tokoh tetap ditunda. Semua percakapan tetap teks.

**Anti-tujuan (gagal walau jalan)**
- Mengubah fakta GS: urutan kejadian kunci, kutipan, siapa pelaku, aturan paku, angka Kondisi Ibu.
- Kutipan GS berubah satu huruf pun.
- Teks terasa seperti robot. Kalimat harus mudah dimengerti dan terdengar seperti orang berbicara.
- Pemain bisa macet: tujuan tidak bisa diselesaikan, atau save lama di tengah malam tidak bisa dilanjutkan.

## 3. Batasan

Semua konvensi `CLAUDE.md` berlaku. Yang paling relevan:
- Teks dialog ada di `PembuatDataFase1..3`.
- Monolog Raka tampil sebagai notifikasi HUD (`hud.Tampilkan`).
- Adegan memakai `KameraAdegan` / `KartuTeks` / `PemutarTimeline`, dan Spasi bisa melewatinya.
- Tanpa `WaitForSeconds` di adegan.
- Scene dibangun skrip; suntingan tangan di scene hilang.
- Logika Core memakai TDD.
- Jam gim hanya maju saat pemain dikendalikan.
- Commit tanpa atribusi Claude.

## 4. Pendekatan

Tim memilih **A**: aktivitas berurutan, dan jam melompat lewat kartu transisi.

| | Cara | Untung | Rugi |
|---|---|---|---|
| **A (dipilih)** | Setiap aktivitas menjadi tujuan HUD berikutnya. Selesai satu aktivitas, kartu transisi singkat memajukan jam (pola yang sama dengan kursi tunggu). Tidur melompat ke 23.00. | Mengalir, jeda kosong hilang, aturan obat 21.00 / teguran 22.00 / kejadian 23.00 tetap. | Lebih banyak tujuan baru di Core dan sutradara. |
| B | Aktivitas opsional, jam berjalan seperti sekarang. | Sedikit perubahan. | Jeda kosong tetap ada, berlawanan dengan feedback. |
| C | Semua aktivitas sebagai cutscene. | Cepat dibuat. | Pemain jadi penonton. Feedback meminta interaksi E dan monolog. |

Keputusan cerita yang diambil tim (29 Nov):
- Pukul 23.00 Ibu tetap memuntahkan darah **dan paku** (GS). Yang dipotret adalah paku di genangan darah.
- Saklar PCB ditambahkan: listrik menyala sebentar, lalu berkedip dan padam lagi, dan Laras menyalakan teplok. Suasana gelap GS tetap ada.

## 5. Desain per bagian

Penanda di naskah:
- **[GS]** = kutipan GS, wajib persis.
- **(HUD)** = monolog/notifikasi HUD.
- **Dialog** = `PanelDialog` dengan efek ketik dan E untuk lanjut.
- Kalimat Jawa selalu diberi terjemahan.

### 5.1 Prolog

**P1. Telepon dari Laras (menggantikan kartu `TeksTelepon`).**

Layar hitam, kartu judul "Telepon dari Laras" (judul saja, menunggu Spasi). Sesudahnya percakapan tampil di panel dialog di atas layar hitam, bergantian per pembicara: efek ketik, E untuk lanjut. Tanpa kamera adegan; latar tetap hitam (`kartu.HitamSeketika`).

```
Raka:  Halo, Ras? Tumben telepon malam-malam.
Laras: Mas... Mas Raka... (terisak)
Raka:  Ras? Kamu kenapa? Kok nangis?
Laras: Ibu, Mas. Ibu sakit. Sudah dua minggu nggak mau makan, badannya dingin terus.
Raka:  Sudah dibawa ke puskesmas?
Laras: Bu Bidan Wulan sudah datang. Tapi Ibu aneh, Mas. Kadang diam saja, matanya kosong. Kadang manggil-manggil nama Bapak.
Raka:  Nama Bapak?
Raka:  Ras, tenang dulu. Ibu kenapa lagi?
Laras: Tadi Ibu muntah lagi... ada rambutnya, ada pakunya, Mas.
Raka:  Paku? Kamu salah lihat kali, Ras.
Laras: Aku takut, Mas. Aku sendirian di rumah. Mas pulang, ya? Tolong...
Raka:  Iya, iya. Besok pagi aku berangkat. Kamu jaga Ibu dulu, ya. Jangan nangis lagi.
Laras: Cepat ya, Mas...
```

Setelah itu tampil adegan sopir seperti sekarang. Kutipan sopir **[GS]** tidak berubah.

**P2. Monolog perjalanan (HUD, sekali per zona, zona pemicu baru di `PembuatDesa`, Prolog saja).**

| Tempat | Monolog |
|---|---|
| Setelah kartu "Prolog: Pulang" (setelah tutorial jalan) | "Dua minggu Ibu sakit, dan Laras baru bilang sekarang." |
| Tengah jalan sebelum kebun bambu | "Ibu nggak pernah sakit lama. Kenapa sekarang begini?" |
| Kebun bambu (setelah tutorial senter) | "Gelap sekali. Cepat, Raka. Laras sendirian di rumah." |
| Jembatan bambu | "Dulu Bapak sering mengajakku memancing di bawah jembatan ini..." |
| Setelah azan, saat kabut menebal | "Kabutnya cepat sekali turun. Semoga Ibu baik-baik saja." |

**P3. Respons siluet Bu Sumi.** Tepat setelah adegan jendela (`BuSumiDiJendela`) selesai dan kontrol kembali:

```
(HUD) Rumah itu... rumah Bu Sumi. Tadi dia menatapku?
(HUD) Kenapa langsung ditutup tirainya? Ah, sudahlah. Ibu menunggu.
```

Monolog ini menumbuhkan rasa curiga (GS: "Saya mulai curiga pada Bu Sumi") tanpa menuduh.

**P4. Rumah: sambutan Laras, Bidan Wulan, dan Ibu tetap seperti sekarang.** Kutipan Bidan Wulan **[GS]** dan dialog `IbuProlog` tidak berubah. Bar Keadaan Ibu tetap muncul setelah sambutan Laras.

### 5.2 Malam 1: aktivitas lalu kejadian 23.00

Kartu "Malam 1: Paku Pertama" tampil seperti sekarang. Tujuan wajib Malam 1 menjadi berurutan:

| # | Tujuan (id baru) | Teks HUD "Tujuan:" | Selesai saat | Jam |
|---|---|---|---|---|
| 1 | `TaruhTas` | Taruh tas di kamarmu | E pada ranjang/meja kamar Raka | +5 menit |
| 2 | `Mandi` | Mandi dulu di kamar mandi | E pada bak mandi | +20 menit |
| 3 | `MakanBersama` | Masak mi di dapur, lalu ajak Laras makan | E pada kompor (masak), lalu dialog makan di sofa | masak +15, makan +30 |
| 4 | `BukaLemari` | Buka lemari Bapak di kamar Ibu | sudah ada | – |
| 5 | (obat) | Beri obat Ibu pukul 21.00 | sudah ada (bukan tujuan wajib, aturan obat tidak berubah) | kursi tunggu sudah ada |
| 6 | `Tidur` | Istirahat di kamarmu | E pada ranjang Raka setelah obat diberikan atau jendela obat lewat | lompat ke 23.00 |
| 7 | `Cutscene23` (dipertahankan) | – | terbangun, adegan dari pintu kamar Ibu | – |
| 8 | `NyalakanListrik` | Nyalakan saklar listrik di dekat pintu depan | E pada kotak saklar | – |
| 9 | `PotretPaku` | Potret paku di lantai kamar Ibu [Q] | sudah ada | – |
| 10 | `IstirahatKursi` | Temani Ibu: istirahat di kursi kamar Ibu | E pada kursi kamar Ibu | pindah ke Malam 2 |

Setiap lompatan jam memakai kartu transisi singkat yang menunggu Spasi (pola kursi tunggu) dan `JamGim.Majukan`. Jam tetap berjalan normal di antara aktivitas.

**Aturan urutan (keputusan saya, setelah cek builder):**
- Aktivitas 1–3 terkunci berurutan. Benda aktivitas berikutnya baru berprompt setelah aktivitas sebelumnya selesai; sebelum itu tidak berprompt, tanpa baris "belum".
- Lemari, foto keluarga, blandar, dan obat bisa dikerjakan kapan saja, seperti sekarang.
- Kursi tunggu kamar Ibu baru berprompt setelah `MakanBersama`.
- `Tidur` butuh `BukaLemari` selesai dan obat sudah diberikan atau jendelanya lewat. Jika lemari belum dibuka: "(HUD) Lemari Bapak belum kubuka. Kodenya tahun rumah ini berdiri."
- Pengingat lemari di akhir malam dihapus, karena tidak mungkin lagi tercapai.
- **Jam Malam 1 berhenti di 23.00 sampai Raka tidur** (`JamGim.Batas(1)` = 23.00 selama `Tidur` belum selesai), seperti jam Malam 6 berhenti di 21.00. Kejadian 23.00 selalu dipicu oleh tidur. Tidak ada cabang "23.00 tanpa tidur", dan tidak mungkin terjadi Ibu muntah paku sementara mandi atau makan belum dikerjakan.
- **Lompatan dijepit ke batas kejadian berikutnya.** Lompatan tidak melewati 21.00 selama obat belum diberikan dan jam masih sebelum 21.00. Di dalam jendela obat sebelum obat diberikan, lompatan tidak melewati 22.00 (akhir jendela). Lompatan tidak pernah melewati 23.00. Kartu transisi tidak boleh membuat pemain kehilangan +2 obat atau melewati urutan bangun.

**Naskah aktivitas**

`TaruhTas`, kamar Raka. E "Taruh tas", kartu singkat "Raka menaruh tasnya.", lalu:
```
(HUD) Kamarku masih sama seperti waktu aku berangkat kuliah. Cuma lebih berdebu.
(HUD) Badanku lengket semua habis perjalanan. Mandi dulu.
```

`Mandi`, kamar mandi. E "Mandi", kartu "Raka mandi. Air sumurnya dingin sekali.", lalu:
```
(HUD) Segar juga. Tapi kepalaku masih penuh soal Ibu.
(HUD) Perutku keroncongan. Dari siang belum makan. Laras pasti juga belum.
```

`MakanBersama` bagian masak, dapur. E pada kompor "Masak mi", kartu "Raka memasak dua bungkus mi instan.", lalu:
```
(HUD) Mi sudah matang. Ajak Laras makan di ruang tengah.
```
Lalu E pada Laras di ruang tengah: layar hitam, Raka dan Laras di sofa dengan dua mangkuk (pengganti), kamera adegan ke sofa. Dialog makan menggantikan `LarasKronologi`. Isi kronologi lama dan kutipan Raka **[GS]** dipertahankan dan diperluas:

```
Raka:  Makan dulu, Ras. Kamu kelihatan capek banget.
Laras: Makasih, Mas. Sudah lama aku nggak makan bareng orang.
Raka:  Ceritain dari awal. Ibu sakitnya gimana?
Laras: Ibu mulai sakit dua minggu lalu, Mas. Awalnya cuma lemas, terus nggak mau makan.
Laras: Malamnya Ibu sering ngigau. Manggil nama Bapak, terus nangis sendiri.
Raka:  Mungkin cuma kecapekan, Ras. Kamu juga kurang tidur.
Laras: Bukan cuma itu, Mas. Sejak Ibu sakit, orang desa pada bisik-bisik soal Bu Sumi.
Raka:  Gosip lagi. Aku nggak percaya hal begitu.                            [GS]
Laras: Terserah Mas. Tapi lihat sendiri dulu keadaan rumah ini, baru bilang.
Laras: Mas... jangan pergi lagi ya, selama Ibu sakit. Aku takut sendirian.
Raka:  Aku di sini, Ras. Nggak ke mana-mana.
```
Kartu "Mereka makan dalam diam." (+30 menit), lalu:
```
(HUD) Laras kelihatan lega ada aku di rumah.
(HUD) Lemari Bapak di kamar Ibu masih digembok. Mungkin ada catatan Bapak di sana.
```

`BukaLemari`, foto keluarga, dan blandar tidak berubah. Setelah lemari terbuka dan sebelum 21.00, HUD menunjuk kursi tunggu (sudah ada).

Obat 21.00 tidak berubah: dentang, notifikasi HP, kutipan Ibu **[GS]**, dan teguran Laras lewat 22.00. Setelah obat:
```
(HUD) Ibu sudah minum obat. Aku istirahat sebentar di kamar.
```

`Tidur`, ranjang Raka. Prompt "Istirahat". Tersedia setelah obat diberikan atau jendela obat lewat; sebelum itu: "(HUD) Nanti dulu. Obat Ibu jam sembilan." E menampilkan kartu hitam "Raka tertidur..." dan jam lompat ke 23.00. Setelah itu urutan bangun:
```
(Suara batuk keras dari kamar Ibu, lalu teriakan Laras)
Dialog — Laras (dari jauh): Mas! Mas Raka! Ibu, Mas!
(HUD) Ibu?! Itu suara Laras!
```
Kontrol kembali di samping ranjang Raka, dan pemain berlari ke kamar Ibu. Masuk zona ambang pintu kamar Ibu memicu **Cutscene23 baru** (Timeline buatan skrip, sekitar 2 detik dari sudut pandang Raka di pintu): kamera di ambang menatap ranjang, Ibu berguncang memuntahkan darah, Laras tertunduk menangis di samping ranjang, darah dan paku muncul di lantai. Sinyal: `Kejang` (batuk + guncang), `Paku` (darah + paku + logam jatuh). Timeline lama `Malam1_Cutscene23` diganti.
```
(HUD) Ibu... Ya Allah, Ibu muntah darah.
(HUD) Itu... paku? Ada paku di darahnya.
```

E pada Ibu setelah adegan: Ibu tidak menjawab.
```
Raka: Bu? Ibu... ini Raka. Ibu dengar aku?
Ibu:  ...
Raka: (Ibu cuma menatap kosong ke langit-langit.)
```

**Listrik padam (urutan GS: padam, lalu langkah di atap).** Setelah dialog Ibu (atau sekitar 3 detik setelah adegan jika pemain tidak bicara pada Ibu), lampu listrik padam (suara listrik), lalu langkah berat di atap (suara langkah, **[GS]** "langkah berat di atap" dipertahankan). Lalu:
```
Laras: Mas! Listriknya mati! Saklarnya di kotak dekat pintu depan, Mas. Tolong nyalakan, aku jaga Ibu.
(HUD) Tadi itu... langkah di atap? Ah, nanti dulu. Nyalakan listrik.
```
Senter dibutuhkan; tanpa notifikasi tutorial baru karena sudah diajarkan di Prolog.

`NyalakanListrik`. Kotak saklar PCB baru di dinding dekat pintu depan (pengganti: kotak abu-abu kecil). E "Nyalakan saklar": bunyi klik, semua lampu listrik menyala sekitar 1 detik, berkedip dua-tiga kali, lalu padam lagi (bunyi listrik).
```
(HUD) Nyala... eh, mati lagi. Saklarnya turun sendiri.
Dialog — Laras (dari kamar Ibu): Nggak apa-apa, Mas, aku nyalakan teplok saja.
```
Teplok menyala di kamar Ibu (`Padamkan()` yang sudah ada).
```
(HUD) Paku itu... aku harus memotretnya. Nggak ada yang bakal percaya kalau nggak ada buktinya.
```

`PotretPaku` tidak berubah (Q, `[FOTO]`).

Penutup: dialog `PenutupMalam1` dipertahankan (kedua kutipan **[GS]**), ditambah baris sesudahnya:
```
Laras: Mas, Bapak dulu juga begini. Tujuh malam, terus...                   [GS]
Raka:  Ras, sudah. Besok kita bawa Ibu ke rumah sakit, mau nggak mau.        [GS]
Raka:  Kamu istirahat di kamarmu, ya. Biar aku yang jaga Ibu malam ini.
Laras: Mas yakin? ...Ya sudah. Aku doain Ibu dari kamar.
```
Laras keluar dari kamar Ibu (layar hitam singkat; model `larasBerdoa` dimatikan). GS "Laras menangis sambil berdoa" tetap terwakili baris terakhirnya.
```
(HUD) Aku tidur di kursi saja, dekat Ibu.
```
`IstirahatKursi`, kursi kamar Ibu, prompt "Istirahat di kursi". E memicu `GantiMalam` seperti sekarang (kartu Malam 2 di rumah). Kursi tunggu lama tetap dipakai untuk menunggu 21.00; setelah `PotretPaku` prompt-nya menjadi "Istirahat di kursi".

### 5.3 Malam 2

**M2-1. Kunci gudang dicari.** Laras tidak lagi memberi kunci. Dialog `LarasKunciGudang` berubah (GS butir 3 "Laras memberikan kunci gudang" disesuaikan atas permintaan tim; Laras tetap yang menunjukkan tempatnya):
```
Laras: Mas, kamar Ibu bau anyir dari tadi sore. Aku nggak berani masuk.
Raka:  Papan lantai dekat ranjang bunyinya kopong. Kita punya linggis, Ras?
Laras: Ada di gudang. Tapi kuncinya disimpan Bapak di laci. Aku lupa laci yang mana, Mas.
Raka:  Ya sudah, aku cari sendiri.
```
Tiga laci bisa diperiksa:
- laci bufet TV di ruang tengah;
- laci nakas di kamar Ibu;
- laci lemari Bapak, yang sudah terbuka sejak Malam 1.

Hanya satu yang berisi kunci, yaitu **laci lemari Bapak** (pilihan saya: masuk akal Bapak menyimpannya di lemarinya). Laci kosong menampilkan (HUD) "Cuma ada kertas-kertas lama." atau "Kosong. Cuma ada karet gelang dan korek bekas." Laci benar menampilkan (HUD) "Ini dia, kunci gudang. Ada label tulisan Bapak: GUDANG." lalu barang `KunciGudang`. Satu skrip laci baru dengan isi teks dan efek opsional (atau `AmbilBarang` + `BendaDialog` yang sudah ada).

**M2-2. Pintu gudang terbuka seperti pintu biasa.** Pintu gudang memakai daun berengsel seperti `PintuKamar`, mulai tertutup dan terkunci sampai Raka punya `KunciGudang`. Tanpa kunci: "Gudang terkunci. Kuncinya disimpan Bapak di laci, kata Laras." Dengan kunci: bunyi kunci, lalu daun berayun terbuka (tidak hilang). Setelah itu buka/tutup biasa. Status terbuka setelah save mengikuti `Inventaris.Punya(KunciGudang)` (atau linggis); tidak perlu field save baru. `PintuKamar` mendapat dukungan "terkunci sampai syarat".

**M2-3. Adegan celah lebih menegangkan.** Timeline celah yang ada ditambah suara: drone/riser naik saat kamera mendekat, stinger saat sosok di depan celah (sudah ada), dan napas tertahan Raka sesudahnya. Placeholder diambil dari `Audio/ThirdParty` (Horror SFX). Permintaan aset ke tim ada di bagian 7.

**M2-4. Mbah Wiryo mengetuk tepat setelah puzzle aksara.** Syarat `JamGim.SaatnyaWiryoDatang` berubah: datang segera setelah `BacaAksara` dan dialog weton, tanpa menunggu obat (K11-A diganti). Raka masih memegang boneka. Dialog `WiryoDatang` diperluas. Kutipan **[GS]** dan kedua pilihan tetap, efek tetap.

```
(Ketukan di pintu depan)
(HUD) Malam-malam begini, siapa yang bertamu?
Mbah Wiryo: Kulonuwun... Mbah dengar ibumu sakit, Le.   (Permisi... Mbah dengar ibumu sakit, Nak.)
Raka:       Mbah Wiryo? Malam-malam begini?
Mbah Wiryo: Kabar cepat sampai di desa kecil, Le. Mbah kenal bapakmu dari dulu. Ibumu sudah makan?
Raka:       Sedikit, Mbah. Masih lemas.
Mbah Wiryo: (matanya berhenti di tangan Raka) Lho... itu yang kamu pegang, Le. Dapat dari mana?
Raka:       Dari bawah lantai kamar Ibu, Mbah. Ada tulisan aksaranya, nama Ibu.
Mbah Wiryo: (menghela napas pelan) Wah, ini bukan barang main-main. Hawanya panas.
Mbah Wiryo: Barang begini jangan disimpan di rumah, Le. Biar Mbah yang larung ke kali, supaya ibumu tenang.   [GS]
  [1] Serahkan boneka kepada Mbah Wiryo   → serahkan:M1; tujuan:PilihanWiryo
  [2] Simpan boneka sendiri              → tujuan:PilihanWiryo
(1) Raka:       Iya, Mbah. Tolong dibuang saja.
    Mbah Wiryo: Nah, begitu. Ibumu biar Mbah yang mendoakan.
(2) Raka:       Nggak usah, Mbah. Biar saya simpan dulu.
    Mbah Wiryo: (tersenyum tipis) Yo wis, sakarepmu, Le.   (Ya sudah, terserah kamu, Nak.)
```
Bisikan "Ingat ya, Nduk." **[GS]** dan Laras bergetar tetap seperti sekarang.

**M2-5. Obat, lalu menenangkan Laras.** Setelah Mbah Wiryo pergi:
- Laras berlari ke kamarnya, dengan layar hitam singkat. Model Laras dipindah ke kamar Laras: duduk di ranjang (pengganti, berdiri pun boleh).
- Jika belum 21.00, kartu transisi "Mbah Wiryo pergi. Laras mengurung diri di kamarnya." memajukan jam ke 21.00 (dijepit, seperti 5.2).
- HUD:
  ```
  (HUD) Laras kenapa? Mukanya pucat sekali waktu Mbah Wiryo berbisik.
  (HUD) Kasih obat Ibu dulu, lalu temui Laras di kamarnya.
  ```
- Obat seperti biasa, termasuk teguran 22.00 jika lewat.
- Laras di kamarnya (tujuan baru `TenangkanLaras`, sebelum `SembunyiPertama`):
  - sebelum obat diberikan dan selagi jendela obat masih terbuka: "Laras: Mas kasih obat Ibu dulu. Aku nggak apa-apa.";
  - sesudahnya dialog:

```
Raka:  Ras? Boleh aku masuk?
Laras: ...Iya, Mas.
Raka:  Tadi Mbah Wiryo bilang apa ke kamu? Kamu sampai gemetar.
Laras: Nggak... nggak apa-apa, Mas. Cuma kaget.
Raka:  Kamu yakin? Kalau ada apa-apa, cerita sama aku.
Laras: (memeluk lutut) Aku cuma capek, Mas. Rumah ini rasanya beda sejak Ibu sakit.
Laras: Malam-malam aku sering dengar suara di luar. Kayak ada yang jalan muter-muter rumah.
Raka:  Paling kucing, Ras. Atau angin.
Laras: Mungkin... Mas tidur di kamar Mas aja. Aku sudah lebih tenang.
Raka:  Ya sudah. Kunci pintumu, ya. Aku di kamar sebelah.
```
Laras tidak membuka rahasianya; itu baru di Malam 5 (B4). Dialog ini hanya menanamkan rasa ada yang ditutupi.

Setelah dialog, sekuens bersembunyi dimulai seperti sekarang dari kamar Laras, dengan checkpoint yang sama:
```
(HUD) Suara apa itu... gemerincing paku?
(dan seterusnya, notifikasi sekuens yang sudah ada)
```

**M2-6. Sosok dikecilkan.** Tinggi Sosok Santet dari sekitar 2,2 m menjadi sekitar **1,8 m** (pilihan saya: masih lebih tinggi dari Raka, tetapi tidak menyentuh kusen pintu dan plafon dapur). Berlaku di semua pemakaian prefab Sosok: celah gudang, Malam 2, Malam 3, dan kejaran Malam 4. Radius agen NavMesh tidak diubah (aturan CLAUDE.md). Yang dicek: Sosok tidak lagi berputar di dapur.

### 5.4 Malam 3

**M3-1. Pakde dan Papan Bukti diberi konteks.** Efek `katanya:K4` dipindah dari tengah dialog ke baris terakhir. Sesudah dialog, sebelum notifikasi Papan Bukti, tampil monolog yang menjelaskan apa itu "katanya":
```
(HUD) "Sudah ada pembeli"... Pakde buru-buru sekali soal tanah itu.
(HUD) Itu baru omongan Pakde, belum ada buktinya. Kucatat di Jurnal sebagai KATANYA.
```
Teks dialog Pakde dirapikan agar lebih natural. Kutipan **[GS]** tetap.
```
Pakde Darmo: Le, Raka! Pakde dengar ibumu sakit. Ini, Pakde bawakan buah.
Raka:        Terima kasih, Pakde. Repot-repot.
Pakde Darmo: Ibumu gimana? Sudah dibawa ke dokter?
Raka:        Ibu nggak mau, Pakde. Tiap diajak ke rumah sakit, Ibu marah.
Pakde Darmo: Ibumu harus dibawa ke rumah sakit kota. Biayanya besar, Le. Pakde sudah ada pembeli untuk tanah di tepi sungai itu. Orangnya sudah siap bayar.
Raka:        Itu tanah peninggalan Bapak, Pakde. Bapak dulu nggak mau menjualnya.
Pakde Darmo: Kamu itu masih anak kecil, Le. Nggak ngerti keadaan. Tanah itu dijual, ibumu bisa berobat, kalian bisa hidup enak.   [GS]
Raka:        Maaf, Pakde. Tanahnya nggak akan dijual.
Pakde Darmo: (menghela napas keras) Ya sudah. Nanti kamu menyesal sendiri.   → katanya:K4; tujuan:PakdeDatang
```

**M3-2. Jembatan ke kotak sepatu.** Setelah Pakde pergi, Laras muncul sebentar di ruang tengah. Kamera adegan masih aktif, lalu dialog baru `LarasSetelahPakde`:
```
Laras: Pakde tiap datang ujungnya pasti soal tanah, Mas.
Raka:  Dari dulu begitu?
Laras: Dulu Bapak sama Pakde pernah ribut besar. Aku cuma dengar dari dapur, nggak jelas soal apa.
Laras: Habis ribut itu, Bapak sering masuk ke kamar Mas. Nyimpen sesuatu di kotak sepatu lama Mas.
Raka:  Kotak sepatu? Kenapa di kamarku?
Laras: Nggak tahu. Mungkin biar nggak ketemu Ibu. Coba Mas lihat.
```
Notifikasi lama "Ada kotak sepatu lama di kamarku. Buka dengan [E]." diganti:
```
(HUD) Nyimpen apa Bapak di kotak sepatuku? Cek di kamarku.
```
Teks kotak sepatu tetap ("Persis omongan Pakde tadi.").

**M3-3. Alasan mencabut paku.** Setelah saka berongga ditemukan dan tujuh paku muncul, notifikasi diganti agar Raka menghubungkannya dengan Ibu:
```
(HUD) Paku lagi... berkarat, persis paku yang Ibu muntahkan kemarin.
(HUD) Tiap jam berdentang Ibu menjerit, dan kompas berputar paling kencang di tiang ini. Paku-paku ini yang menyakiti Ibu.
(HUD) Tapi jangan asal cabut. Bapak pasti pernah mencatat soal beginian. Cari di gudang.
```

**M3-4. Mencari tahu hari ini.** Setelah Halaman 4 dibaca, dialog `Halaman4` ditambah dua baris:
```
Raka: Bapak nulis cara mencabut paku santet dan menetralkan medianya. Bisa kubaca lagi di Jurnal.
Raka: "Cabut mulai dari hari ini menurut kalender, lalu berurutan." Hari ini hari apa, ya? Aku sampai lupa.
(HUD) Kalender di dapur. Cek dulu hari apa sekarang.
```
Dialog `KalenderMalam3` diperluas dengan aturan hari Jawa berganti saat magrib. Ini menjelaskan kenapa urutannya mulai Jumat dan menutup kebingungan tester soal "Rabu":
```
Raka: Kamis. Malam ini malam Jumat Legi.                                       (teks lama)
Raka: Tapi sekarang sudah lewat magrib. Kata Bapak dulu, hari Jawa berganti waktu magrib.
Raka: Jadi malam ini sudah terhitung hari Jumat. Paku pertama: Jumat, lalu urut ke hari berikutnya.
```

**M3-5. Butuh tang.** Tanpa tang, E pada paku menampilkan:
```
(HUD) (Raka mencoba mencabut dengan tangan) Wah, keras banget. Nggak bisa pakai tangan kosong.
(HUD) Kayaknya aku butuh tang. Di gudang mungkin ada.
```
Teks ini menggantikan "Pakunya tertanam dalam. Butuh tang dari gudang." Prompt paku tanpa tang menjadi "Coba cabut paku berukir <hari>".

**M3-6. Peringatan sebelum mencabut.** Saat Raka pertama kali memegang tang di depan saka (E pertama pada paku dengan tang, sebelum mencabut), tampil satu kali:
```
(HUD) Hati-hati. Kalau salah urutan, Ibu yang menanggung sakitnya. Satu kesalahan saja bisa memperparah keadaan Ibu.
```
Aturan Kondisi Ibu −5 per salah cabut tetap (GS).

**M3-7. Salah cabut: ocehan dan rasa diikuti.** Notifikasi salah cabut diganti:
```
(HUD) Nggak mau lepas... salah urutan! Ibu mengerang dari kamarnya.
(HUD) Bodoh, bodoh... harusnya aku lebih teliti. Maaf, Bu.
(HUD) ...Kenapa tengkukku dingin? Rasanya ada yang memperhatikan dari dapur.
```
Lalu Sosok muncul seperti sekarang. Notifikasi "Gemerincing paku dari dapur!..." tetap.

**M3-8. Ulang setelah tertangkap (keputusan tim 29 Nov: C).**
- Bersembunyi dari Sosok tetap ada seperti sekarang.
- Jika Raka **lolos** (Sosok pergi setelah sekitar 40 detik), paku yang sudah tercabut tetap tercabut, dan puzzle lanjut dari paku berikutnya.
- Jika Raka **tertangkap**:
  1. kartu "Sosok itu menemukan Raka.";
  2. checkpoint salah cabut dimuat, lalu Kondisi Ibu −5 (penalti tertangkap, desain 4.2, tidak berubah);
  3. **semua paku kembali tertancap** (`GameState.PakuDicabut` = 0);
  4. **tang kembali ke rak gudang** (dihapus dari inventaris, `AmbilBarang` tang aktif lagi);
  5. Raka muncul **di gudang, menghadap rak tang** (titik baru `titikGudang`).
- Sesudah itu tampil:
```
(HUD) Kepalaku pusing... Aku di gudang? Paku-paku itu tertancap lagi.
(HUD) Ambil tang lagi. Kali ini urutannya harus benar: mulai Jumat.
```
- Halaman 4, saka yang sudah ditemukan, dan penalti salah cabut tetap. Reset ini disimpan ke checkpoint, sehingga "Lanjutkan" setelah keluar gim juga mulai di gudang dengan paku tertancap.
- Logika reset diletakkan di Core (`TujuhPaku.UlangSetelahTertangkap(s)`) dengan test.

### 5.5 Lintas malam: pintu

**X1. Suara pintu.** `PintuKamar` memutar suara **buka** dan **tutup** yang berbeda; pintu gudang baru ikut. Klip dari `Audio/SFX/PintuBuka` dan `Audio/SFX/PintuTutup`. Selama file tim belum ada, dipakai placeholder (derit dari Horror SFX di `Audio/ThirdParty` jika ada yang cocok; jika tidak, senyap tanpa error). Suara 3D di posisi pintu, grup mixer SFX. Pintu desa yang memuat scene (rumah keluarga, Bu Sumi) sudah memutar suara pintu; tidak diubah.

**X2. Gagang pintu.** Untuk lima `PintuKamar` (Raka, Ibu, Laras, kamar mandi, dapur) dan pintu gudang baru, gagang berada di sisi **berlawanan** dari engsel. Arah bukaan ke dalam ruangan tetap. Builder memeriksa model `BentukPintuRaka` di scene, lalu memilih memutar/mencerminkan daun atau memindah gagang, mana yang lebih sederhana dan tidak merusak ukuran celah (catatan tim 23 Nov: celah sisi gagang dilebarkan 13 cm).

## 6. Perubahan Core (TDD)

- `TujuanMalam`:
  - id baru `TaruhTas`, `Mandi`, `MakanBersama`, `Tidur`, `NyalakanListrik`, `IstirahatKursi` (Malam 1) dan `TenangkanLaras` (Malam 2);
  - urutan wajib Malam 1: `TaruhTas, Mandi, MakanBersama, BukaLemari, Tidur, Cutscene23, NyalakanListrik, PotretPaku, IstirahatKursi`;
  - Malam 2: `BacaAksara, PilihanWiryo, TenangkanLaras, SembunyiPertama`;
  - teks HUD masing-masing; `BarisHud` tetap memberi petunjuk obat jika tujuan berikutnya `Tidur` dan obat belum diberikan dalam jendela.
- `JamGim`:
  - `SaatnyaWiryoDatang`: tanpa syarat obat;
  - `KejadianBerikutnya` Malam 1: kursi tunggu menunggu 21.00 sampai obat; setelah obat tidak ada lompatan dari kursi, karena tidur yang melompat ke 23.00;
  - `Batas(1)` = 23.00 selama `Tidur` belum selesai, lalu `BatasLunak`;
  - `LompatAktivitas(s, menit)` dijepit ke 21.00 (sebelum jendela, obat belum), ke 22.00 (di jendela, obat belum), dan selalu ke 23.00;
  - Malam 2: `TungguMalam2` disesuaikan karena Wiryo tidak lagi menunggu 21.00;
  - helper lompatan aktivitas yang dijepit ke 21.00 selama obat belum diberikan.
- Test yang ada untuk urutan Malam 1/2, Wiryo, dan kursi tunggu disesuaikan. Test baru untuk lompatan berjepit dan tujuan berurutan.
- Save lama di tengah Malam 1/2 (tanpa tujuan baru) tetap bisa dilanjutkan: tujuan baru yang belum ada di save muncul sebagai tujuan berikutnya. Builder memastikan tidak ada yang mustahil. Contoh: save sesudah `Cutscene23` tetapi belum `TaruhTas` harus tidak macet. Pilihan saya: tujuan aktivitas sebelum `Cutscene23` dianggap selesai jika `Cutscene23` sudah selesai, dan `TenangkanLaras` dianggap selesai jika `SembunyiPertama` sudah selesai.

## 7. Aset yang diminta ke tim (nama dan kata kunci)

Semua punya pengganti, jadi tidak ada yang memblokir:

| Nama file | Kata kunci (EN / ID) | Pengganti sementara |
|---|---|---|
| `PintuBuka` | door open wooden creak / pintu kayu dibuka berderit | derit Horror SFX atau senyap |
| `PintuTutup` | door close wooden / pintu kayu ditutup | senyap |
| `SaklarListrik` | electrical breaker switch click / saklar MCB | klik senter |
| `TeriakLaras` | (teks saja, suara tokoh ditunda) | teks dialog |
| `RiserTegang` | horror riser tension build / suara tegang naik | Horror SFX |
| `MandiGayung` | bathing water splash dipper / suara mandi gayung | senyap (kartu teks) |
| `MasakMi` | boiling water stove cooking / air mendidih kompor | senyap |

Lisensi dicatat di `docs/aset/KREDIT.md` saat dipasang.

## 8. Pertanyaan terbuka (untuk tim)

Tidak ada lagi. M3-8 dijawab tim (C). Pertanyaan cek builder (urutan aktivitas, 23.00, lompatan jam) diputuskan di 5.2 sebagai keputusan saya.

## 9. Yang diserahkan ke builder

- Posisi persis kotak saklar, tiga laci, zona monolog Prolog, dan sudut kamera sofa / pintu kamar Ibu.
- Model pengganti mangkuk mi, kotak saklar, dan Laras duduk (pola `PembuatPengganti`).
- Cara teknis "terkunci sampai syarat" di `PintuKamar` dan Timeline Cutscene23 baru (`PembuatTimeline`).
- Telepon di atas layar hitam: `PanelDialog` di atas `KartuTeks` hitam, dengan urutan lapisan UI yang benar.

## 10. Verifikasi

- Semua EditMode test lulus (`bash tools/run-editmode-tests.sh`).
- Bangun Ulang Semua bersih.
- Build uji Windows berhasil.
- Daftar cek Play Mode "Finishing 1" ditulis di `CLAUDE.md`, mengikuti urutan naskah di atas.
- `DataDialogTests` lulus (tidak ada teks kosong / efek salah).
- Kutipan **[GS]** dicek persis lewat grep terhadap GS.
