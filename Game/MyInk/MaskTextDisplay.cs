// Decompiled with JetBrains decompiler
// Type: MyInk.MaskTextDisplay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Text.RegularExpressions;
using TPS.RunTime;
using TPS.RunTime.Skill;
using UnityEngine;



#nullable disable
namespace MyInk;

public class MaskTextDisplay : CommonTextDisplay
{
  private static readonly string shortcutKey = "<shortcutKey=(\\d+)>";
  private static readonly string keyCodePattern = "<keyCode=(\\d+)>";

  public override void Play(string text, Action onComplete)
  {
    string replacementChar;
    base.Play(Regex.Replace(Regex.Replace(text, MaskTextDisplay.shortcutKey, (MatchEvaluator) (match =>
    {
      SkillConfig.CustomKeyboardType customKeyboardType = (SkillConfig.CustomKeyboardType) int.Parse(match.Groups[1].Value);
      GlobalEvent.DispatchEvent("GuideMaskShortcutEnable", (object) customKeyboardType);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillConfig.CustomKeyboardType>("GuideMaskShortcutEnable", customKeyboardType);
      replacementChar = ButtonMask.GetContent(SkillConfig.GetKeyboardMap(this.GetSubKeyCode(customKeyboardType)));
      return replacementChar;
    })), MaskTextDisplay.keyCodePattern, (MatchEvaluator) (match =>
    {
      KeyCode keyCode = (KeyCode) int.Parse(match.Groups[1].Value);
      GlobalEvent.DispatchEvent("GuideMaskKeyCodeEnable", (object) keyCode);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<KeyCode>("GuideMaskKeyCodeEnable", keyCode);
      replacementChar = ButtonMask.GetContent(SkillConfig.GetKeyboardMap(keyCode));
      return replacementChar;
    })), onComplete);
  }

  private KeyCode GetSubKeyCode(SkillConfig.CustomKeyboardType customKeyboardType)
  {
    KeyCode keyCode = KeyCode.None;
    GameSettingKeyboard.KeyboardSetData data;
    return !Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(customKeyboardType, out data) ? keyCode : (data.key1 != KeyCode.None ? data.key1 : data.key2);
  }
}
