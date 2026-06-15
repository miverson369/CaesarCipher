using System;
using System.Collections.Generic;
using System.Text;

namespace CaesarCipher
{
    public class StubCaesarCipher
    {
        public string Encrypt(string message, int key)
        {
            return "";
        }

        public string Decrypt(string message, int key)
        {
            return "";
        }
    }
    public class CaesarCipher
    {
        public string Encrypt(string message, int key)
        {
            string result = "";

            foreach (char c in message)
            {
                if (char.IsLetter(c))
                {
                    char offset = char.IsUpper(c) ? 'A' : 'a';

                    result += (char)(((c - offset + key) % 26) + offset);
                }
                else
                {
                    result += c;
                }
            }
            return result;
        }

        public string Decrypt(string message, int key)
        {
            string result = "";

            foreach (char c in message)
            {
                if (char.IsLetter(c))
                {
                    char offset = char.IsUpper(c) ? 'A' : 'a';

                    result += (char)(((c - offset - key + 26) % 26) + offset);
                }
                else
                {
                    result += c;
                }
            }

            return result;
        }
    }


}
