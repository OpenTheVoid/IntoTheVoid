// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondAimLeftOrRight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Character;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondAimLeftOrRight : ConditionBase
{
  public CondAimLeftOrRight.EAimType AimType;

  public override IConditionComponent Copy()
  {
    CondAimLeftOrRight condAimLeftOrRight = ReferencePool.Acquire<CondAimLeftOrRight>();
    condAimLeftOrRight.AimType = this.AimType;
    return (IConditionComponent) condAimLeftOrRight;
  }

  public override bool OnCondition()
  {
    BeUnit ownerFromUnit = this.GetOwnerFromUnit();
    if (ownerFromUnit == null || !(ownerFromUnit is CharacterUnit characterUnit))
      return false;
    AnimatorMonitor animatorMonitor = characterUnit.beObject.AnimatorMonitor;
    return this.AimType == CondAimLeftOrRight.EAimType.BackLeft ? (double) animatorMonitor.AimPos.y <= 0.0 && (double) animatorMonitor.AimPos.x <= 0.0 : this.AimType == CondAimLeftOrRight.EAimType.BackRight && (double) animatorMonitor.AimPos.y <= 0.0 && (double) animatorMonitor.AimPos.x >= 0.0;
  }

  public enum EAimType
  {
    None,
    BackLeft,
    BackRight,
  }
}
