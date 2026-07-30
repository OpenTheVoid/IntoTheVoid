// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondBeUnitState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondBeUnitState : ConditionBase
{
  public SharedPBool m_IsMoving;
  public SharedPBool m_IsInTheAir;

  public override void OnAwake(int UID)
  {
    this.m_IsMoving?.SafeSetReferenceID(UID);
    this.m_IsInTheAir?.SafeSetReferenceID(UID);
  }

  public override void Clear()
  {
    SharedPBool isMoving = this.m_IsMoving;
    if (isMoving != null)
      ((IReference) isMoving).Release();
    SharedPBool isInTheAir = this.m_IsInTheAir;
    if (isInTheAir == null)
      return;
    ((IReference) isInTheAir).Release();
  }

  public override IConditionComponent Copy()
  {
    CondBeUnitState condBeUnitState = ReferencePool.Acquire<CondBeUnitState>();
    condBeUnitState.m_IsMoving = this.m_IsMoving?.Copy();
    condBeUnitState.m_IsInTheAir = this.m_IsInTheAir?.Copy();
    return (IConditionComponent) condBeUnitState;
  }

  public override bool OnCondition()
  {
    if (!(this.GetOwnerFromUnit() is CharacterUnit ownerFromUnit))
    {
      Debug.LogError((object) "暂未实现非玩家的状态判断");
      return false;
    }
    return !ownerFromUnit.Invalid() && this.IsMoving(ownerFromUnit) && this.IsInTheAir(ownerFromUnit);
  }

  private bool IsMoving(CharacterUnit character)
  {
    return this.m_IsMoving == null || this.m_IsMoving.Value == character.beObject.IsMoving;
  }

  private bool IsInTheAir(CharacterUnit character)
  {
    return this.m_IsInTheAir == null || this.m_IsInTheAir.Value == !character.beObject.IsOnGround;
  }
}
