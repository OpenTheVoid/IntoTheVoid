// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondInFocus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Character.Abilities;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondInFocus : ConditionBase
{
  public SharedPBeUnit TargetUnit;
  public SharedPBool CheckValue;

  public override void EditorInit() => this.CheckValue = SharedPBool.Acquire();

  public override void OnAwake(int uid)
  {
    this.CheckValue?.SafeSetReferenceID(uid);
    this.TargetUnit?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    SharedPBool checkValue = this.CheckValue;
    if (checkValue != null)
      ((IReference) checkValue).Release();
    SharedPBeUnit targetUnit = this.TargetUnit;
    if (targetUnit == null)
      return;
    ((IReference) targetUnit).Release();
  }

  public override bool OnCondition()
  {
    if (!(this.TargetUnit?.Value is CharacterUnit characterUnit) || !((Object) characterUnit.beObject != (Object) null))
      return false;
    FocusState focusStateAbility = characterUnit.beObject.FocusStateAbility;
    return focusStateAbility != null && focusStateAbility.IsActive == this.CheckValue.Value;
  }

  public override IConditionComponent Copy()
  {
    CondInFocus condInFocus = ReferencePool.Acquire<CondInFocus>();
    condInFocus.TargetUnit = this.TargetUnit?.Copy();
    condInFocus.CheckValue = this.CheckValue?.Copy();
    return (IConditionComponent) condInFocus;
  }
}
