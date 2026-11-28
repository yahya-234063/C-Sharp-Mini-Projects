using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Encryption
{
    internal class EncryptionService
    {

        // Encryption
        public string FnEncryption(string input, string Key)
        {

            string result = "";
            char new_ch = '\0';

            for (int i = 0; i < input.Length; i++)
            {
                int KeyIndex = i % Key.Length;
                int KeyValue = int.Parse(Key[KeyIndex].ToString());

                char ch = input[i];
                int encrypt;

                if (Key.Length == 0)
                {
                    encrypt = (int)ch;
                }
                else
                {
                    encrypt = (int)ch + KeyValue;

                }

                new_ch = (char)encrypt;
                result += new_ch;
            }

            return result;
        }
        // Decryption
        public string FnDecryption(string input, string Key)
        {

            if (Key.Length == 0) return input;

            string result = "";

            for (int i = 0; i < input.Length; i++)
            {
                int keyIndex = i % Key.Length;
                int keyValue = int.Parse(Key[keyIndex].ToString());

                int decrypt = (int)input[i] - keyValue;
                char new_ch = (char)decrypt;

                result += new_ch;
            }

            return result;
        }


    }
}
