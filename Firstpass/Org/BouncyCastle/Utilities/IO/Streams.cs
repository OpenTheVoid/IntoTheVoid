// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.IO.Streams
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

#nullable disable
namespace Org.BouncyCastle.Utilities.IO;

public sealed class Streams
{
  private const int BufferSize = 512 /*0x0200*/;

  private Streams()
  {
  }

  public static void Drain(Stream inStr)
  {
    byte[] buffer = new byte[512 /*0x0200*/];
    do
      ;
    while (inStr.Read(buffer, 0, buffer.Length) > 0);
  }

  public static byte[] ReadAll(Stream inStr)
  {
    MemoryStream outStr = new MemoryStream();
    Streams.PipeAll(inStr, (Stream) outStr);
    return outStr.ToArray();
  }

  public static byte[] ReadAllLimited(Stream inStr, int limit)
  {
    MemoryStream outStr = new MemoryStream();
    Streams.PipeAllLimited(inStr, (long) limit, (Stream) outStr);
    return outStr.ToArray();
  }

  public static int ReadFully(Stream inStr, byte[] buf)
  {
    return Streams.ReadFully(inStr, buf, 0, buf.Length);
  }

  public static int ReadFully(Stream inStr, byte[] buf, int off, int len)
  {
    int num1;
    int num2;
    for (num1 = 0; num1 < len; num1 += num2)
    {
      num2 = inStr.Read(buf, off + num1, len - num1);
      if (num2 < 1)
        break;
    }
    return num1;
  }

  public static void PipeAll(Stream inStr, Stream outStr)
  {
    byte[] buffer = new byte[512 /*0x0200*/];
    int count;
    while ((count = inStr.Read(buffer, 0, buffer.Length)) > 0)
      outStr.Write(buffer, 0, count);
  }

  public static long PipeAllLimited(Stream inStr, long limit, Stream outStr)
  {
    byte[] buffer = new byte[512 /*0x0200*/];
    long num = 0;
    int count;
    while ((count = inStr.Read(buffer, 0, buffer.Length)) > 0)
    {
      if (limit - num < (long) count)
        throw new StreamOverflowException("Data Overflow");
      num += (long) count;
      outStr.Write(buffer, 0, count);
    }
    return num;
  }
}
