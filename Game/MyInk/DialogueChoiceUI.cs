// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueChoiceUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TMPro;
using TPS.RunTime;
using TPS.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.UI;



#nullable disable
namespace MyInk;

public class DialogueChoiceUI : DialogueBaseUI
{
  [Header("Choice UI")]
  [SerializeField]
  public GameObject[] choices;
  [NonSerialized]
  public TMP_Text[] choicesText;
  [NonSerialized]
  public Image[] choicesIcon;
  [SerializeField]
  protected PlayableDirector playableDirector;
  [SerializeField]
  protected Button SummaryShowButton;
  [SerializeField]
  private Button SummaryHideButton;
  [SerializeField]
  private Button SummaryHide2Button;
  [SerializeField]
  protected Transform SummaryPanel;
  [SerializeField]
  private TextMeshProUGUI SummaryText;
  private const int SummaryDefaultLangID = 43960004;
  private string commonChoiceIconPath = "UI/WindowsResource/InkDialogUI/OutDialogUI/UIChoiceIcon";

  public override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent<List<MyDialogueChoice>>((object) this._dialogueBase, "DisPlayChoice", new Action<List<MyDialogueChoice>>(this.DisPlayChoice));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("Mask_ChangeGuideHeadIcon", new Action<int>(this.SetIcon));
  }

  public override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<List<MyDialogueChoice>>((object) this._dialogueBase, "DisPlayChoice", new Action<List<MyDialogueChoice>>(this.DisPlayChoice));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("Mask_ChangeGuideHeadIcon", new Action<int>(this.SetIcon));
  }

  protected override void FindComponent()
  {
    base.FindComponent();
    this.choicesText = new TMP_Text[this.choices.Length];
    this.choicesIcon = new Image[this.choices.Length];
    for (int index = 0; index < this.choices.Length; ++index)
    {
      this.choicesText[index] = this.choices[index].transform.Find("Text").GetComponent<TMP_Text>();
      this.choicesIcon[index] = this.choices[index].transform.Find("Image").GetComponent<Image>();
    }
  }

  protected override void AddEvent()
  {
    base.AddEvent();
    for (int index = 0; index < this.choices.Length; ++index)
    {
      int i1 = index;
      this.choices[index].GetComponent<Button>().onClick.AddListener((UnityAction) (() => this._dialogueBase.MakeChoice(i1)));
    }
    if ((bool) (UnityEngine.Object) this.SummaryShowButton)
      this.SummaryShowButton.onClick.AddListener(new UnityAction(this.ClickSummaryShowButtonEvent));
    if ((bool) (UnityEngine.Object) this.SummaryHideButton)
      this.SummaryHideButton.onClick.AddListener(new UnityAction(this.ClickSummaryHideButtonEvent));
    if (!(bool) (UnityEngine.Object) this.SummaryHide2Button)
      return;
    this.SummaryHide2Button.onClick.AddListener(new UnityAction(this.ClickSummaryHideButtonEvent));
  }

  protected void ClickSummaryShowButtonEvent()
  {
    int summary = this._dialogueBase.dialogueData.currentFungusSht.Summary;
    string text = LanguageManager.GetText(summary == 0 ? 43960004 : summary);
    if ((bool) (UnityEngine.Object) this.SummaryText)
      this.SummaryText.text = text;
    if (!(bool) (UnityEngine.Object) this.SummaryPanel)
      return;
    this.SummaryPanel.gameObject.CustomActive(true);
  }

  protected void ClickSummaryHideButtonEvent()
  {
    if (!(bool) (UnityEngine.Object) this.SummaryPanel)
      return;
    this.SummaryPanel.gameObject.CustomActive(false);
  }

  private void DisPlayChoice(List<MyDialogueChoice> currentChoices)
  {
    if (currentChoices.Count > this.choices.Length)
      LogManager.LogError("@何梦雨 ink文件:{currentTextAsset.name}配置的选择数量超过ui搭建上限. num of choices given: " + currentChoices.Count.ToString());
    int index1 = 0;
    foreach (MyDialogueChoice currentChoice in currentChoices)
    {
      this.choices[index1].gameObject.CustomActive(true);
      this.choicesText[index1].text = currentChoice.text;
      if (currentChoice.isInteractionChoice)
        this.choicesIcon[index1].SetSprite(currentChoice.iconID);
      else
        Singleton<UIResManager>.instance.SetImgSprite(this.choicesIcon[index1], this.commonChoiceIconPath);
      ++index1;
    }
    for (int index2 = index1; index2 < this.choices.Length; ++index2)
      this.choices[index2].gameObject.CustomActive(false);
    this.continueButton.CustomActive(currentChoices.Count == 0);
  }

  protected override void ContinueStory(string content, Action CallBack)
  {
    base.ContinueStory(content, CallBack);
    this.continueButton.CustomActive(true);
    this.HideChoices();
  }

  public void HideChoices()
  {
    if (this.choices == null)
      return;
    for (int index = 0; index < this.choices.Length; ++index)
    {
      this.choices[index].SetActive(false);
      this.HideSingleChoices(index);
    }
  }

  protected virtual void HideSingleChoices(int index)
  {
  }

  private void SetIcon(int obj)
  {
    if (!(bool) (UnityEngine.Object) this.PortraitIcon)
      return;
    this.PortraitIcon.SetSprite(obj);
  }

  protected override void TrySetButtonActive()
  {
    base.TrySetButtonActive();
    if (!((UnityEngine.Object) this.SummaryShowButton != (UnityEngine.Object) null))
      return;
    this.SummaryShowButton.CustomActive(this._dialogueBase.dialogueData.currentFungusSht.SkipBlock == 0);
  }

  public override void ExitDialogue()
  {
    base.ExitDialogue();
    if ((bool) (UnityEngine.Object) this.SummaryPanel)
      this.SummaryPanel.gameObject.CustomActive(false);
    if (this.choicesIcon == null)
      return;
    foreach (Image img in this.choicesIcon)
    {
      if ((UnityEngine.Object) img != (UnityEngine.Object) null)
        img.ReleaseImgSprite();
    }
  }
}
