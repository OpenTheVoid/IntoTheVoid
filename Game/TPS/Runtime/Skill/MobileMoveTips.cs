// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.MobileMoveTips
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Skill;

public class MobileMoveTips : MonoBehaviour
{
  private GameObject m_MoveGuideTip;
  private TextMeshProUGUI _moveText;
  private GameObject m_ViewGuideTip;
  private TextMeshProUGUI _viewText;

  private void Awake()
  {
    this.m_MoveGuideTip = this.transform.Find("MoveGuideTip").gameObject;
    this._moveText = this.m_MoveGuideTip.transform.Find("Text_Tmp").GetComponent<TextMeshProUGUI>();
    this.m_ViewGuideTip = this.transform.Find("ViewGuideTip").gameObject;
    this._viewText = this.m_ViewGuideTip.transform.Find("Text_Tmp").GetComponent<TextMeshProUGUI>();
  }

  public void Init(string language1, string language2)
  {
    Singleton<SkillUIManager>.GetInstance().SetBtnActiveByFlag(SkillIndex.Move_Joystick, false, SkillUIManager.ActiveControlFlag.Config);
    this.m_MoveGuideTip.UICustomActiveWithCache(true);
    this.m_ViewGuideTip.UICustomActiveWithCache(true);
    this._moveText.text = language1;
    this._viewText.text = language2;
  }

  public void InputComplete(SkillIndex index)
  {
    switch (index)
    {
      case SkillIndex.Skill_Fixed_joy:
        this.m_MoveGuideTip.UICustomActiveWithCache(false);
        break;
      case SkillIndex.Skill_LookTrackpad:
        this.m_ViewGuideTip.UICustomActiveWithCache(false);
        break;
    }
    Singleton<SkillUIManager>.GetInstance().SetBtnActiveByFlag(SkillIndex.Move_Joystick, true, SkillUIManager.ActiveControlFlag.Config);
  }
}
