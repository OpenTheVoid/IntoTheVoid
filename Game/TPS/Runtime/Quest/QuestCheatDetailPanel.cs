// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.QuestCheatDetailPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime.Quest;

public class QuestCheatDetailPanel : MonoBehaviour
{
  private Text m_IDText;
  private Text m_NameText;
  private Text m_ShowNameText;
  private Text m_DescribeText;
  private Text m_StartConditionText;
  private Text m_FinishConditionText;
  private Button m_FinishButton;
  private Button m_SkipButton;
  public Action SkipEvent;
  public Action FinishEvent;

  private void Awake()
  {
    this.m_IDText = this.transform.Find("InfoView/Viewport/Content/ID/Content").GetComponent<Text>();
    this.m_NameText = this.transform.Find("InfoView/Viewport/Content/Name/Content").GetComponent<Text>();
    this.m_ShowNameText = this.transform.Find("InfoView/Viewport/Content/ShowName/Content").GetComponent<Text>();
    this.m_DescribeText = this.transform.Find("InfoView/Viewport/Content/Describe/Content").GetComponent<Text>();
    this.m_StartConditionText = this.transform.Find("InfoView/Viewport/Content/StartCondition/Content").GetComponent<Text>();
    this.m_FinishConditionText = this.transform.Find("InfoView/Viewport/Content/FinishCondition/Content").GetComponent<Text>();
    this.m_SkipButton = this.transform.Find("ButtonGroup/SkipButton").GetComponent<Button>();
    this.m_FinishButton = this.transform.Find("ButtonGroup/FinishButton").GetComponent<Button>();
  }

  private void Start()
  {
    this.m_SkipButton.onClick.AddListener(new UnityAction(this.SkipButtonEvent));
    this.m_FinishButton.onClick.AddListener(new UnityAction(this.FinishButtonEvent));
  }

  public void InitQuestUI()
  {
    StepBaseShtInfo questInfo = QuestCheatDetailEX.QuestInfo;
    this.m_IDText.text = questInfo.ID.ToString();
    this.m_NameText.text = questInfo.Name;
    this.m_ShowNameText.text = questInfo.ShowName;
    this.m_DescribeText.text = questInfo.Describe;
    this.m_StartConditionText.text = questInfo.StartCondition.ToString();
    this.m_FinishConditionText.text = questInfo.FinishCondition.ToString();
    this.m_FinishButton.CustomActive(questInfo.showFinish);
  }

  public void InitStepUI()
  {
    StepBaseShtInfo stepInfo = QuestCheatDetailEX.StepInfo;
    this.m_IDText.text = stepInfo.ID.ToString();
    this.m_NameText.text = stepInfo.Name;
    this.m_ShowNameText.text = stepInfo.ShowName;
    this.m_DescribeText.text = stepInfo.Describe;
    this.m_StartConditionText.text = stepInfo.StartCondition.ToString();
    this.m_FinishConditionText.text = stepInfo.FinishCondition.ToString();
    this.m_FinishButton.CustomActive(stepInfo.showFinish);
  }

  private void SkipButtonEvent()
  {
    Action skipEvent = this.SkipEvent;
    if (skipEvent == null)
      return;
    skipEvent();
  }

  private void FinishButtonEvent()
  {
    Action finishEvent = this.FinishEvent;
    if (finishEvent == null)
      return;
    finishEvent();
  }
}
