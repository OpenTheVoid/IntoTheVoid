// Decompiled with JetBrains decompiler
// Type: CommonInteractActionSkill
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class CommonInteractActionSkill : CommonComponentBase
{
  public SharedPBeUnit TargetBeUnit;
  public SharedPInt Index;
  public SharedPBool CancelBattle;

  public override void EditorInit()
  {
    this.TargetBeUnit = SharedPBeUnit.Acquire();
    this.Index = SharedPInt.Acquire();
    this.CancelBattle = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.TargetBeUnit?.SafeSetReferenceID(uid);
    this.Index?.SafeSetReferenceID(uid);
    this.CancelBattle?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonInteractActionSkill interactActionSkill = ReferencePool.Acquire<CommonInteractActionSkill>();
    interactActionSkill.TargetBeUnit = this.TargetBeUnit?.Copy();
    interactActionSkill.Index = this.Index?.Copy();
    interactActionSkill.CancelBattle = this.CancelBattle?.Copy();
    return (IComponent) interactActionSkill;
  }

  public override void Clear()
  {
    SharedPBeUnit targetBeUnit = this.TargetBeUnit;
    if (targetBeUnit != null)
      ((IReference) targetBeUnit).Release();
    SharedPInt index = this.Index;
    if (index != null)
      ((IReference) index).Release();
    SharedPBool cancelBattle = this.CancelBattle;
    if (cancelBattle == null)
      return;
    ((IReference) cancelBattle).Release();
  }

  public override bool OnEnter()
  {
    BeUnit owner = this.Owner;
    if ((this.TargetBeUnit == null || this.TargetBeUnit.Value == null ? this.Caster : this.TargetBeUnit.Value) is InteractiveUnit interactiveUnit)
    {
      SharedPInt index = this.Index;
      int skillIndex = index != null ? index.Value : 0;
      this.ActionSkill(interactiveUnit, skillIndex);
    }
    return true;
  }

  public override bool OnExit() => true;

  public void ActionSkill(InteractiveUnit interactiveUnit, int skillIndex)
  {
    if (interactiveUnit.IsDead || interactiveUnit.isDestroyed)
    {
      LogManager.LogError("[ActionSkill] Error 怪物已死亡!");
    }
    else
    {
      int[] skills = interactiveUnit.GetSKills();
      if (skills == null)
        return;
      if (skillIndex >= skills.Length)
      {
        LogManager.LogError($"[ActionSkill] Error : @SkillIndex{skillIndex} 超出配置技能数量 {skills.Length}");
      }
      else
      {
        int id = skills[skillIndex];
        SkillUnitBase outSkillUnit;
        Singleton<SkillManager>.GetInstance().TryGetSkill(id, (BeUnit) interactiveUnit, out outSkillUnit);
        if (this.CancelBattle == null || !this.CancelBattle.Value)
          interactiveUnit.SetStateMachine("STATE_AIM8DIR");
        outSkillUnit.StartSkill();
      }
    }
  }
}
