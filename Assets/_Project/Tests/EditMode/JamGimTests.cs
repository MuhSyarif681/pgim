using NUnit.Framework;
using TheSending.Core;

namespace TheSending.Tests
{
    public class JamGimTests
    {
        [Test]
        public void NilaiAwalGameStateSamaDenganMulaiPrologDanTengahMalamSama()
        {
            Assert.AreEqual(JamGim.MulaiProlog, new GameState().MenitGim);
            Assert.AreEqual(PenentuEnding.TengahMalam, JamGim.TengahMalam);
        }

        [Test]
        public void SatuJamGimSama125DetikNyata()
        {
            var s = new GameState { MalamKe = 3, MenitGim = JamGim.MulaiMalam };
            JamGim.Maju(s, 125f);
            Assert.AreEqual(19 * 60f, s.MenitGim, 0.001f);
        }

        [TestCase(1, 1380f)]   // Malam 1 berhenti 23.00 sebelum Tidur
        [TestCase(5, 1470f)]
        [TestCase(6, 1260f)]
        [TestCase(7, 1440f)]
        public void JamBerhentiDiBatasSetiapMalam(int malam, float batas)
        {
            var s = new GameState { MalamKe = malam, MenitGim = JamGim.MulaiMalam };
            JamGim.Maju(s, 100000f);
            Assert.AreEqual(batas, s.MenitGim);
        }

        [Test]
        public void BatasKerasHanyaMalam6Dan7()
        {
            var malam5 = new GameState { MalamKe = 5, MenitGim = JamGim.BatasLunak };
            var malam6 = new GameState { MalamKe = 6, MenitGim = JamGim.Jam21 };
            Assert.IsFalse(JamGim.BatasKerasTercapai(malam5));
            Assert.IsTrue(JamGim.BatasKerasTercapai(malam6));
        }

        [Test]
        public void WaktuHabisMalam7MemicuEnding()
        {
            var s = new GameState { MalamKe = 7, MenitGim = JamGim.Jam23, HasilSidang = HasilSidang.Berhasil };
            JamGim.Maju(s, 100000f);
            Assert.AreEqual(Ending.Terlambat, s.Ending);
        }

        [Test]
        public void SisaWaktuMalam7DalamDetikNyata()
        {
            var s = new GameState { MalamKe = 7, MenitGim = JamGim.Jam23 };
            Assert.AreEqual(250f, JamGim.SisaDetikMalam7(s), 0.001f);
        }

        [TestCase(1260f, "21.00")]
        [TestCase(1050f, "17.30")]
        [TestCase(1470f, "00.30")]
        public void FormatJam(float menit, string teks)
        {
            Assert.AreEqual(teks, JamGim.Format(menit));
        }

        [TestCase(1, 1259f, false)]
        [TestCase(1, 1260f, true)]
        [TestCase(1, 1319f, true)]
        [TestCase(1, 1320f, false)]
        [TestCase(6, 1200f, true)]
        [TestCase(6, 1260f, false)]
        [TestCase(0, 1260f, false)]
        public void JendelaObat(int malam, float menit, bool boleh)
        {
            Assert.AreEqual(boleh, JamGim.DalamJendelaObat(new GameState { MalamKe = malam, MenitGim = menit }));
        }

        [Test]
        public void ObatMenambah2HanyaSekaliSemalam()
        {
            var s = new GameState { MalamKe = 2, MenitGim = JamGim.Jam21, KondisiIbu = 40 };
            Assert.IsTrue(KondisiIbu.BeriObat(s));
            Assert.IsFalse(KondisiIbu.BeriObat(s));
            Assert.AreEqual(42, s.KondisiIbu);
        }

        [Test]
        public void ObatDiLuarJendelaTidakMenambah()
        {
            var s = new GameState { MalamKe = 2, MenitGim = JamGim.Jam22, KondisiIbu = 40 };
            Assert.IsFalse(KondisiIbu.BeriObat(s));
            Assert.AreEqual(40, s.KondisiIbu);
        }

        [TestCase(1, 1260f, 1320f)]
        [TestCase(5, 1260f, 1320f)]
        [TestCase(6, 1200f, 1260f)]
        public void MulaiDanAkhirJendelaObat(int malam, float mulai, float akhir)
        {
            Assert.AreEqual(mulai, JamGim.MulaiJendelaObat(malam));
            Assert.AreEqual(akhir, JamGim.AkhirJendelaObat(malam));
            Assert.IsTrue(JamGim.DalamJendelaObat(new GameState { MalamKe = malam, MenitGim = mulai }));
            Assert.IsFalse(JamGim.DalamJendelaObat(new GameState { MalamKe = malam, MenitGim = akhir }));
        }

        static GameState Malam1SetelahMakan(float menit, bool obat = false)
        {
            var s = new GameState { MalamKe = 1, MenitGim = menit, ObatSudahDiberikan = obat };
            TujuanMalam.Selesaikan(s, TujuanMalam.MakanBersama);
            return s;
        }

        // K4 opsi B: duduk menunggu di kursi samping ranjang Ibu (Malam 1), baru ada setelah makan bersama.
        [TestCase(19 * 60f)]
        [TestCase(20 * 60f + 59f)]
        public void Malam1SebelumObatMenungguSampai21(float menit)
        {
            var s = Malam1SetelahMakan(menit);
            Assert.AreEqual(JamGim.Jam21, JamGim.KejadianBerikutnya(s));
            Assert.IsTrue(JamGim.Tunggu(s));
            Assert.AreEqual(JamGim.Jam21, s.MenitGim);
        }

        [Test]
        public void KursiMalam1BaruAdaSetelahMakan()
        {
            Assert.IsNull(JamGim.KejadianBerikutnya(new GameState { MalamKe = 1, MenitGim = 19 * 60f }));
            Assert.AreEqual(JamGim.Jam21, JamGim.KejadianBerikutnya(Malam1SetelahMakan(19 * 60f)));
            Assert.IsNull(JamGim.KejadianBerikutnya(Malam1SetelahMakan(19 * 60f, obat: true)));
        }

        [Test]
        public void TidakBisaMenungguMelewatiObatYangBelumDiberikan()
        {
            var s = Malam1SetelahMakan(JamGim.Jam21 + 10f);
            Assert.IsNull(JamGim.KejadianBerikutnya(s));
            Assert.IsFalse(JamGim.Tunggu(s));
            Assert.AreEqual(JamGim.Jam21 + 10f, s.MenitGim);
        }

        [Test]
        public void SetelahObatMalam1TidakAdaLagiYangDitunggu()
        {
            Assert.IsNull(JamGim.KejadianBerikutnya(Malam1SetelahMakan(JamGim.Jam21 + 10f, obat: true)));
            Assert.IsNull(JamGim.KejadianBerikutnya(Malam1SetelahMakan(JamGim.Jam22 + 5f)));
        }

        [Test]
        public void JamMalam1BerhentiDi23SebelumTidur()
        {
            var s = new GameState { MalamKe = 1, MenitGim = JamGim.Jam23 - 1 };
            JamGim.Majukan(s, 30);
            Assert.AreEqual(JamGim.Jam23, s.MenitGim);
            TujuanMalam.Selesaikan(s, TujuanMalam.Tidur);
            JamGim.Majukan(s, 30);
            Assert.AreEqual(JamGim.Jam23 + 30, s.MenitGim);
        }

        [Test]
        public void TidurSampai23MengumumkanJam()
        {
            var s = Malam1SetelahMakan(JamGim.Jam21 + 10f, obat: true);
            bool jam = false;
            s.Berubah += p => jam |= p == Perubahan.Jam;
            JamGim.TidurSampai23(s);
            Assert.AreEqual(JamGim.Jam23, s.MenitGim);
            Assert.IsTrue(jam);
        }

        [TestCase(20 * 60 + 50f, false, 21 * 60f)]
        [TestCase(21 * 60 + 40f, false, 22 * 60f)]
        [TestCase(21 * 60 + 40f, true, 22 * 60 + 10f)]
        [TestCase(22 * 60 + 50f, true, 23 * 60f)]
        public void LompatAktivitasDijepit(float awal, bool obat, float akhir)
        {
            var s = new GameState { MalamKe = 1, MenitGim = awal, ObatSudahDiberikan = obat };
            JamGim.LompatAktivitas(s, 30);
            Assert.AreEqual(akhir, s.MenitGim);
        }

        [TestCase(0)]
        [TestCase(2)]
        public void MenungguHanyaDiMalam1(int malam)
        {
            var s = new GameState { MalamKe = malam, MenitGim = 19 * 60f };
            Assert.IsNull(JamGim.KejadianBerikutnya(s));
            Assert.IsFalse(JamGim.Tunggu(s));
        }

        [Test]
        public void Malam2SebelumAksaraTidakAdaYangDitunggu()
        {
            var s = new GameState { MalamKe = 2, MenitGim = JamGim.MulaiMalam };
            Assert.IsNull(JamGim.KejadianBerikutnya(s));
        }

        [Test]
        public void KursiMalam2MenungguObatSetelahWiryo()
        {
            var s = new GameState { MalamKe = 2, MenitGim = 20 * 60f };
            TujuanMalam.Selesaikan(s, TujuanMalam.BacaAksara);
            Assert.IsNull(JamGim.KejadianBerikutnya(s));
            TujuanMalam.Selesaikan(s, TujuanMalam.PilihanWiryo);
            Assert.AreEqual(JamGim.Jam21, JamGim.KejadianBerikutnya(s));
            s.ObatSudahDiberikan = true;
            Assert.IsNull(JamGim.KejadianBerikutnya(s));
        }

        [Test]
        public void WiryoDatangLangsungSetelahAksara()
        {
            var s = new GameState { MalamKe = 2, MenitGim = 19 * 60f };
            Assert.IsFalse(JamGim.SaatnyaWiryoDatang(s));
            TujuanMalam.Selesaikan(s, TujuanMalam.BacaAksara);
            Assert.IsTrue(JamGim.SaatnyaWiryoDatang(s));
            TujuanMalam.Selesaikan(s, TujuanMalam.PilihanWiryo);
            Assert.IsFalse(JamGim.SaatnyaWiryoDatang(s));
        }

        // Malam 3: Ibu menjerit setiap jam dinding berdentang.
        [TestCase(1139f, 1141f, true)]    // 18.59 -> 19.01
        [TestCase(1141f, 1199f, false)]
        [TestCase(1199f, 1260f, true)]    // kursi tunggu melompat lewat 20.00
        [TestCase(1200f, 1200f, false)]
        public void JamBerdentangSetiapJamPenuh(float sebelum, float sesudah, bool dentang)
        {
            Assert.AreEqual(dentang, JamGim.JamBerdentang(sebelum, sesudah));
        }

        // K19-A: Malam 3 tidak ditutup sebelum obat diberikan atau jendela obat lewat.
        [TestCase(false, 1200f, false)]   // 20.00, belum waktunya
        [TestCase(true, 1265f, true)]     // obat sudah diberikan
        [TestCase(false, 1320f, true)]    // 22.00, jendela lewat
        public void ObatSelesaiSetelahDiberikanAtauJendelaLewat(bool obat, float menit, bool selesai)
        {
            var s = new GameState { MalamKe = 3, MenitGim = menit, ObatSudahDiberikan = obat };
            Assert.AreEqual(selesai, JamGim.ObatSelesai(s));
        }

        static GameState Malam3TujuanSelesai(float menit)
        {
            var s = new GameState { MalamKe = 3, MenitGim = menit };
            foreach (var id in TujuanMalam.DaftarWajib(3)) TujuanMalam.Selesaikan(s, id);
            return s;
        }

        [Test]
        public void Malam3SebelumTujuanSelesaiTidakMenunggu()
        {
            Assert.IsNull(JamGim.KejadianBerikutnya(new GameState { MalamKe = 3, MenitGim = 19 * 60f }));
        }

        [Test]
        public void Malam3SetelahTujuanSelesaiMenungguJamObat()
        {
            Assert.AreEqual(JamGim.Jam21, JamGim.KejadianBerikutnya(Malam3TujuanSelesai(19 * 60f)));
        }

        [Test]
        public void Malam3DalamJendelaObatTidakMelompat()
        {
            Assert.IsNull(JamGim.KejadianBerikutnya(Malam3TujuanSelesai(JamGim.Jam21 + 10f)));
        }

        [Test]
        public void Malam4SetelahSemuaTujuanMenungguJamObat()
        {
            var s = new GameState { MalamKe = 4, MenitGim = 60f };
            foreach (var id in TujuanMalam.DaftarWajib(4)) TujuanMalam.Selesaikan(s, id);
            Assert.AreEqual(JamGim.MulaiJendelaObat(4), JamGim.KejadianBerikutnya(s));
        }

        [Test]
        public void Malam4SebelumTujuanSelesaiTidakMenunggu()
        {
            var s = new GameState { MalamKe = 4, MenitGim = 60f };
            Assert.IsNull(JamGim.KejadianBerikutnya(s));
        }

        [Test]
        public void Malam4SetelahObatTidakMenunggu()
        {
            var s = new GameState { MalamKe = 4, MenitGim = 60f, ObatSudahDiberikan = true };
            foreach (var id in TujuanMalam.DaftarWajib(4)) TujuanMalam.Selesaikan(s, id);
            Assert.IsNull(JamGim.KejadianBerikutnya(s));
        }
    
        [Test]
        public void Malam5SetelahSemuaTujuanMenungguJamObat()
        {
            var s = new GameState { MalamKe = 5, MenitGim = 60f };
            foreach (var id in TujuanMalam.DaftarWajib(5)) TujuanMalam.Selesaikan(s, id);
            Assert.AreEqual(JamGim.MulaiJendelaObat(5), JamGim.KejadianBerikutnya(s));
        }
    
        // K41-A: Malam 6 memakai laju lama (250 detik nyata per jam gim), malam lain 125.
        [Test]
        public void Malam6BerjalanSetengahLajuMalamLain()
        {
            Assert.AreEqual(250f, JamGim.DetikPerJamGim(6));
            Assert.AreEqual(125f, JamGim.DetikPerJamGim(5));
            var m6 = new GameState { MalamKe = 6, MenitGim = JamGim.MulaiMalam };
            var m5 = new GameState { MalamKe = 5, MenitGim = JamGim.MulaiMalam };
            JamGim.Maju(m6, 125f);
            JamGim.Maju(m5, 125f);
            Assert.AreEqual(JamGim.MulaiMalam + 30f, m6.MenitGim, 0.001f);
            Assert.AreEqual(JamGim.MulaiMalam + 60f, m5.MenitGim, 0.001f);
        }

        [Test]
        public void Malam6KursiMenungguJamObatLaluSidang()
        {
            var s = new GameState { MalamKe = 6, MenitGim = 19 * 60f };
            Assert.AreEqual(JamGim.Jam20, JamGim.KejadianBerikutnya(s));
            s.MenitGim = JamGim.Jam20 + 10f;
            Assert.IsNull(JamGim.KejadianBerikutnya(s));
            Assert.IsTrue(KondisiIbu.BeriObat(s));
            Assert.AreEqual(JamGim.Jam21, JamGim.KejadianBerikutnya(s));
        }

        [Test]
        public void Malam6TidakMenungguSetelahSidang()
        {
            var s = new GameState { MalamKe = 6, MenitGim = 19 * 60f, HasilSidang = HasilSidang.Berhasil };
            Assert.IsNull(JamGim.KejadianBerikutnya(s));
        }
}
}
