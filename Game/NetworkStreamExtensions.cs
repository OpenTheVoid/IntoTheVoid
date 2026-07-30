// Decompiled with JetBrains decompiler
// Type: NetworkStreamExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.IO;
using System.Net.Sockets;

#nullable disable
public static class NetworkStreamExtensions
{
  public static int ReadSafely(this NetworkStream stream, byte[] buffer, int offset, int size)
  {
    try
    {
      if (stream.CanRead)
        return stream.Read(buffer, offset, size);
      LogManager.NetLogError("stream cant read");
      return 0;
    }
    catch (IOException ex)
    {
      return 0;
    }
  }

  public static bool ReadExactly(this NetworkStream stream, byte[] buffer, int amount)
  {
    int num;
    for (int offset = 0; offset < amount; offset += num)
    {
      int size = amount - offset;
      num = stream.ReadSafely(buffer, offset, size);
      if (num == 0)
        return false;
    }
    return true;
  }
}
