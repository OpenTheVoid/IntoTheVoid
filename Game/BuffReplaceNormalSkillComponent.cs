// Decompiled with JetBrains decompiler
// Type: BuffReplaceNormalSkillComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class BuffReplaceNormalSkillComponent : BuffComponentBase
{
  public SharedPBeUnit target;
  public SkillIndex SkillIndex;
  public SharedPInt ReplaceSkillIndex;
  public SharedPBool Restore;
  public SharedPFloat showTime;
  private CharacterUnit characterUnit;
  private int oldSkillID;
  private bool changedSkill;

  public override void EditorInit()
  {
    this.ReplaceSkillIndex = SharedPInt.Acquire();
    this.Restore = SharedPBool.Acquire();
    this.showTime = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.target?.SafeSetReferenceID(uid);
    this.ReplaceSkillIndex?.SafeSetReferenceID(uid);
    this.Restore?.SafeSetReferenceID(uid);
    this.showTime?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffReplaceNormalSkillComponent normalSkillComponent = ReferencePool.Acquire<BuffReplaceNormalSkillComponent>();
    normalSkillComponent.target = this.target?.Copy();
    normalSkillComponent.SkillIndex = this.SkillIndex;
    normalSkillComponent.ReplaceSkillIndex = this.ReplaceSkillIndex?.Copy();
    normalSkillComponent.Restore = this.Restore?.Copy();
    normalSkillComponent.showTime = this.showTime?.Copy();
    return (IComponent) normalSkillComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.target;
    if (target != null)
      ((IReference) target).Release();
    SharedPInt replaceSkillIndex = this.ReplaceSkillIndex;
    if (replaceSkillIndex != null)
      ((IReference) replaceSkillIndex).Release();
    SharedPBool restore = this.Restore;
    if (restore != null)
      ((IReference) restore).Release();
    SharedPFloat showTime = this.showTime;
    if (showTime == null)
      return;
    ((IReference) showTime).Release();
  }

  public override bool OnEnter()
  {
    this.characterUnit = (this.target == null ? this.m_BuffTarget : this.target.Value) as CharacterUnit;
    if (this.characterUnit == null)
    {
      LogManager.BCLogError((BuffComponentBase) this, "[BuffReplaceSkillComponent] 组件只支持角色");
      return false;
    }
    CharacterUnit characterUnit = this.characterUnit;
    SharedPInt replaceSkillIndex = this.ReplaceSkillIndex;
    int index = replaceSkillIndex != null ? replaceSkillIndex.Value : 0;
    int skillIndex = (int) this.SkillIndex;
    ref int local = ref this.oldSkillID;
    this.changedSkill = this.ReplaceCharaSkill(characterUnit, index, (SkillIndex) skillIndex, ref local);
    return true;
  }

  private bool ReplaceCharaSkill(
    CharacterUnit chara,
    int index,
    SkillIndex skillIndex,
    ref int oldSkillID)
  {
    if (chara.Invalid())
      return false;
    int[] skillNlist = chara.weaponSht.SkillNList;
    if (index < 0 || index >= skillNlist.Length)
    {
      LogManager.BCLogError($"[技能替换出错] index out of skillGroup.Length index={index} {chara.ExcelID}");
      return false;
    }
    oldSkillID = Singleton<SkillManager>.instance.GetSkillIDIndexByIndex(skillIndex);
    int skillID = skillNlist[index];
    if (oldSkillID == skillID)
    {
      LogManager.LogError($"@策划=》不能替换同一个技能 skillID={skillID}");
      return false;
    }
    Singleton<SkillManager>.GetInstance().ReplaceCharacterSkill(skillIndex, skillID, chara);
    return true;
  }

  public override bool OnExit()
  {
    this.ReserveSkill();
    return true;
  }

  private void ReserveSkill()
  {
    SharedPBool restore = this.Restore;
    if ((restore != null ? (restore.Value ? 1 : 0) : 0) == 0 || !this.changedSkill)
      return;
    Singleton<SkillManager>.GetInstance().ReplaceCharacterSkill(this.SkillIndex, this.oldSkillID, this.characterUnit);
  }
}
