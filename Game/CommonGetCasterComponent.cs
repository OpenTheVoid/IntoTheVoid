// Decompiled with JetBrains decompiler
// Type: CommonGetCasterComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonGetCasterComponent : CommonComponentBase
{
  public SharedPBeUnit R_Caster;

  public override void OnAwake(int uid) => this.R_Caster?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonGetCasterComponent getCasterComponent = ReferencePool.Acquire<CommonGetCasterComponent>();
    getCasterComponent.R_Caster = this.R_Caster?.Copy();
    return (IComponent) getCasterComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit rCaster = this.R_Caster;
    if (rCaster == null)
      return;
    ((IReference) rCaster).Release();
  }

  public override bool OnEnter()
  {
    this.R_Caster?.SetValue(this.Caster);
    return base.OnEnter();
  }
}
