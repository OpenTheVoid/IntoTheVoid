// Decompiled with JetBrains decompiler
// Type: MD5Utils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

#nullable disable
public static class MD5Utils
{
  public static string GetObjectMD5(object obj)
  {
    if (obj != null)
      return MD5Utils.GetMD5(MD5Utils.Object2Bytes(obj));
    Debug.LogError((object) "obj is Null !");
    return "";
  }

  public static int GetObjectMD5Hash(object obj) => MD5Utils.GetHashMD5(MD5Utils.Object2Bytes(obj));

  public static byte[] Object2Bytes(object obj)
  {
    using (MemoryStream serializationStream = new MemoryStream())
    {
      new BinaryFormatter().Serialize((Stream) serializationStream, obj);
      return serializationStream.GetBuffer();
    }
  }

  public static int GetStringToHash(string content)
  {
    return MD5Utils.GetHashMD5(Encoding.UTF8.GetBytes(content));
  }

  public static string GetMD5(byte[] data)
  {
    byte[] hash = new MD5CryptoServiceProvider().ComputeHash(data);
    StringBuilder stringBuilder = new StringBuilder();
    foreach (byte num in hash)
      stringBuilder.Append(Convert.ToString(num, 16 /*0x10*/));
    return stringBuilder.ToString();
  }

  public static string GetMD5Base64(byte[] data)
  {
    using (MD5 md5 = MD5.Create())
      return Convert.ToBase64String(md5.ComputeHash(data));
  }

  public static int GetHashMD5(byte[] data)
  {
    byte[] hash = new MD5CryptoServiceProvider().ComputeHash(data);
    int hashMd5 = 0;
    for (int index = 0; index < 4; ++index)
      hashMd5 += Convert.ToInt32(hash[index]) + Convert.ToInt32(hash[index + 1]) + Convert.ToInt32(hash[index + 2]) + Convert.ToInt32(hash[index]) << index * 8;
    return hashMd5;
  }
}
