using System.IO;
using TheSending.Core;
using TheSending.Runtime;
using UnityEditor;
using UnityEngine;

namespace TheSending.EditorTools
{
    // Aset dialog Fase 1 (Prolog + Malam 1) dan isi Jurnal yang terbuka di Fase 1.
    // Tim menyunting teks DI FILE INI lalu menjalankan The Sending > Bangun Ulang Semua (K5).
    // Batchmode: Unity -batchmode -quit -projectPath <proyek> -executeMethod TheSending.EditorTools.PembuatDataFase1.Buat
    public static class PembuatDataFase1
    {
        const string Folder = "Assets/_Project/Data/Fase1";
        const string JalurJurnal = "Assets/_Project/Data/Jurnal.asset";

        internal const string Ojek = "Ojek", LarasSambutan = "LarasSambutan", BidanWulan = "BidanWulan",
            IbuProlog = "IbuProlog", MakanBersama = "MakanBersama", IbuSetelahObat = "IbuSetelahObat",
            TeguranObat = "TeguranObat", FotoKeluarga = "FotoKeluarga", PenutupMalam1 = "PenutupMalam1",
            Kalender = "Kalender", TeleponLaras = "TeleponLaras",
            LarasPanik = "LarasPanik", IbuDiam = "IbuDiam", LarasListrik = "LarasListrik", LarasTeplok = "LarasTeplok";

        // Game Story 10.3: Halaman 2 adalah tabel aksara Jawa. Gambar tabelnya tampil di panel aksara (Malam 2, K10);
        // di Jurnal halaman ini berisi urutan baca dan sandhangan.
        const string IsiHalaman2 =
            "ha  na  ca  ra  ka\n" +
            "da  ta  sa  wa  la\n" +
            "pa  dha  ja  ya  nya\n" +
            "ma  ga  ba  tha  nga\n\n" +
            "wulu = i,  taling = e,  taling tarung = o,  pangkon = mati,  pasangan = dua konsonan";

        [MenuItem("The Sending/Buat Data Fase 1")]
        public static void Buat()
        {
            Directory.CreateDirectory(Folder);
            AssetDatabase.Refresh();

            // Prolog
            Simpan(TeleponLaras,
                B("Raka", "Halo, Ras? Tumben telepon malam-malam."),
                B("Laras", "Mas... Mas Raka... (terisak)"),
                B("Raka", "Ras? Kamu kenapa? Kok nangis?"),
                B("Laras", "Ibu, Mas. Ibu sakit. Sudah dua minggu nggak mau makan, badannya dingin terus."),
                B("Raka", "Sudah dibawa ke puskesmas?"),
                B("Laras", "Bu Bidan Wulan sudah datang. Tapi Ibu aneh, Mas. Kadang diam saja, matanya kosong. Kadang manggil-manggil nama Bapak."),
                B("Raka", "Nama Bapak?"),
                B("Laras", "Tadi Ibu muntah lagi... ada rambutnya, ada pakunya, Mas."),
                B("Raka", "Paku? Kamu salah lihat kali, Ras."),
                B("Laras", "Aku takut, Mas. Aku sendirian di rumah. Mas pulang, ya? Tolong..."),
                B("Raka", "Iya, iya. Besok pagi aku berangkat. Kamu jaga Ibu dulu, ya. Jangan nangis lagi."),
                B("Laras", "Cepat ya, Mas..."));
            Simpan(Ojek,
                B("Sopir", "Sampai sini saja, Mas. Sudah mau magrib, saya nggak berani lewat kebun bambu."));
            Simpan(LarasSambutan,
                B("Laras", "Mas Raka, akhirnya sampai juga. Kok lama sekali?"),
                B("Raka", "Maaf, Ras. Ibu gimana?"),
                B("Laras", "Bu Bidan Wulan lagi meriksa Ibu di kamar. Mas temui dulu, gih."));
            Simpan(BidanWulan,
                B("Bidan Wulan", "Tensi Ibu rendah, kurang minum dan kurang makan. Saya sudah sarankan dirawat di rumah sakit kecamatan, tapi Ibu menolak. Obat ini diminum jam sembilan malam, jangan sampai lupa ya, Mas.", efek: "barang:ObatIbu"),
                B("Raka", "Muntah paku itu nggak mungkin, Bu Bidan. Pasti ada penjelasannya."),
                B("Bidan Wulan", "Saya juga belum bisa menjelaskan, Mas. Tapi apa pun penyebabnya, Ibu tetap harus minum obat dan cukup cairan.", efek: "tujuan:BicaraBidan"));
            Simpan(IbuProlog,
                B("Raka", "Bu, ini Raka. Aku pulang."),
                B("Ibu", "..."),
                B("Raka", "Ibu kok diam saja... Ya sudah, Bu, istirahat dulu."));

            // Malam 1
            Simpan(MakanBersama,
                B("Raka", "Makan dulu, Ras. Kamu kelihatan capek banget."),
                B("Laras", "Makasih, Mas. Sudah lama aku nggak makan bareng orang."),
                B("Raka", "Ceritain dari awal. Ibu sakitnya gimana?"),
                B("Laras", "Ibu mulai sakit dua minggu lalu, Mas. Awalnya cuma lemas, terus nggak mau makan."),
                B("Laras", "Malamnya Ibu sering ngigau. Manggil nama Bapak, terus nangis sendiri."),
                B("Raka", "Mungkin cuma kecapekan, Ras. Kamu juga kurang tidur."),
                B("Laras", "Bukan cuma itu, Mas. Sejak Ibu sakit, orang desa pada bisik-bisik soal Bu Sumi."),
                B("Raka", "Gosip lagi. Aku nggak percaya hal begitu."),
                B("Laras", "Terserah Mas. Tapi lihat sendiri dulu keadaan rumah ini, baru bilang."),
                B("Laras", "Mas... jangan pergi lagi ya, selama Ibu sakit. Aku takut sendirian."),
                B("Raka", "Aku di sini, Ras. Nggak ke mana-mana."));
            Simpan(IbuSetelahObat,
                B("Ibu", "Hadi... ojo didol...", "Hadi... jangan dijual..."));
            Simpan(TeguranObat,
                B("Laras", "Mas, ini sudah lewat jam sembilan. Obat Ibu belum diminum."),
                B("Raka", "Astaga, aku lupa. Maaf, Ras."));
            Simpan(FotoKeluarga,
                B("Raka", "Eh, di balik bingkai foto ini ada tulisan tangan."),
                B("Tulisan Bapak", "Kodenya: tahun rumah ini berdiri."));
            Simpan(PenutupMalam1,
                B("Laras", "Mas, Bapak dulu juga begini. Tujuh malam, terus..."),
                B("Raka", "Ras, sudah. Besok kita bawa Ibu ke rumah sakit, mau nggak mau."),
                B("Raka", "Kamu istirahat di kamarmu, ya. Biar aku yang jaga Ibu malam ini."),
                B("Laras", "Mas yakin? ...Ya sudah. Aku doain Ibu dari kamar."));
            Simpan(LarasPanik,
                B("Laras (dari jauh)", "Mas! Mas Raka! Ibu, Mas!"));
            Simpan(IbuDiam,
                B("Raka", "Bu? Ibu... ini Raka. Ibu dengar aku?"),
                B("Ibu", "..."),
                B("Raka", "(Ibu cuma menatap kosong ke langit-langit.)"));
            Simpan(LarasListrik,
                B("Laras", "Mas! Listriknya mati! Saklarnya di kotak dekat pintu depan, Mas. Tolong nyalakan, aku jaga Ibu."));
            Simpan(LarasTeplok,
                B("Laras (dari kamar Ibu)", "Nggak apa-apa, Mas, aku nyalakan teplok saja."));
            Simpan(Kalender,
                B("Raka", "Selasa, Malam Rabu Wage. Hari pertama aku di rumah lagi."));

            IsiJurnal();
            AssetDatabase.SaveAssets();
            Debug.Log($"Data Fase 1 dibuat: 11 dialog di {Folder}, 4 isi Jurnal.");
        }

        internal static DataDialog Muat(string nama) =>
            AssetDatabase.LoadAssetAtPath<DataDialog>($"{Folder}/{nama}.asset")
            ?? throw new FileNotFoundException($"Dialog Fase 1 belum ada: {Folder}/{nama}.asset. Jalankan PembuatDataFase1.Buat.");

        static BarisDialog B(string pembicara, string teks, string terjemahan = "", string efek = "") =>
            new BarisDialog { Pembicara = pembicara, Teks = teks, Terjemahan = terjemahan, Efek = efek };

        // Baris terakhir selalu menutup percakapan. Aset yang sudah ada diisi ulang di tempat supaya GUID tetap.
        static void Simpan(string nama, params BarisDialog[] baris)
        {
            foreach (var b in baris)
            {
                if (string.IsNullOrWhiteSpace(b.Teks)) throw new InvalidDataException($"Dialog '{nama}': ada baris tanpa teks.");
                TanpaPenanda(nama, b.Teks, b.Terjemahan);
            }
            baris[baris.Length - 1].Akhir = true;
            var masalah = PemeriksaDialog.Periksa(baris);
            if (masalah.Count > 0) throw new InvalidDataException($"Dialog '{nama}': {string.Join("; ", masalah)}");

            string jalur = $"{Folder}/{nama}.asset";
            var data = AssetDatabase.LoadAssetAtPath<DataDialog>(jalur);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<DataDialog>();
                AssetDatabase.CreateAsset(data, jalur);
            }
            data.Baris = baris;
            EditorUtility.SetDirty(data);
        }

        // Jurnal.asset dibuat PembuatSandbox (0B). Di sini hanya empat isi yang terbuka di Fase 1 yang diisi.
        static void IsiJurnal()
        {
            var j = AssetDatabase.LoadAssetAtPath<DataJurnal>(JalurJurnal)
                ?? throw new FileNotFoundException($"{JalurJurnal} belum ada. Jalankan PembuatSandbox.Buat sekali.");
            string h1 = "Kang Darmo datang lagi sore ini membawa tawaran dari seorang pembeli tanah. Harganya besar, katanya. Aku tolak. Tanah ini warisan, bukan barang dagangan. Darmo pergi dengan muka masam, dan aku tahu ini belum selesai.", c1 = "Dehidrasi terjadi saat tubuh kekurangan cairan. Tandanya mulut kering, lemas, pusing, dan buang air kecil sedikit. Cairan seperti oralit perlu diberikan sedikit demi sedikit tapi rutin.", c2 = "Orang sakit perlu dirujuk ke rumah sakit bila tidak mau makan atau minum, terus lemas, atau keadaannya memburuk meski sudah dirawat di rumah. Jangan menunda. Bawa ke puskesmas atau rumah sakit.";
            TanpaPenanda("Jurnal", h1, c1, c2);
            j.HalamanDiary[Kode.H1].Isi = h1;
            j.HalamanDiary[Kode.H2].Isi = IsiHalaman2;
            j.CatatanRaka[0].Isi = c1;
            j.CatatanRaka[1].Isi = c2;
            EditorUtility.SetDirty(j);
        }

        static void TanpaPenanda(string nama, params string[] teks)
        {
            foreach (var t in teks)
                if (t != null && t.Contains("[["))
                    throw new InvalidDataException($"'{nama}' masih berisi penanda: \"{t}\". Lihat Task 11 Step 2.");
        }
    }
}
