// Decompiled with JetBrains decompiler
// Type: MsgCompressGzip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public class MsgCompressGzip : MsgCompressBase
{
  public override byte[] CompressBytes(byte[] data) => ZipUtils.CompressBytes(data);

  public override byte[] DecompressBytes(byte[] data) => ZipUtils.DecompressBytes(data);

  public override string GetCompressType() => "gzip";
}
