using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Credimond.DAL
{
    public static class CommonUtility
    {
        #region [Unique Key]
        public static string GetUniqueKey(int len)
        {
            //int maxSize = Convert.ToInt32(txtNoofCharacter.Text.ToString());
            int maxSize = len;
            char[] chars = new char[62];
            //string a = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890″;
            string a = "ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            chars = a.ToCharArray();
            int size = maxSize;
            byte[] data = new byte[1];

            RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider();

            crypto.GetNonZeroBytes(data);
            size = maxSize;
            data = new byte[size];
            crypto.GetNonZeroBytes(data);
            StringBuilder result = new StringBuilder(size);
            foreach (byte b in data)
            {
                result.Append(chars[b % (chars.Length - 1)]);
            }
            return result.ToString();
        }

        public static string GetUniqueKey2(int len)
        {
            //int maxSize = Convert.ToInt32(txtNoofCharacter.Text.ToString());
            int maxSize = len;
            char[] chars = new char[62];
            //string a = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890″;
            string a = "1234567890";
            chars = a.ToCharArray();
            int size = maxSize;
            byte[] data = new byte[1];

            RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider();

            crypto.GetNonZeroBytes(data);
            size = maxSize;
            data = new byte[size];
            crypto.GetNonZeroBytes(data);
            StringBuilder result = new StringBuilder(size);
            foreach (byte b in data)
            {
                result.Append(chars[b % (chars.Length - 1)]);
            }
            return result.ToString();
        }


        #endregion

        #region [Checksum]
        //public static string GetChecksum(string message, string key)
        //{
        //    key = key ?? "0169418305934";
        //    var encoding = new System.Text.ASCIIEncoding();
        //    byte[] keyByte = encoding.GetBytes(key);
        //    byte[] messageBytes = encoding.GetBytes(message);
        //    using (var hmacsha512 = new HMACSHA512(keyByte))
        //    {
        //        byte[] hashmessage = hmacsha512.ComputeHash(messageBytes);
        //        return Convert.ToBase64String(hashmessage);
        //    }
        //}

        public static string GetChecksum(string message, string key)
        {
            key = key ?? "0169418305934";
            if ((key.Length % 2) == 1) key += '0';
            byte[] keyByte = new byte[key.Length / 2];
            for (int i = 0; i < key.Length; i += 2)
            {
                keyByte[i / 2] = Convert.ToByte(key.Substring(i, 2), 16);
            }
            byte[] messageBytes = Encoding.UTF8.GetBytes(message);
            using (var hmac = new HMACSHA512(keyByte))
            {
                byte[] hashValue = hmac.ComputeHash(messageBytes);
                return Convert.ToBase64String(hashValue);
            }
        }
        public static string GetChecksum1(string message, string key)
        {
            var hash = new StringBuilder();
            key = key ?? "0169418305934";
            if ((key.Length % 2) == 1) key += '0';
            byte[] keyByte = new byte[key.Length / 2];
            for (int i = 0; i < key.Length; i += 2)
            {
                keyByte[i / 2] = Convert.ToByte(key.Substring(i, 2), 16);
            }
            byte[] messageBytes = Encoding.UTF8.GetBytes(message);
            using (var hmac = new HMACSHA512(keyByte))
            {
                byte[] hashValue = hmac.ComputeHash(messageBytes);
                foreach (var theByte in hashValue)
                {
                    hash.Append(theByte.ToString("x2"));
                }
            }
            return hash.ToString();
        }
        #endregion

        #region [Mask]
        public static string GetMask(string strOriginal, int lastDigit)
        {
            string strResult = new String('X', strOriginal.Length - lastDigit) + strOriginal.Substring(strOriginal.Length - lastDigit);
            return strResult;
        }
        #endregion
    }
}