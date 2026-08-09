using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    /// <summary>
    /// des加解密
    /// </summary>
    public class DESEncrypt
    {
        /// <summary>
        /// DES加密
        /// </summary>
        /// <param name="str">需要加密的字符串</param>
        /// <param name="sKey">密匙</param>
        /// <returns></returns>
        public static string Encrypt(string str,string sKey="BioHandl")
        {

            if (string.IsNullOrEmpty(str)) return str;
            StringBuilder sb = new StringBuilder();
            using (DESCryptoServiceProvider des = new())
            {
                byte[] key = ASCIIEncoding.ASCII.GetBytes(sKey);
                byte[] iv = ASCIIEncoding.ASCII.GetBytes(sKey);
                byte[] dataByteArray = Encoding.UTF8.GetBytes(str);
                des.Mode = System.Security.Cryptography.CipherMode.CBC;
                des.Key = key;
                des.IV = iv;
                string encrypt = "";
                using (MemoryStream ms = new MemoryStream())
                using (CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(dataByteArray, 0, dataByteArray.Length);
                    cs.FlushFinalBlock();
                    encrypt = Convert.ToBase64String(ms.ToArray());
                }
                return encrypt;
            }
        }

        /// <summary>
        /// DES解密
        /// </summary>
        /// <param name="pToDecrypt">需要解密的字符串</param>
        /// <param name="sKey">密匙</param>
        /// <returns></returns>
        public static string Decrypt(string str, string sKey = "BioHandl")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(str)) return str;
                byte[] inputByteArray = Convert.FromBase64String(str);
                using (DESCryptoServiceProvider des = new())
                {
                    des.Key = ASCIIEncoding.ASCII.GetBytes(sKey);
                    des.IV = ASCIIEncoding.ASCII.GetBytes(sKey);
                    System.IO.MemoryStream ms = new System.IO.MemoryStream();
                    using (CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(inputByteArray, 0, inputByteArray.Length);
                        cs.FlushFinalBlock();
                        cs.Close();
                    }
                    string strs = Encoding.UTF8.GetString(ms.ToArray());
                    ms.Close();
                    return strs;
                }
            }
            catch (Exception ex)
            {
                return str;
            }
        }
    }
}
