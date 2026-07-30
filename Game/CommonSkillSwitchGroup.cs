// Decompiled with JetBrains decompiler
// Type: CommonSkillSwitchGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class CommonSkillSwitchGroup : CommonComponentBase
{
  public SkillIndex SkillIndex = SkillIndex.Skill_A1;
  public SharedPInt Index;
  public SharedPInt SkillID;
  public SharedPFloat ResetTime;
  public SharedPBool ShowUI;
  public SharedPBool Stop;

  public override void EditorInit() => this.ShowUI = SharedPBool.Acquire();

  public override void OnAwake(int uid)
  {
    this.Index?.SafeSetReferenceID(uid);
    this.ResetTime?.SafeSetReferenceID(uid);
    this.ShowUI?.SafeSetReferenceID(uid);
    this.SkillID?.SafeSetReferenceID(uid);
    this.Stop?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSkillSwitchGroup skillSwitchGroup = ReferencePool.Acquire<CommonSkillSwitchGroup>();
    skillSwitchGroup.Index = this.Index?.Copy();
    skillSwitchGroup.ResetTime = this.ResetTime?.Copy();
    skillSwitchGroup.ShowUI = this.ShowUI?.Copy();
    skillSwitchGroup.SkillIndex = this.SkillIndex;
    skillSwitchGroup.SkillID = this.SkillID?.Copy();
    skillSwitchGroup.Stop = this.Stop?.Copy();
    return (IComponent) skillSwitchGroup;
  }

  public override void Clear()
  {
    SharedPInt index = this.Index;
    if (index != null)
      ((IReference) index).Release();
    SharedPFloat resetTime = this.ResetTime;
    if (resetTime != null)
      ((IReference) resetTime).Release();
    SharedPBool showUi = this.ShowUI;
    if (showUi != null)
      ((IReference) showUi).Release();
    SharedPInt skillId = this.SkillID;
    if (skillId != null)
      ((IReference) skillId).Release();
    SharedPBool stop = this.Stop;
    if (stop == null)
      return;
    ((IReference) stop).Release();
  }

  public override bool OnEnter()
  {
    SharedPBool showUi = this.ShowUI;
    bool showUI = showUi == null || showUi.Value;
    SharedPInt skillId = this.SkillID;
    int newSkillID = skillId != null ? skillId.Value : 0;
    CharacterUnit caster = this.Caster as CharacterUnit;
    SharedPBool stop = this.Stop;
    bool stopCurAbility = stop != null && stop.Value;
    if (newSkillID > 0)
    {
      Singleton<SkillManager>.GetInstance().ReplaceSkillByID(caster, this.SkillIndex, newSkillID, showUI, this.ResetTime?.Value, stopCurAbility);
      return true;
    }
    if (this.Index == null)
      Singleton<SkillManager>.GetInstance().NextSkillGroupID(caster, this.SkillIndex, showUI, this.ResetTime?.Value, stopCurAbility);
    else
      Singleton<SkillManager>.GetInstance().ReplaceSkillGroupByIndex(caster, this.SkillIndex, this.Index.Value, showUI, this.ResetTime?.Value, stopCurAbility);
    return true;
  }

  public override bool OnExit() => true;
}
