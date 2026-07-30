// Decompiled with JetBrains decompiler
// Type: CommonCharacterStartSkillComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.UltimateCharacterController.Character.Abilities;
using System;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class CommonCharacterStartSkillComponent : CommonComponentBase
{
  public SharedPBeUnit TargetBeUnit;
  public SkillIndex SkillIndex;
  public SharedPBool ForceStart;
  public SharedPBool IgnoreInput;
  public SharedPInt LongPressTime;

  public override void OnAwake(int uid)
  {
    this.TargetBeUnit?.SafeSetReferenceID(uid);
    this.ForceStart?.SafeSetReferenceID(uid);
    this.IgnoreInput?.SafeSetReferenceID(uid);
    this.LongPressTime?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCharacterStartSkillComponent startSkillComponent = ReferencePool.Acquire<CommonCharacterStartSkillComponent>();
    startSkillComponent.SkillIndex = this.SkillIndex;
    startSkillComponent.TargetBeUnit = this.TargetBeUnit?.Copy();
    startSkillComponent.ForceStart = this.ForceStart?.Copy();
    startSkillComponent.IgnoreInput = this.IgnoreInput?.Copy();
    startSkillComponent.LongPressTime = this.LongPressTime?.Copy();
    return (IComponent) startSkillComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit targetBeUnit = this.TargetBeUnit;
    if (targetBeUnit != null)
      ((IReference) targetBeUnit).Release();
    SharedPBool forceStart = this.ForceStart;
    if (forceStart != null)
      ((IReference) forceStart).Release();
    SharedPBool ignoreInput = this.IgnoreInput;
    if (ignoreInput != null)
      ((IReference) ignoreInput).Release();
    SharedPInt longPressTime = this.LongPressTime;
    if (longPressTime == null)
      return;
    ((IReference) longPressTime).Release();
  }

  public override bool OnEnter()
  {
    CharacterUnit characterUnit = (CharacterUnit) null;
    if (this.TargetBeUnit != null)
      characterUnit = this.TargetBeUnit.Value as CharacterUnit;
    if (characterUnit == null)
    {
      if (!(this.Caster is CharacterUnit caster))
      {
        LogManager.UnitLogError(this.Self, "[释放角色技能] Caster不是角色");
        return false;
      }
      characterUnit = caster;
    }
    SkillAbility ability = characterUnit.GetSkillAbility(this.SkillIndex);
    if (ability == null)
      return false;
    SharedPBool ignoreInput1 = this.IgnoreInput;
    bool ignoreInput = (ignoreInput1 != null ? (ignoreInput1.Value ? 1 : 0) : 0) != 0;
    SharedPBool forceStart = this.ForceStart;
    if ((forceStart != null ? (forceStart.Value ? 1 : 0) : 0) != 0)
    {
      if (ignoreInput)
        ability.AddFlag(SkillFlag.IgnoreInput);
      ability.AddFlag(SkillFlag.IgnoreBlockSkill);
      characterUnit.TryStartSkillAbility(ability);
      ability.RemoveFlag(SkillFlag.IgnoreBlockSkill);
    }
    else
    {
      if (ignoreInput)
        ability.AddFlag(SkillFlag.IgnoreInput);
      characterUnit.TryStartSkillAbility(ability);
    }
    SharedPInt longPressTime = this.LongPressTime;
    int delay = longPressTime != null ? longPressTime.Value : 0;
    if (delay >= 0)
      Timing.CallDelayed((float) delay, (Action) (() =>
      {
        if (!ignoreInput)
          return;
        ability.RemoveFlag(SkillFlag.IgnoreInput);
      }));
    return true;
  }

  public override bool OnExit() => true;
}
