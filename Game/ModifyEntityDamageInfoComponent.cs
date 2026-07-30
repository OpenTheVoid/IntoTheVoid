// Decompiled with JetBrains decompiler
// Type: ModifyEntityDamageInfoComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class ModifyEntityDamageInfoComponent : EntityComponentBase
{
  public ElementFlag m_OverrideElementFlag;
  public SharedPInt elementNum;
  public ElementFlag m_AppendElementFlag;
  public SharedPFloat m_Element1Multi;
  public SharedPFloat m_Element2Multi;
  public SharedPFloat m_Element3Multi;
  public SharedPFloat m_Element4Multi;
  public SharedPFloat m_Element5Multi;

  public override void EditorInit()
  {
    this.m_Element1Multi = SharedPFloat.Acquire();
    this.m_Element2Multi = SharedPFloat.Acquire();
    this.m_Element3Multi = SharedPFloat.Acquire();
    this.m_Element4Multi = SharedPFloat.Acquire();
    this.m_Element5Multi = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.elementNum?.SafeSetReferenceID(uid);
    this.m_Element1Multi?.SafeSetReferenceID(uid);
    this.m_Element2Multi?.SafeSetReferenceID(uid);
    this.m_Element3Multi?.SafeSetReferenceID(uid);
    this.m_Element4Multi?.SafeSetReferenceID(uid);
    this.m_Element5Multi?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ModifyEntityDamageInfoComponent damageInfoComponent = ReferencePool.Acquire<ModifyEntityDamageInfoComponent>();
    damageInfoComponent.m_OverrideElementFlag = this.m_OverrideElementFlag;
    damageInfoComponent.elementNum = this.elementNum?.Copy();
    damageInfoComponent.m_AppendElementFlag = this.m_AppendElementFlag;
    damageInfoComponent.m_Element1Multi = this.m_Element1Multi?.Copy();
    damageInfoComponent.m_Element2Multi = this.m_Element2Multi?.Copy();
    damageInfoComponent.m_Element3Multi = this.m_Element3Multi?.Copy();
    damageInfoComponent.m_Element4Multi = this.m_Element4Multi?.Copy();
    damageInfoComponent.m_Element5Multi = this.m_Element5Multi?.Copy();
    return (IComponent) damageInfoComponent;
  }

  public override void Clear()
  {
    SharedPInt elementNum = this.elementNum;
    if (elementNum != null)
      ((IReference) elementNum).Release();
    SharedPFloat element1Multi = this.m_Element1Multi;
    if (element1Multi != null)
      ((IReference) element1Multi).Release();
    SharedPFloat element2Multi = this.m_Element2Multi;
    if (element2Multi != null)
      ((IReference) element2Multi).Release();
    SharedPFloat element3Multi = this.m_Element3Multi;
    if (element3Multi != null)
      ((IReference) element3Multi).Release();
    SharedPFloat element4Multi = this.m_Element4Multi;
    if (element4Multi != null)
      ((IReference) element4Multi).Release();
    SharedPFloat element5Multi = this.m_Element5Multi;
    if (element5Multi == null)
      return;
    ((IReference) element5Multi).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_OverrideElementFlag != ElementFlag.Null)
      this.m_Entity.ElementFlag = this.m_OverrideElementFlag;
    if (this.elementNum != null)
      this.m_Entity.ElementFlag = DamageCalculator.GetElementFlagByIndex(this.elementNum.GetValue());
    this.m_Entity.ElementFlag |= this.m_AppendElementFlag;
    return base.OnEnter();
  }
}
