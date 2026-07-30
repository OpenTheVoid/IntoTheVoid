// Decompiled with JetBrains decompiler
// Type: StopFlySkillComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.AddOns.Agility;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class StopFlySkillComponent : SkillComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) ReferencePool.Acquire<StopFlySkillComponent>();

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    if (!(this.m_SkillUnit.OriginalCreator is CharacterUnit originalCreator))
    {
      LogManager.LogError("停止角色飞行技能组件只支持角色使用");
      return false;
    }
    if ((Object) originalCreator.beObject == (Object) null || (Object) originalCreator.beObject.CharacterLocomotion == (Object) null)
      return false;
    Fly ability = originalCreator.beObject.CharacterLocomotion.GetAbility<Fly>();
    if (ability == null)
      return false;
    ability.StopAbility();
    return true;
  }

  public override bool OnExit() => true;
}
