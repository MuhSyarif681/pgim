using NUnit.Framework;
using TheSending.Core;

namespace TheSending.Tests
{
    public class EfekKetikTests
    {
        [Test] public void HurufBertambahSesuaiWaktu() => Assert.AreEqual(20, EfekKetik.HurufTampil(0.5f, 100));
        [Test] public void TidakMelebihiPanjang() => Assert.AreEqual(10, EfekKetik.HurufTampil(99f, 10));
        [Test] public void WaktuNegatifNol() => Assert.AreEqual(0, EfekKetik.HurufTampil(-1f, 10));
        [Test] public void TeksKosongLangsungSelesai() => Assert.IsTrue(EfekKetik.Selesai(0f, 0));
        [Test] public void SelesaiSaatSemuaHurufTampil() { Assert.IsFalse(EfekKetik.Selesai(0.1f, 10)); Assert.IsTrue(EfekKetik.Selesai(0.25f, 10)); }
    }
}
