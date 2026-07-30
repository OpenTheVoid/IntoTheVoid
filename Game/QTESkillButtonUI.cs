// Decompiled with JetBrains decompiler
// Type: QTESkillButtonUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class QTESkillButtonUI : SkillButtonUIBase
{
  protected override void InitSkillUI(SkillIndex skillIndex)
  {
    this._skillOwner = (BeUnit) Singleton<TeamManager>.GetInstance().GetChangeCharacterBySkillIndex(skillIndex);
  }

  protected override void SetUIButtonActive(BeUnit beUnit, int skillID, bool active)
  {
    if (!this.CheckButtonAndSkillID(skillID) || !this.CheckButtonAndBeUnit(beUnit) || active && this._skillOwner.IsDead)
      return;
    active = this.ActiveButton(active);
    if (!active)
      return;
    this.RefreshBtnUI();
  }
}
