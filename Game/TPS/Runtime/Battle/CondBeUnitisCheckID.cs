// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondBeUnitisCheckID
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondBeUnitisCheckID : ConditionBase
{
  public SharedPBeUnit CheckTarget;
  public SharedPInt m_BeUnitID;
  public SharedPBool Trigger;

  public override void EditorInit()
  {
    this.m_BeUnitID = SharedPInt.Acquire();
    this.CheckTarget = SharedPBeUnit.Acquire();
    this.Trigger = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.CheckTarget?.SafeSetReferenceID(uid);
    this.Trigger?.SafeSetReferenceID(uid);
    this.m_BeUnitID?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    SharedPBeUnit checkTarget = this.CheckTarget;
    if (checkTarget != null)
      ((IReference) checkTarget).Release();
    SharedPBool trigger = this.Trigger;
    if (trigger != null)
      ((IReference) trigger).Release();
    SharedPInt beUnitId = this.m_BeUnitID;
    if (beUnitId == null)
      return;
    ((IReference) beUnitId).Release();
  }

  public override IConditionComponent Copy()
  {
    CondBeUnitisCheckID condBeUnitisCheckId = ReferencePool.Acquire<CondBeUnitisCheckID>();
    condBeUnitisCheckId.CheckTarget = this.CheckTarget?.Copy();
    condBeUnitisCheckId.Trigger = this.Trigger?.Copy();
    condBeUnitisCheckId.m_BeUnitID = this.m_BeUnitID?.Copy();
    return (IConditionComponent) condBeUnitisCheckId;
  }

  public override bool OnCondition()
  {
    BeUnit beUnit = this.CheckTarget?.Value ?? this.GetOwnerFromUnit();
    SharedPInt beUnitId = this.m_BeUnitID;
    int num = beUnitId != null ? beUnitId.Value : 0;
    return beUnit.ExcelID == num == !this.Trigger.Value;
  }
}
