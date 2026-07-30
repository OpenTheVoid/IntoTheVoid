// Decompiled with JetBrains decompiler
// Type: CommonFlyAbilityComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.AddOns.Agility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Utility.Builders;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonFlyAbilityComponent : CommonComponentBase
{
  public SharedPFloat MinPitchLimit;
  public SharedPFloat MaxPitchLimit;

  public new virtual void EditorInit()
  {
    this.MinPitchLimit = SharedPFloat.EditorAcquire(-90f);
    this.MaxPitchLimit = SharedPFloat.EditorAcquire(90f);
  }

  public override void OnAwake(int uid)
  {
    this.MinPitchLimit?.SafeSetReferenceID(uid);
    this.MaxPitchLimit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonFlyAbilityComponent abilityComponent = ReferencePool.Acquire<CommonFlyAbilityComponent>();
    abilityComponent.MinPitchLimit = this.MinPitchLimit?.Copy();
    abilityComponent.MaxPitchLimit = this.MaxPitchLimit?.Copy();
    return (IComponent) abilityComponent;
  }

  public override void Clear()
  {
    SharedPFloat minPitchLimit = this.MinPitchLimit;
    if (minPitchLimit != null)
      ((IReference) minPitchLimit).Release();
    SharedPFloat maxPitchLimit = this.MaxPitchLimit;
    if (maxPitchLimit == null)
      return;
    ((IReference) maxPitchLimit).Release();
  }

  public override bool OnEnter()
  {
    if (!(this.Caster is CharacterUnit caster))
    {
      LogManager.LogError("角色飞行技能组件只支持角色使用");
      return false;
    }
    if ((Object) caster.beObject == (Object) null)
      return false;
    UltimateCharacterLocomotion characterLocomotion = caster.beObject.CharacterLocomotion;
    if ((Object) characterLocomotion == (Object) null)
      return false;
    Fly fly = characterLocomotion.GetAbility<Fly>() ?? (Fly) AbilityBuilder.AddAbility(characterLocomotion, typeof (Fly));
    if (this.MinPitchLimit != null)
      fly.MinPitchLimit = this.MinPitchLimit.GetValue();
    if (this.MaxPitchLimit != null)
      fly.MaxPitchLimit = this.MaxPitchLimit.GetValue();
    fly.StartAbility();
    return true;
  }

  public override bool OnExit() => true;
}
