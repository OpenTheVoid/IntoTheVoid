// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.EC.Multiplier.FixedPointPreCompInfo
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Math.EC.Multiplier;

public class FixedPointPreCompInfo : PreCompInfo
{
  protected ECPoint[] m_preComp;
  protected int m_width = -1;

  public virtual ECPoint[] PreComp
  {
    get => this.m_preComp;
    set => this.m_preComp = value;
  }

  public virtual int Width
  {
    get => this.m_width;
    set => this.m_width = value;
  }
}
