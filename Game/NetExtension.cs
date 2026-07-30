// Decompiled with JetBrains decompiler
// Type: NetExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Net.Sockets;

#nullable disable
public static class NetExtension
{
  public static bool IsOnline(this TcpClient c)
  {
    int num = !c.Client.Poll(1000, SelectMode.SelectRead) || c.Client.Available != 0 ? (!c.Client.Connected ? 1 : 0) : 1;
    return !(c.Client.Poll(1000, SelectMode.SelectRead) & c.Client.Available == 0) && c.Client.Connected;
  }
}
