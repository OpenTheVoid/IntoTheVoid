// Decompiled with JetBrains decompiler
// Type: CommonRecoverWeaknessUnitComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;

#nullable disable
public class CommonRecoverWeaknessUnitComponent : CommonComponentBase
{
  public SharedPBeUnit TargetUnit;
  public SharedPInt ID;
  public SharedPFloat RecoverTimer;

  public override void EditorInit()
  {
    this.TargetUnit = SharedPBeUnit.Acquire();
    this.ID = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.TargetUnit?.SafeSetReferenceID(uid);
    this.ID?.SafeSetReferenceID(uid);
    this.RecoverTimer?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonRecoverWeaknessUnitComponent weaknessUnitComponent = ReferencePool.Acquire<CommonRecoverWeaknessUnitComponent>();
    weaknessUnitComponent.TargetUnit = this.TargetUnit?.Copy();
    weaknessUnitComponent.ID = this.ID?.Copy();
    weaknessUnitComponent.RecoverTimer = this.RecoverTimer?.Copy();
    return (IComponent) weaknessUnitComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit targetUnit = this.TargetUnit;
    if (targetUnit != null)
      ((IReference) targetUnit).Release();
    SharedPInt id = this.ID;
    if (id != null)
      ((IReference) id).Release();
    SharedPFloat recoverTimer = this.RecoverTimer;
    if (recoverTimer == null)
      return;
    ((IReference) recoverTimer).Release();
  }

  public override bool OnEnter()
  {
    if (this.TargetUnit == null || this.ID == null)
      return false;
    BeAttachPointUnit[] beAttachPointUnitArray1;
    switch (this.TargetUnit.Value)
    {
      case EnemyUnit enemyUnit:
        beAttachPointUnitArray1 = enemyUnit.GetAttachPoints();
        break;
      case InteractiveUnit interactiveUnit:
        beAttachPointUnitArray1 = interactiveUnit.GetAttachPoints();
        break;
      default:
        beAttachPointUnitArray1 = (BeAttachPointUnit[]) null;
        break;
    }
    BeAttachPointUnit[] beAttachPointUnitArray2 = beAttachPointUnitArray1;
    if (beAttachPointUnitArray2 == null)
      return false;
    foreach (BeAttachPointUnit beAttachPointUnit in beAttachPointUnitArray2)
    {
      BeAttachPointUnit weakness = beAttachPointUnit;
      if (weakness != null && weakness.ExcelID == this.ID.Value)
      {
        SharedPFloat recoverTimer = this.RecoverTimer;
        Timing.CallDelayed(recoverTimer != null ? recoverTimer.GetValue() : 0.0f, (Action) (() => weakness.Recover()));
        break;
      }
    }
    return true;
  }

  public override bool OnExit() => true;
}
