// Decompiled with JetBrains decompiler
// Type: CommonCharacterStopAbility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.AddOns.Agility;
using Opsive.UltimateCharacterController.Character.Abilities;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonCharacterStopAbility : CommonComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<CommonCharacterStopAbility>();
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    if (this.Caster is CharacterUnit caster)
    {
      if ((Object) caster.beObject == (Object) null || (Object) caster.beObject.CharacterLocomotion == (Object) null)
        return false;
      DashEx ability = caster.beObject.CharacterLocomotion.GetAbility<DashEx>();
      if (ability != null)
        caster.beObject.CharacterLocomotion.TryStopAbility((Ability) ability);
    }
    return true;
  }

  public override bool OnExit() => true;
}
