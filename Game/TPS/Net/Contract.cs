// Decompiled with JetBrains decompiler
// Type: TPS.Net.Contract
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.Net;

public struct Contract
{
  public int type;
  public uint id;
  public uint oriId;
  public string route;
  public int compressRoute;
  public bool compressed;
  public byte[] data;
  public bool error;
}
