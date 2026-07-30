// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondTargetInDistance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondTargetInDistance : ConditionBase
{
  public SharedPBeUnit m_TargetUnit;
  public SharedPFloat m_MaxDis;

  public override void OnAwake(int uid)
  {
    this.m_TargetUnit?.SafeSetReferenceID(uid);
    this.m_MaxDis?.SafeSetReferenceID(uid);
  }

  public override IConditionComponent Copy()
  {
    CondTargetInDistance targetInDistance = ReferencePool.Acquire<CondTargetInDistance>();
    targetInDistance.m_TargetUnit = this.m_TargetUnit?.Copy();
    targetInDistance.m_MaxDis = this.m_MaxDis?.Copy();
    return (IConditionComponent) targetInDistance;
  }

  public override void Clear()
  {
    SharedPBeUnit targetUnit = this.m_TargetUnit;
    if (targetUnit != null)
      ((IReference) targetUnit).Release();
    SharedPFloat maxDis = this.m_MaxDis;
    if (maxDis == null)
      return;
    ((IReference) maxDis).Release();
  }

  public override bool OnCondition()
  {
    if ((Object) this.entity == (Object) null)
    {
      LogManager.LogError("Entity Is Null");
      return false;
    }
    if (this.m_MaxDis == null || (double) this.m_MaxDis.Value <= 0.0)
    {
      LogManager.LogError("m_MaxDis Is Null");
      return false;
    }
    BeObject beObject = this.m_TargetUnit?.Value?.beObject;
    return !((Object) beObject == (Object) null) && (double) (beObject.transform.position - this.entity.transform.position).magnitude <= (double) this.m_MaxDis.Value;
  }
}
