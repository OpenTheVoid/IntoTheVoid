// Decompiled with JetBrains decompiler
// Type: CustomButtonUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class CustomButtonUI : SkillButtonUIBase
{
  public SkillConfig.CustomKeyboardType CustomKeyboardType;

  public void Awake()
  {
    this.InitComponent();
    this.UpdateBindBtn();
    this._touchBtn.cdSpriteBase.UISkillCompleteCoolDown();
    this.KeyMapSetActive(true);
  }

  protected override void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent("UpdateBindButton", new Action(this.UpdateBindBtn));
    Opsive.Shared.Events.EventHandler.RegisterEvent<SkillConfig.CustomKeyboardType, int, int>("CustomButtonUICd", new Action<SkillConfig.CustomKeyboardType, int, int>(this.CustomButtonUICd));
  }

  protected override void UnregisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("UpdateBindButton", new Action(this.UpdateBindBtn));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillConfig.CustomKeyboardType, int, int>("CustomButtonUICd", new Action<SkillConfig.CustomKeyboardType, int, int>(this.CustomButtonUICd));
  }

  protected override void InitSkillUI(SkillIndex index)
  {
  }

  private void UpdateBindBtn()
  {
    if (Singleton<GameSettingManager>.instance == null || (UnityEngine.Object) Singleton<GameSettingManager>.instance.keyboardData == (UnityEngine.Object) null)
    {
      LogManager.LogError("GameSettingManager未初始化成功");
    }
    else
    {
      GameSettingKeyboard.KeyboardSetData data;
      if (!Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(this.CustomKeyboardType, out data))
        return;
      this.SetBtnHint(ButtonMask.GetContent(SkillConfig.GetKeyboardMap(data.key1)));
    }
  }

  private void CustomButtonUICd(SkillConfig.CustomKeyboardType keyboardType, int curCd, int maxCd)
  {
    if (keyboardType != this.CustomKeyboardType || (UnityEngine.Object) this._touchBtn == (UnityEngine.Object) null || (UnityEngine.Object) this._touchBtn.cdSpriteBase == (UnityEngine.Object) null)
      return;
    if (curCd <= 0)
      this._touchBtn.cdSpriteBase.UISkillCompleteCoolDown();
    else
      this._touchBtn.cdSpriteBase.UISkillUpdateCoolDown(curCd, maxCd);
    if (!(bool) (UnityEngine.Object) this._spriteAnimator)
      return;
    this._spriteAnimator.SetAlpha(curCd > 0 ? this.disableAlpha : 1f);
  }
}
