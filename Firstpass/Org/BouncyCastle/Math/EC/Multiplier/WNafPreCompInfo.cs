// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.EC.Multiplier.WNafPreCompInfo
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Math.EC.Multiplier;

public class WNafPreCompInfo : PreCompInfo
{
  protected ECPoint[] m_preComp;
  protected ECPoint[] m_preCompNeg;
  protected ECPoint m_twice;

  public virtual ECPoint[] PreComp
  {
    get => this.m_preComp;
    set => this.m_preComp = value;
  }

  public virtual ECPoint[] PreCompNeg
  {
    get => this.m_preCompNeg;
    set => this.m_preCompNeg = value;
  }

  public virtual ECPoint Twice
  {
    get => this.m_twice;
    set => this.m_twice = value;
  }
}
