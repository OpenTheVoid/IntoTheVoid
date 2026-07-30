// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultCompressionHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using ICSharpCode.SharpZipLib.GZip;
using ICSharpCode.SharpZipLib.Zip.Compression.Streams;
using System;
using System.IO;

#nullable disable
namespace UnityGameFramework.Runtime;

public class DefaultCompressionHelper : Utility.Compression.ICompressionHelper
{
  private const int CachedBytesLength = 4096 /*0x1000*/;
  private readonly byte[] m_CachedBytes = new byte[4096 /*0x1000*/];

  public bool Compress(byte[] bytes, int offset, int length, Stream compressedStream)
  {
    if (bytes == null || offset < 0 || length < 0 || offset + length > bytes.Length)
      return false;
    if (compressedStream == null)
      return false;
    try
    {
      GZipOutputStream gzipOutputStream = new GZipOutputStream(compressedStream);
      ((Stream) gzipOutputStream).Write(bytes, offset, length);
      ((DeflaterOutputStream) gzipOutputStream).Finish();
      DefaultCompressionHelper.ProcessHeader(compressedStream);
      return true;
    }
    catch
    {
      return false;
    }
  }

  public bool Compress(Stream stream, Stream compressedStream)
  {
    if (stream == null)
      return false;
    if (compressedStream == null)
      return false;
    try
    {
      GZipOutputStream gzipOutputStream = new GZipOutputStream(compressedStream);
      int count;
      while ((count = stream.Read(this.m_CachedBytes, 0, 4096 /*0x1000*/)) > 0)
        ((Stream) gzipOutputStream).Write(this.m_CachedBytes, 0, count);
      ((DeflaterOutputStream) gzipOutputStream).Finish();
      DefaultCompressionHelper.ProcessHeader(compressedStream);
      return true;
    }
    catch
    {
      return false;
    }
    finally
    {
      Array.Clear((Array) this.m_CachedBytes, 0, 4096 /*0x1000*/);
    }
  }

  public bool Decompress(byte[] bytes, int offset, int length, Stream decompressedStream)
  {
    if (bytes == null || offset < 0 || length < 0 || offset + length > bytes.Length || decompressedStream == null)
      return false;
    MemoryStream memoryStream = (MemoryStream) null;
    try
    {
      memoryStream = new MemoryStream(bytes, offset, length, false);
      using (GZipInputStream gzipInputStream = new GZipInputStream((Stream) memoryStream))
      {
        int count;
        while ((count = ((Stream) gzipInputStream).Read(this.m_CachedBytes, 0, 4096 /*0x1000*/)) > 0)
          decompressedStream.Write(this.m_CachedBytes, 0, count);
      }
      return true;
    }
    catch
    {
      return false;
    }
    finally
    {
      memoryStream?.Dispose();
      Array.Clear((Array) this.m_CachedBytes, 0, 4096 /*0x1000*/);
    }
  }

  public bool Decompress(Stream stream, Stream decompressedStream)
  {
    if (stream == null)
      return false;
    if (decompressedStream == null)
      return false;
    try
    {
      GZipInputStream gzipInputStream = new GZipInputStream(stream);
      int count;
      while ((count = ((Stream) gzipInputStream).Read(this.m_CachedBytes, 0, 4096 /*0x1000*/)) > 0)
        decompressedStream.Write(this.m_CachedBytes, 0, count);
      return true;
    }
    catch
    {
      return false;
    }
    finally
    {
      Array.Clear((Array) this.m_CachedBytes, 0, 4096 /*0x1000*/);
    }
  }

  private static void ProcessHeader(Stream compressedStream)
  {
  }
}
