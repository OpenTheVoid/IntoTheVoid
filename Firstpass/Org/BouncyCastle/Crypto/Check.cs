// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Check
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto;

internal class Check
{
  internal static void DataLength(bool condition, string msg)
  {
    if (condition)
      throw new DataLengthException(msg);
  }

  internal static void DataLength(byte[] buf, int off, int len, string msg)
  {
    if (off + len > buf.Length)
      throw new DataLengthException(msg);
  }

  internal static void OutputLength(byte[] buf, int off, int len, string msg)
  {
    if (off + len > buf.Length)
      throw new OutputLengthException(msg);
  }
}
