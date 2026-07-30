// Decompiled with JetBrains decompiler
// Type: MD5Tool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

#nullable disable
public static class MD5Tool
{
  public static string GetFileMD5(string filePath)
  {
    try
    {
      if (!new FileInfo(filePath).Exists)
        return "";
      FileStream fileStream = new FileStream(filePath, FileMode.Open);
      byte[] data = new byte[(int) fileStream.Length];
      fileStream.Close();
      return MD5Tool.GetMD5(data);
    }
    catch (FileNotFoundException ex)
    {
      Debug.Log((object) ex.Message);
      return "";
    }
  }

  public static string GetObjectMD5(object obj)
  {
    if (obj != null)
      return MD5Tool.GetMD5(ByteTool.Object2Bytes(obj));
    Debug.LogError((object) "obj is Null !");
    return "";
  }

  public static int GetStringToHash(string content)
  {
    return MD5Tool.GetHashMD5(Encoding.Default.GetBytes(content));
  }

  public static string GetMD5FromString(string value)
  {
    return BitConverter.ToString(new MD5CryptoServiceProvider().ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-", "");
  }

  public static string GetMD5(byte[] data)
  {
    byte[] hash = new MD5CryptoServiceProvider().ComputeHash(data);
    string str = "";
    foreach (byte num in hash)
      str += Convert.ToString(num, 16 /*0x10*/);
    return !string.IsNullOrEmpty(str) ? str : "";
  }

  public static int GetHashMD5(byte[] data)
  {
    byte[] hash = new MD5CryptoServiceProvider().ComputeHash(data);
    int hashMd5 = 0;
    for (int index = 0; index < 4; ++index)
      hashMd5 += Convert.ToInt32(hash[index]) + Convert.ToInt32(hash[index + 1]) + Convert.ToInt32(hash[index + 2]) + Convert.ToInt32(hash[index]) << index * 8;
    return hashMd5;
  }

  public static int ToHash(this string content) => MD5Tool.GetStringToHash(content);
}
