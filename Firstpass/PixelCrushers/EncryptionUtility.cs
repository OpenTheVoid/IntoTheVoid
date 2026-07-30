// Decompiled with JetBrains decompiler
// Type: PixelCrushers.EncryptionUtility
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

public class EncryptionUtility
{
  private const int Iterations = 1000;

  public static string Encrypt(string plainText, string password)
  {
    if (string.IsNullOrEmpty(plainText) || string.IsNullOrEmpty(password))
      return string.Empty;
    DESCryptoServiceProvider cryptoServiceProvider = new DESCryptoServiceProvider();
    cryptoServiceProvider.GenerateIV();
    byte[] bytes1 = new Rfc2898DeriveBytes(password, cryptoServiceProvider.IV, 1000).GetBytes(8);
    using (MemoryStream memoryStream = new MemoryStream())
    {
      using (CryptoStream cryptoStream = new CryptoStream((Stream) memoryStream, cryptoServiceProvider.CreateEncryptor(bytes1, cryptoServiceProvider.IV), CryptoStreamMode.Write))
      {
        memoryStream.Write(cryptoServiceProvider.IV, 0, cryptoServiceProvider.IV.Length);
        byte[] bytes2 = Encoding.UTF8.GetBytes(plainText);
        cryptoStream.Write(bytes2, 0, bytes2.Length);
        cryptoStream.FlushFinalBlock();
        return Convert.ToBase64String(memoryStream.ToArray());
      }
    }
  }

  public static bool TryDecrypt(string cipherText, string password, out string plainText)
  {
    if (!string.IsNullOrEmpty(cipherText))
    {
      if (!string.IsNullOrEmpty(password))
      {
        try
        {
          using (MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(cipherText)))
          {
            DESCryptoServiceProvider cryptoServiceProvider = new DESCryptoServiceProvider();
            byte[] numArray = new byte[8];
            memoryStream.Read(numArray, 0, numArray.Length);
            byte[] bytes = new Rfc2898DeriveBytes(password, numArray, 1000).GetBytes(8);
            using (CryptoStream cryptoStream = new CryptoStream((Stream) memoryStream, cryptoServiceProvider.CreateDecryptor(bytes, numArray), CryptoStreamMode.Read))
            {
              using (StreamReader streamReader = new StreamReader((Stream) cryptoStream))
              {
                plainText = streamReader.ReadToEnd();
                return true;
              }
            }
          }
        }
        catch (Exception ex)
        {
          Debug.LogError((object) ("Dialogue System Menus: Can't decrypt data: + " + ex.Message));
          plainText = string.Empty;
          return false;
        }
      }
    }
    plainText = string.Empty;
    return false;
  }
}
