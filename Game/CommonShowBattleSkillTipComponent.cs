// Decompiled with JetBrains decompiler
// Type: CommonShowBattleSkillTipComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Quest;

#nullable disable
public class CommonShowBattleSkillTipComponent : CommonComponentBase
{
  public SharedPInt SkillType;
  public SharedPInt LanguageResID;

  public override void OnAwake(int uid)
  {
    this.SkillType?.SafeSetReferenceID(uid);
    this.LanguageResID?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonShowBattleSkillTipComponent skillTipComponent = ReferencePool.Acquire<CommonShowBattleSkillTipComponent>();
    skillTipComponent.SkillType = this.SkillType?.Copy();
    skillTipComponent.LanguageResID = this.LanguageResID?.Copy();
    return (IComponent) skillTipComponent;
  }

  public override void Clear()
  {
    SharedPInt skillType = this.SkillType;
    if (skillType != null)
      ((IReference) skillType).Release();
    SharedPInt languageResId = this.LanguageResID;
    if (languageResId == null)
      return;
    ((IReference) languageResId).Release();
  }

  public override bool OnEnter()
  {
    if (this.SkillType == null || this.LanguageResID == null)
      return false;
    QuestEvent.ShowBattleSkillTip(new ValuePars(this.SkillType.GetValue(), this.LanguageResID.GetValue()));
    return true;
  }

  public override bool OnExit() => true;
}
