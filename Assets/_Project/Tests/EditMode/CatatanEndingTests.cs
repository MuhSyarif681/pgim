using NUnit.Framework;
using TheSending.Core;

namespace TheSending.Tests
{
    public class CatatanEndingTests
    {
        [Test] public void KosongBelumAdaEnding() { Assert.AreEqual(0, CatatanEnding.Jumlah(0)); Assert.IsFalse(CatatanEnding.Sudah(0, Ending.Sejati)); }
        [Test] public void TambahMencatatSatuEnding()
        {
            int c = CatatanEnding.Tambah(0, Ending.Fitnah);
            Assert.IsTrue(CatatanEnding.Sudah(c, Ending.Fitnah));
            Assert.IsFalse(CatatanEnding.Sudah(c, Ending.Sejati));
            Assert.AreEqual(1, CatatanEnding.Jumlah(c));
        }
        [Test] public void TambahDuaKaliTidakMenghitungGanda() => Assert.AreEqual(1, CatatanEnding.Jumlah(CatatanEnding.Tambah(CatatanEnding.Tambah(0, Ending.Sejati), Ending.Sejati)));
        [Test] public void BelumBukanEnding() => Assert.AreEqual(0, CatatanEnding.Tambah(0, Ending.Belum));
        [Test] public void JudulSesuaiGameStory()
        {
            Assert.AreEqual("Ending Sejati", CatatanEnding.Judul(Ending.Sejati)); Assert.AreEqual("Terang", CatatanEnding.Subjudul(Ending.Sejati));
            Assert.AreEqual("Ending Fitnah", CatatanEnding.Judul(Ending.Fitnah)); Assert.AreEqual("Api", CatatanEnding.Subjudul(Ending.Fitnah));
            Assert.AreEqual("Ending Balas Dendam", CatatanEnding.Judul(Ending.BalasDendam)); Assert.AreEqual("Santet Balik", CatatanEnding.Subjudul(Ending.BalasDendam));
            Assert.AreEqual("Ending Terlambat", CatatanEnding.Judul(Ending.Terlambat)); Assert.AreEqual("Malam Ketujuh", CatatanEnding.Subjudul(Ending.Terlambat));
        }
    }
}
