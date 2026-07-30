// Decompiled with JetBrains decompiler
// Type: CommonSetGuideSkillButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class CommonSetGuideSkillButton : CommonComponentBase
{
  public SkillIndex[] SkillIndexes;
  public SkillIndex SkillIndex;
  public SharedPBool CanUse;

  public override void OnAwake(int uid) => this.CanUse?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonSetGuideSkillButton guideSkillButton = ReferencePool.Acquire<CommonSetGuideSkillButton>();
    SkillIndex[] skillIndexes = this.SkillIndexes;
    guideSkillButton.SkillIndexes = skillIndexes != null ? skillIndexes.Copy() : (SkillIndex[]) null;
    guideSkillButton.SkillIndex = this.SkillIndex;
    guideSkillButton.CanUse = this.CanUse?.Copy();
    return (IComponent) guideSkillButton;
  }

  public override void Clear()
  {
    SharedPBool canUse = this.CanUse;
    if (canUse == null)
      return;
    ((IReference) canUse).Release();
  }

  public override bool OnEnter()
  {
    if (this.Caster.IsNetworkedPlayer())
      return false;
    SharedPBool canUse = this.CanUse;
    bool shouldActive = canUse != null && canUse.Value;
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (this.SkillIndexes != null)
    {
      foreach (SkillIndex skillIndex in this.SkillIndexes)
      {
        Singleton<SkillUIManager>.GetInstance().SetBtnActiveByFlag(skillIndex, shouldActive, SkillUIManager.ActiveControlFlag.Config);
        if (!shouldActive)
          character.TryStopAbility(skillIndex, true);
      }
    }
    Singleton<SkillUIManager>.GetInstance().SetBtnActiveByFlag(this.SkillIndex, shouldActive, SkillUIManager.ActiveControlFlag.Config);
    if (!shouldActive)
      character.TryStopAbility(this.SkillIndex, true);
    return true;
  }

  public override bool OnExit() => true;
}
