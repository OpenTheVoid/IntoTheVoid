// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillTipsManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.GameCheat.Runtime;
using TPS.Lua;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Skill;

public class SkillTipsManager : Singleton<SkillTipsManager>
{
  private readonly string _moveTipsPath = "UI/Prefab/Skill/Tips/BaseControlTips";
  private CommonEntityData _entityData;
  private int pcMoveFlag;

  public override void Init()
  {
    base.Init();
    Opsive.Shared.Events.EventHandler.RegisterEvent<SkillIndex>("UICloseButtonMask", new Action<SkillIndex>(this.InputComplete));
  }

  public override void UnInit()
  {
    base.UnInit();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillIndex>("UICloseButtonMask", new Action<SkillIndex>(this.InputComplete));
  }

  public void ShowCommonTips(int languageID, SkillIndex index)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<string, SkillIndex>("UIShowButtonMask", GameEntry.Lua.GetTipsFinalDes(LanguageManager.GetText(languageID)), index);
  }

  public void ShowMoveTips(int language1, int language2)
  {
    this.pcMoveFlag = 0;
    string des = this.GetMoveTextStr(language1);
    string des2 = GameEntry.Lua.GetTipsFinalDes(LanguageManager.GetText(language2));
    if (LuaCSharpBridgeUtil.LuaGetPlatformIsPC())
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<string, SkillIndex>("UIShowButtonMask", $"{des}\n{des2}", SkillIndex.Skill_LookTrackpad);
    }
    else
    {
      CheatCommands.CommandSetQuest(true);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("QuestEntityShowOrHide", false);
      this._entityData = EntityExtension.ShowCommonEntity(this._moveTipsPath, (TPSFramework.CreateBeObjectSuccessCallback) (beObject =>
      {
        Singleton<SkillUIManager>.instance.SetSkillScreenActive(true);
        beObject.transform.SetParent(Singleton<SkillUIManager>.instance.skillUI.TouchPanel);
        beObject.transform.localPosition = Vector3.zero;
        beObject.transform.localScale = Vector3.one;
        beObject.GetComponent<RectTransform>().offsetMin = Vector2.zero;
        beObject.GetComponent<RectTransform>().offsetMax = Vector2.zero;
        beObject.gameObject.SafeAddComponent<MobileMoveTips>().Init(des, des2);
      }));
    }
  }

  private void InputComplete(SkillIndex index)
  {
    if (index != SkillIndex.Skill_Fixed_joy && index != SkillIndex.Skill_LookTrackpad)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillIndex>("InputSkillFinish", index);
    }
    else
    {
      bool flag = false;
      if (index == SkillIndex.Skill_Fixed_joy)
        this.pcMoveFlag |= 1;
      else
        this.pcMoveFlag |= 2;
      if ((this.pcMoveFlag & 1) != 0 && (this.pcMoveFlag & 2) != 0)
        flag = true;
      if (LuaCSharpBridgeUtil.LuaGetPlatformIsPC())
      {
        if (!flag)
          return;
        Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillIndex>("InputSkillFinish", index);
      }
      else
      {
        if (this._entityData == null || (UnityEngine.Object) this._entityData.BeObject == (UnityEngine.Object) null)
          return;
        this._entityData.BeObject.GetComponent<MobileMoveTips>().InputComplete(index);
        if (!flag)
          return;
        CheatCommands.CommandSetQuest(false);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("QuestEntityShowOrHide", true);
        if (this._entityData == null)
          return;
        EntityExtension.HideEntityWithLoading(this._entityData.Id);
        this._entityData = (CommonEntityData) null;
      }
    }
  }

  public static GuideTipsType GetTipsTypeBySkill(SkillIndex SkillIndex)
  {
    bool platformIsPc = LuaCSharpBridgeUtil.LuaGetPlatformIsPC();
    switch (SkillIndex)
    {
      case SkillIndex.Skill_Use:
        return GuideTipsType.Hover;
      case SkillIndex.Move_Joystick:
      case SkillIndex.Skill_LookTrackpad:
        return !platformIsPc ? GuideTipsType.BaseControl : GuideTipsType.Hover;
      default:
        if (platformIsPc)
        {
          foreach (KeywordBtnType pcHide in Singleton<GameSettingManager>.instance.keywordDataAsset.pcHideList)
          {
            SkillIndex skillIndex = SingleKeywordData.UIType2SkillIndex(pcHide);
            if (skillIndex == SkillIndex.Skill_Fixed_Fire)
              skillIndex = SkillIndex.Skill_N;
            if (SkillIndex == skillIndex)
              return GuideTipsType.Hover;
          }
        }
        return GuideTipsType.Button;
    }
  }

  private string GetMoveTextStr(int languageResID)
  {
    string text = LanguageManager.GetText(languageResID);
    if (!text.Contains("Platform:"))
      return text;
    string[] strArray1 = text.Trim('{', '}').Replace("Platform:", "").Split('|', StringSplitOptions.None);
    string moveTextStr = strArray1[0];
    string format = strArray1[1];
    if (!LuaCSharpBridgeUtil.LuaGetPlatformIsPC())
      return moveTextStr;
    (KeyCode, KeyCode, KeyCode, KeyCode) moveKeyCode = SkillConfig.GetMoveKeyCode();
    SkillConfig.BtnHintData keyboardMap1 = SkillConfig.GetKeyboardMap(moveKeyCode.Item1);
    SkillConfig.BtnHintData keyboardMap2 = SkillConfig.GetKeyboardMap(moveKeyCode.Item2);
    SkillConfig.BtnHintData keyboardMap3 = SkillConfig.GetKeyboardMap(moveKeyCode.Item3);
    SkillConfig.BtnHintData keyboardMap4 = SkillConfig.GetKeyboardMap(moveKeyCode.Item4);
    string[] strArray2 = new string[4]
    {
      ButtonMask.GetContent(keyboardMap1),
      ButtonMask.GetContent(keyboardMap2),
      ButtonMask.GetContent(keyboardMap3),
      ButtonMask.GetContent(keyboardMap4)
    };
    return string.Format(format, (object[]) strArray2);
  }
}
