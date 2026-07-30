// Decompiled with JetBrains decompiler
// Type: NormalSkillButtonUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;

#nullable disable
public class NormalSkillButtonUI : SkillButtonUIBase
{
  protected override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit, int, int>("UISkillStartCoolDown", new Action<BeUnit, int, int>(this.OnUISkillStartCoolDown));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit, int, int, int>("UISkillUpdateCoolDown", new Action<BeUnit, int, int, int>(this.OnUISkillUpdateCoolDown));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit, int>("UISkillCompleteCoolDown", new Action<BeUnit, int>(this.OnUISkillCompleteCoolDown));
  }

  protected override void UnregisterEvent()
  {
    base.UnregisterEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit, int, int>("UISkillStartCoolDown", new Action<BeUnit, int, int>(this.OnUISkillStartCoolDown));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit, int, int, int>("UISkillUpdateCoolDown", new Action<BeUnit, int, int, int>(this.OnUISkillUpdateCoolDown));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit, int>("UISkillCompleteCoolDown", new Action<BeUnit, int>(this.OnUISkillCompleteCoolDown));
  }

  protected override void InitSkillUI(SkillIndex skillIndex)
  {
    this._skillOwner = this._beUnit;
    this._touchBtn.cdSpriteBase.UISkillCompleteCoolDown();
  }

  private void OnUISkillStartCoolDown(BeUnit beUnit, int skillID, int maxCd)
  {
    if (!this.CheckButtonAndSkillID(skillID) || !this.CheckButtonAndBeUnit(beUnit) || (UnityEngine.Object) this._touchBtn == (UnityEngine.Object) null || (UnityEngine.Object) this._touchBtn.cdSpriteBase == (UnityEngine.Object) null)
      return;
    this._touchBtn.cdSpriteBase.UISkillStartCoolDown(maxCd);
  }

  private void OnUISkillUpdateCoolDown(BeUnit beUnit, int skillID, int curCd, int maxCd)
  {
    if (!this.CheckButtonAndSkillID(skillID) || !this.CheckButtonAndBeUnit(beUnit) || (UnityEngine.Object) this._touchBtn == (UnityEngine.Object) null || (UnityEngine.Object) this._touchBtn.cdSpriteBase == (UnityEngine.Object) null)
      return;
    this._touchBtn.cdSpriteBase.UISkillUpdateCoolDown(curCd, maxCd);
  }

  private void OnUISkillCompleteCoolDown(BeUnit beUnit, int skillID)
  {
    if (!this.CheckButtonAndSkillID(skillID) || !this.CheckButtonAndBeUnit(beUnit))
      return;
    this._touchBtn.cdSpriteBase.UISkillCompleteCoolDown();
  }
}
