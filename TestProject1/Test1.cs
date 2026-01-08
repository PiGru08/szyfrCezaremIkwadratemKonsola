using szyfrCezarem;

namespace TestProject1
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethodSzyfrCezaremJezeliDanePodstawowe()
        {
            Assert.AreEqual("def", Szyfr.szyfrujCezarem(3, "abc"));
        }
        [TestMethod]
        public void TestMethodSzyfrCezaremJezeliZawijanie()
        {
            Assert.AreEqual("abc", Szyfr.szyfrujCezarem(3, "xyz"));
        }
        [TestMethod]
        public void TestMethodSzyfrCezaremJezeliOdszyfrowanie()
        {
            Assert.AreEqual("abc", Szyfr.szyfrujCezarem(-3, "def"));
        }
        [TestMethod]
        public void TestMethodSzyfrCezaremJezeliKluczWiekszyNizDlugoscAlfabetu()
        {
            Assert.AreEqual("def", Szyfr.szyfrujCezarem(29, "abc"));
        }
        [TestMethod]
        public void TestMethodSzyfrCezaremJezeliSpacja()
        {
            Assert.AreEqual("cd ef", Szyfr.szyfrujCezarem(2, "ab cd"));
        }
        [TestMethod]
        public void TestMethodSzyfrCezaremJazeliKluczWiekszyNizDlugoscAlfabetu()
        {
            Assert.AreEqual("def", Szyfr.szyfrujCezarem(29, "abc"));
        }
        [TestMethod]
        public void TestMethodSzyfrCezaremJazeliSpacja()
        {
            Assert.AreEqual("cd ef", Szyfr.szyfrujCezarem(2, "ab cd"));
        }

        [TestMethod]
        public void TestMethodSzyfrKwadratemJezeliPustyOstatniWiersz()
        {
            Assert.AreEqual("prs_rat_oma_gi__", Szyfr.szyfrujKwadratem("programista"));
        }
        [TestMethod]
        public void TestMethodSzyfrKwadratemyJezeliOstatniWierszNiepelny()
        {
            Assert.AreEqual("pgmrr_oa_", Szyfr.szyfrujKwadratem("program"));
        }
        [TestMethod]
        public void TestMethodSzyfrKwadratemJezeliDlugoscKwadratemLiczbyz()
        {
            Assert.AreEqual("tmaa", Szyfr.szyfrujKwadratem("tama"));
        }
        [TestMethod]
        public void TestMethodSzyfrKwadratemyJezeliDlugosc1()
        {
            Assert.AreEqual("p", Szyfr.szyfrujKwadratem("p"));
        }
        [TestMethod]
        public void TestMethodSzyfrKwadratemyJezeliDlugosc0()
        {
            Assert.AreEqual("", Szyfr.szyfrujKwadratem(""));
        }

    }
        
}
