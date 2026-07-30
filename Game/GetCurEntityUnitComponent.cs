// Decompiled with JetBrains decompiler
// Type: GetCurEntityUnitComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class GetCurEntityUnitComponent : EntityComponentBase
{
  public SharedPBeUnit CurEntityUnit;

  public override void OnAwake(int uid) => this.CurEntityUnit?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    GetCurEntityUnitComponent entityUnitComponent = ReferencePool.Acquire<GetCurEntityUnitComponent>();
    entityUnitComponent.CurEntityUnit = this.CurEntityUnit?.Copy();
    return (IComponent) entityUnitComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit curEntityUnit = this.CurEntityUnit;
    if (curEntityUnit == null)
      return;
    ((IReference) curEntityUnit).Release();
  }

  public override bool OnEnter()
  {
    this.CurEntityUnit?.SetValue((BeUnit) this.m_Entity);
    return base.OnEnter();
  }
}
