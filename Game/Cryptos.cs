// Decompiled with JetBrains decompiler
// Type: Cryptos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Security.Cryptography;
using System.Text;

#nullable disable
public class Cryptos
{
  public static string AESEncrypt(string text, string key, string iv)
  {
    RijndaelManaged rijndaelManaged = new RijndaelManaged();
    rijndaelManaged.Mode = CipherMode.CBC;
    rijndaelManaged.Padding = PaddingMode.PKCS7;
    switch (key.Length)
    {
      case 16 /*0x10*/:
      case 24:
      case 32 /*0x20*/:
        rijndaelManaged.KeySize = key.Length * 8;
        if (iv.Length * 8 != rijndaelManaged.BlockSize)
          throw new Exception("Cipher IV length must equal block size");
        byte[] bytes1 = Encoding.UTF8.GetBytes(key);
        byte[] bytes2 = Encoding.UTF8.GetBytes(iv);
        rijndaelManaged.Key = bytes1;
        rijndaelManaged.IV = bytes2;
        ICryptoTransform encryptor = rijndaelManaged.CreateEncryptor();
        byte[] bytes3 = Encoding.UTF8.GetBytes(text);
        byte[] inputBuffer = bytes3;
        int length = bytes3.Length;
        return Convert.ToBase64String(encryptor.TransformFinalBlock(inputBuffer, 0, length));
      default:
        throw new Exception("Cipher key not compliant");
    }
  }

  public static string AESDecrypt(string encrypted, string key, string iv)
  {
    RijndaelManaged rijndaelManaged = new RijndaelManaged();
    rijndaelManaged.Mode = CipherMode.CBC;
    rijndaelManaged.Padding = PaddingMode.PKCS7;
    switch (key.Length)
    {
      case 16 /*0x10*/:
      case 24:
      case 32 /*0x20*/:
        rijndaelManaged.KeySize = key.Length * 8;
        if (iv.Length * 8 != rijndaelManaged.BlockSize)
          throw new Exception("Cipher IV length must equal block size");
        byte[] bytes1 = Encoding.UTF8.GetBytes(key);
        byte[] bytes2 = Encoding.UTF8.GetBytes(iv);
        rijndaelManaged.Key = bytes1;
        rijndaelManaged.IV = bytes2;
        ICryptoTransform decryptor = rijndaelManaged.CreateDecryptor();
        byte[] numArray = Convert.FromBase64String(encrypted);
        byte[] inputBuffer = numArray;
        int length = numArray.Length;
        return Encoding.UTF8.GetString(decryptor.TransformFinalBlock(inputBuffer, 0, length));
      default:
        throw new Exception("Cipher key not compliant");
    }
  }
}
