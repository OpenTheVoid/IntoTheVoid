// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.EC.ScaleXPointMap
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Math.EC;

public class ScaleXPointMap : ECPointMap
{
  protected readonly ECFieldElement scale;

  public ScaleXPointMap(ECFieldElement scale) => this.scale = scale;

  public virtual ECPoint Map(ECPoint p) => p.ScaleX(this.scale);
}
