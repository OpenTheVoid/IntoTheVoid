// Decompiled with JetBrains decompiler
// Type: CommonUnitActionSkill
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class CommonUnitActionSkill : CommonComponentBase
{
  public SharedPBeUnit TargetBeUnit;
  public SharedPBeUnitList TargetBeUnitList;
  public SharedPInt Index;
  public SharedPBool StopPlayingSkill;

  public override void EditorInit()
  {
    this.TargetBeUnit = SharedPBeUnit.Acquire();
    this.Index = SharedPInt.Acquire();
    this.TargetBeUnitList = SharedPBeUnitList.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.TargetBeUnit?.SafeSetReferenceID(uid);
    this.Index?.SafeSetReferenceID(uid);
    this.TargetBeUnitList?.SafeSetReferenceID(uid);
    this.StopPlayingSkill?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonUnitActionSkill commonUnitActionSkill = ReferencePool.Acquire<CommonUnitActionSkill>();
    commonUnitActionSkill.TargetBeUnit = this.TargetBeUnit?.Copy();
    commonUnitActionSkill.Index = this.Index?.Copy();
    commonUnitActionSkill.TargetBeUnitList = this.TargetBeUnitList?.Copy();
    commonUnitActionSkill.StopPlayingSkill = this.StopPlayingSkill?.Copy();
    return (IComponent) commonUnitActionSkill;
  }

  public override void Clear()
  {
    SharedPBeUnit targetBeUnit = this.TargetBeUnit;
    if (targetBeUnit != null)
      ((IReference) targetBeUnit).Release();
    SharedPInt index = this.Index;
    if (index != null)
      ((IReference) index).Release();
    SharedPBeUnitList targetBeUnitList = this.TargetBeUnitList;
    if (targetBeUnitList != null)
      ((IReference) targetBeUnitList).Release();
    SharedPBool stopPlayingSkill = this.StopPlayingSkill;
    if (stopPlayingSkill == null)
      return;
    ((IReference) stopPlayingSkill).Release();
  }

  public override bool OnEnter()
  {
    BeUnit owner = this.Owner;
    SharedPBool stopPlayingSkill = this.StopPlayingSkill;
    bool stop = stopPlayingSkill != null && stopPlayingSkill.Value;
    if (this.TargetBeUnit != null && this.TargetBeUnit.Value != null && this.TargetBeUnit.Value is AlliedUnit interactiveUnit1)
    {
      SharedPInt index = this.Index;
      int skillIndex = index != null ? index.Value : 0;
      this.ActionSkill(interactiveUnit1, skillIndex, stop);
    }
    if (this.TargetBeUnitList != null && this.TargetBeUnitList.Value != null)
    {
      foreach (BeUnit beUnit in this.TargetBeUnitList.Value)
      {
        if (beUnit is AlliedUnit interactiveUnit2)
        {
          SharedPInt index = this.Index;
          int skillIndex = index != null ? index.Value : 0;
          this.ActionSkill(interactiveUnit2, skillIndex, stop);
        }
      }
    }
    return true;
  }

  public override bool OnExit() => true;

  public void ActionSkill(AlliedUnit interactiveUnit, int skillIndex, bool stop = false)
  {
    if (interactiveUnit.IsDead || interactiveUnit.isDestroyed)
      return;
    int[] skills = interactiveUnit.GetSKills();
    if (skills == null)
      return;
    if (skillIndex >= skills.Length)
    {
      LogManager.LogError($"[ActionSkill] {this.OwnerExcelID} Error : @SkillIndex{skillIndex} 超出配置技能数量 {skills.Length}");
    }
    else
    {
      int id = skills[skillIndex];
      Dictionary<int, SkillUnitBase> outSkillUnitDic;
      if (stop && Singleton<SkillManager>.GetInstance().TryGetAllSkill((BeUnit) interactiveUnit, out outSkillUnitDic))
      {
        foreach (KeyValuePair<int, SkillUnitBase> keyValuePair in outSkillUnitDic)
        {
          SkillUnitBase skillUnitBase = keyValuePair.Value;
          if (skillUnitBase != null && skillUnitBase.SkillRunning)
            skillUnitBase.StopSkill();
        }
      }
      SkillUnitBase outSkillUnit;
      Singleton<SkillManager>.GetInstance().TryGetSkill(id, (BeUnit) interactiveUnit, out outSkillUnit);
      interactiveUnit.SetStateMachine("STATE_AIM8DIR");
      outSkillUnit.StartSkill();
    }
  }
}
