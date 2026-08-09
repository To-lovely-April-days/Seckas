using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class StringExtensions
    {
        public static bool ContainsAnyCase(this string text, string valueToSearchFor)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            return text.ToLower().Contains(valueToSearchFor.ToLower());
        }

        public static string Replace(this string str, string oldValue, string newValue, StringComparison comparison)
        {
            StringBuilder stringBuilder = new StringBuilder();
            int num = 0;
            int num2;
            for (num2 = str.IndexOf(oldValue, comparison); num2 != -1; num2 = str.IndexOf(oldValue, num2, comparison))
            {
                stringBuilder.Append(str.Substring(num, num2 - num));
                stringBuilder.Append(newValue);
                num2 += oldValue.Length;
                num = num2;
            }

            stringBuilder.Append(str.Substring(num));
            return stringBuilder.ToString();
        }

        public static string Encrypt(this string text)
        {
            return text.Encrypt(null, (DataProtectionScope)1);
        }

        public static string Encrypt(this string text, string entropy, DataProtectionScope scope)
        {
            //IL_0022: Unknown result type (might be due to invalid IL or missing references)
            try
            {
                byte[] bytes = Encoding.ASCII.GetBytes(text);
                byte[] array = null;
                if (!string.IsNullOrEmpty(entropy))
                {
                    array = Encoding.ASCII.GetBytes(entropy);
                }

                return Convert.ToBase64String(ProtectedData.Protect(bytes, array, scope));
            }
            catch
            {
                return string.Empty;
            }
        }

        public static string Decrypt(this string text)
        {
            return text.Decrypt(null, (DataProtectionScope)1);
        }

        public static string Decrypt(this string encryptedText, string entropy, DataProtectionScope scope)
        {
            //IL_001d: Unknown result type (might be due to invalid IL or missing references)
            try
            {
                byte[] array = Convert.FromBase64String(encryptedText);
                byte[] array2 = null;
                if (!string.IsNullOrEmpty(entropy))
                {
                    array2 = Encoding.ASCII.GetBytes(entropy);
                }

                byte[] bytes = ProtectedData.Unprotect(array, array2, scope);
                return Encoding.ASCII.GetString(bytes);
            }
            catch
            {
                return string.Empty;
            }
        }

        public static byte[] ToByteArray(this string text)
        {
            return Encoding.ASCII.GetBytes(text);
        }
    }
}
