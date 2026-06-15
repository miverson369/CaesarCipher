using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CaesarCipher
{
    [TestClass]
    public class CaesarCipherTests
    {
        [TestMethod]
        public void Encrypt_ShiftsLetterByThree()
        {
            CaesarCipherTests cipher = new CaesarCipherTests();

            string result = cipher.Encrypt("ABC", 3);

            Assert.AreEqual("DEF", result);
        }

        private string Encrypt(string v1, int v2)
        {
            throw new NotImplementedException();
        }

        [TestMethod]
        public void EncryptWrapsAroundAlphabet()
        {
            CaesarCipherTests cipher = new CaesarCipherTests();

            string result = cipher.Encrypt("XYZ", 3);

            Assert.AreEqual("ABC", result);
        }
        [TestMethod]
        public void Decrypt_ReturnsOriginalMessage()
        {
            CaesarCipher cipher = new CaesarCipher();

            string result = cipher.Decrypt("KHOOR", 3);

            Assert.AreEqual("HELLO", result);
        }
        [TestMethod]
        public void Decrypt(string message, int key)
        {
            throw new NotImplementedException();
        }
        [TestMethod]
        public void Encrypt_PreservesSpaces()
        {
            CaesarCipher cipher = new CaesarCipher();

            string result = cipher.Encrypt("HELLO WORLD", 3);

            Assert.AreEqual("KHOOR ZRUOG", result);
        }

        [TestMethod]
        public void Encrypt_LowercaseLetters()
        {
            CaesarCipher cipher = new CaesarCipher();

            string result = cipher.Encrypt("abc", 2);

            Assert.AreEqual("cde", result);
        }

        [TestMethod]
        public void Encrypt_LeavesNumbersUnchanged()
        {
            CaesarCipher cipher = new CaesarCipher();

            string result = cipher.Encrypt("ABC123", 3);

            Assert.AreEqual("DEF123", result);
        }
    }
}
