// Decompiled with JetBrains decompiler
// Type: ZipUtils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.IO;
using System.IO.Compression;
using System.Text;

#nullable disable
public class ZipUtils
{
  public static string CompressString(string str)
  {
    return Convert.ToBase64String(ZipUtils.CompressBytes(Encoding.GetEncoding("UTF-8").GetBytes(str)));
  }

  public static string DecompressString(string str)
  {
    byte[] bytes = ZipUtils.DecompressBytes(Convert.FromBase64String(str));
    return Encoding.GetEncoding("UTF-8").GetString(bytes);
  }

  public static byte[] CompressBytes(byte[] data)
  {
    try
    {
      MemoryStream memoryStream = new MemoryStream();
      GZipStream gzipStream = new GZipStream((Stream) memoryStream, CompressionMode.Compress, true);
      gzipStream.Write(data, 0, data.Length);
      gzipStream.Close();
      byte[] buffer = new byte[memoryStream.Length];
      memoryStream.Position = 0L;
      memoryStream.Read(buffer, 0, buffer.Length);
      memoryStream.Close();
      return buffer;
    }
    catch (Exception ex)
    {
      throw new Exception(ex.Message);
    }
  }

  public static byte[] DecompressBytes(byte[] data)
  {
    try
    {
      MemoryStream memoryStream1 = new MemoryStream(data);
      GZipStream gzipStream = new GZipStream((Stream) memoryStream1, CompressionMode.Decompress, true);
      MemoryStream memoryStream2 = new MemoryStream();
      byte[] buffer = new byte[4096 /*0x1000*/];
      while (true)
      {
        int count = gzipStream.Read(buffer, 0, buffer.Length);
        if (count > 0)
          memoryStream2.Write(buffer, 0, count);
        else
          break;
      }
      gzipStream.Close();
      memoryStream1.Close();
      memoryStream2.Position = 0L;
      byte[] array = memoryStream2.ToArray();
      memoryStream2.Close();
      return array;
    }
    catch (Exception ex)
    {
      throw new Exception(ex.Message);
    }
  }
}
