// Decompiled with JetBrains decompiler
// Type: DynamicGetWeaponPointPosComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class DynamicGetWeaponPointPosComponent : SkillComponentBase
{
  public SharedPVector3 R_Pos;

  public override void OnAwake(int uid) => this.R_Pos?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    DynamicGetWeaponPointPosComponent pointPosComponent = ReferencePool.Acquire<DynamicGetWeaponPointPosComponent>();
    pointPosComponent.R_Pos = this.R_Pos?.Copy();
    return (IComponent) pointPosComponent;
  }

  public override void Clear()
  {
    SharedPVector3 rPos = this.R_Pos;
    if (rPos == null)
      return;
    ((IReference) rPos).Release();
  }

  public override bool OnEnter()
  {
    base.OnEnter();
    this.R_Pos?.SetValue(this.m_CasterObj.GetBeObjectPos());
    return true;
  }
}
