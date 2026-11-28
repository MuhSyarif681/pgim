# Aset: suara latar menu utama

`MenuUtama` memutar `Resources.Load<AudioClip>("MenuSuasanaMalam")` berulang di grup mixer `Ambience`. Tanpa file: menu diam tanpa peringatan.

| Nama file | Kata kunci (Inggris) | Kata kunci (Indonesia) | Sumber yang disarankan | Spesifikasi |
|---|---|---|---|---|
| `Assets/_Project/Audio/Resources/MenuSuasanaMalam` (.mp3/.ogg/.wav) | night ambience crickets wind bamboo loop | suasana malam jangkrik angin bambu | Freesound (CC0/CC BY), Pixabay Sound Effects, Sonniss GDC bundle | Loop mulus 30–90 detik, stereo, tanpa suara manusia atau musik |

Sekarang: pengganti sementara = salinan `Audio/SFX/SuasanaMalam.mp3` (suasana malam yang sudah dipakai di gim, 180 detik). Ganti file itu dengan aset pilihan tim (nama sama), lalu jalankan:

```bash
bash tools/normalisasi-audio.sh Assets/_Project/Audio/Resources/MenuSuasanaMalam.mp3
```

Catat lisensinya di `docs/aset/KREDIT.md`.
