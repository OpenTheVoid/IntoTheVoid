// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.EC.Multiplier.WTauNafPreCompInfo
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Math.EC.Multiplier;

public class WTauNafPreCompInfo : PreCompInfo
{
  protected AbstractF2mPoint[] m_preComp;

  public virtual AbstractF2mPoint[] PreComp
  {
    get => this.m_preComp;
    set => this.m_preComp = value;
  }
}
