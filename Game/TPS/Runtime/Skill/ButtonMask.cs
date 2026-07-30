// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.ButtonMask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Skill;

public class ButtonMask : MonoBehaviour
{
  private RectTransform btnRectTransform;
  private GameObject mask;
  private CommonEntityData _entityData;
  private BaseTips _guideTips;
  public SkillIndex SkillIndex;
  private bool registerInputSkill;

  private void Start()
  {
    this.mask = this.transform.Find("GuidanceMask")?.gameObject;
    this.btnRectTransform = this.GetComponent<RectTransform>();
    this.RegisterEvent();
  }

  private void OnDestroy() => this.UnRegisterEvent();

  private void OnDisable() => this.CloseMask();

  private void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<string, SkillIndex>("UIShowButtonMask", new Action<string, SkillIndex>(this.SetMask));
  }

  private void UnRegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<string, SkillIndex>("UIShowButtonMask", new Action<string, SkillIndex>(this.SetMask));
  }

  private void SetMask(string des, SkillIndex index)
  {
    if (this.SkillIndex != index)
      return;
    this.ShowMask(des);
  }

  private void ShowMask(string des)
  {
    if (this._entityData != null)
      return;
    int tipsTypeBySkill = (int) SkillTipsManager.GetTipsTypeBySkill(this.SkillIndex);
    EnterTipsData tipsData = new EnterTipsData()
    {
      content = des,
      btnRectTransform = this.btnRectTransform,
      skillIndex = this.SkillIndex,
      action = new Action(this.CloseMask)
    };
    this._entityData = EntityExtension.ShowCommonEntity(tipsTypeBySkill == 0 ? "UI/Prefab/Skill/Tips/CommonGuideTips" : "UI/Prefab/Skill/Tips/HoverSpecialGuideTips", (TPSFramework.CreateBeObjectSuccessCallback) (beObject =>
    {
      beObject.transform.SetParent(Singleton<SkillUIManager>.instance.skillUI.TouchPanel);
      if (this.SkillIndex != SkillIndex.Skill_Use)
      {
        Vector3 zero = Vector3.zero;
      }
      else
      {
        Vector3 vector3 = new Vector3(0.0f, 30f, 0.0f);
      }
      beObject.transform.localScale = Vector3.one;
      this._guideTips = beObject.GetComponent<BaseTips>();
      this._guideTips.Enter(tipsData);
    }));
    this.mask.CustomActive(true);
    this.RegisterInputSkill();
  }

  private void InputComplete(SkillIndex skillIndex)
  {
    if ((UnityEngine.Object) this._guideTips == (UnityEngine.Object) null || !this.GetSkillValid(skillIndex))
      return;
    this._guideTips.InputComplete();
    this.UnRegisterInputSkill();
  }

  private void RegisterInputSkill()
  {
    if (this.registerInputSkill)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<SkillIndex>("InputSkillFinish", new Action<SkillIndex>(this.InputComplete));
    this.registerInputSkill = true;
  }

  private void UnRegisterInputSkill()
  {
    if (!this.registerInputSkill)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillIndex>("InputSkillFinish", new Action<SkillIndex>(this.InputComplete));
    this.registerInputSkill = false;
  }

  private void CloseMask()
  {
    this.mask.CustomActive(false);
    this.UnRegisterInputSkill();
    if ((UnityEngine.Object) this._guideTips != (UnityEngine.Object) null)
    {
      this._guideTips.Exit();
      this._guideTips = (BaseTips) null;
    }
    if (this._entityData == null)
      return;
    EntityExtension.HideEntityWithLoading(this._entityData.Id);
    this._entityData = (CommonEntityData) null;
  }

  private bool GetSkillValid(SkillIndex index)
  {
    if (index == SkillIndex.Skill_R1 || index == SkillIndex.Skill_R2 || index == SkillIndex.Skill_R)
    {
      switch (this.SkillIndex)
      {
        case SkillIndex.Skill_R:
        case SkillIndex.Skill_R1:
        case SkillIndex.Skill_R2:
          return true;
      }
    }
    return index == this.SkillIndex;
  }

  public static string GetContent(SkillConfig.BtnHintData data)
  {
    string content = string.Empty;
    if (!string.IsNullOrEmpty(data.text))
      content = data.text;
    else if (!string.IsNullOrEmpty(data.iconSpriteIdx))
      content = data.iconSpriteIdx;
    return content;
  }

  public static string GetTextStr(int languageID, params string[] strs)
  {
    return LanguageManager.GetText(languageID, strs);
  }
}
