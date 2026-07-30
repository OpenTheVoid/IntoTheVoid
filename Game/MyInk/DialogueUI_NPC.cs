// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueUI_NPC
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace MyInk;

public class DialogueUI_NPC : DialogueChoiceUI
{
  [SerializeField]
  private Button AutoPlayButton;
  [SerializeField]
  private Button PauseButton;
  private GameObject _outPanel;
  private GameObject _dialogueChoices;

  private GameObject OutPanel
  {
    get
    {
      if ((Object) this._outPanel == (Object) null)
        this._outPanel = GameObject.Find(nameof (OutPanel));
      return this._outPanel;
    }
  }

  private GameObject DialogueChoices
  {
    get
    {
      if ((Object) this._dialogueChoices == (Object) null)
        this._dialogueChoices = GameObject.Find(nameof (DialogueChoices));
      return this._dialogueChoices;
    }
  }

  public override void Awake()
  {
    base.Awake();
    this.modelActionHandle = (IModelAction) new NpcModelAction();
    this.AutoPlayButton.CustomActive(true);
    this.PauseButton.CustomActive(false);
  }

  protected override void AddEvent()
  {
    base.AddEvent();
    if ((bool) (Object) this.AutoPlayButton)
      this.AutoPlayButton.onClick.AddListener(new UnityAction(this.ClickAutoPlayButtonEvent));
    if (!(bool) (Object) this.PauseButton)
      return;
    this.PauseButton.onClick.AddListener(new UnityAction(this.ClickPauseButtonEvent));
  }

  private void ClickAutoPlayButtonEvent()
  {
    this._dialogueBase.SetAutoContinue(true);
    this.AutoPlayButton.CustomActive(!this._dialogueBase.dialogueData.isAutoContinue);
    this.PauseButton.CustomActive(this._dialogueBase.dialogueData.isAutoContinue);
  }

  private void ClickPauseButtonEvent()
  {
    this._dialogueBase.SetAutoContinue(false);
    this.AutoPlayButton.CustomActive(!this._dialogueBase.dialogueData.isAutoContinue);
    this.PauseButton.CustomActive(this._dialogueBase.dialogueData.isAutoContinue);
  }

  public override void SetUIActive(bool isShow)
  {
    Transform transform = this.transform.Find("OutPanel");
    if (!(bool) (Object) transform)
      return;
    transform.gameObject.UICustomActive(isShow);
  }

  public void SetTimelineMode(bool state)
  {
    if ((bool) (Object) this.OutPanel)
      this.OutPanel.UIScaleActive(!state);
    if ((bool) (Object) this.DialogueChoices)
      this.DialogueChoices.UIScaleActive(!state);
    if (!(bool) (Object) this.continueButton)
      return;
    this.continueButton.gameObject.UIScaleActive(!state);
  }

  protected override void CheckShortcuts()
  {
    base.CheckShortcuts();
    if (!Input.GetKeyDown(KeyCode.Escape))
      return;
    if ((bool) (Object) this.SummaryPanel && this.SummaryPanel.gameObject.activeSelf)
    {
      this.ClickSummaryHideButtonEvent();
    }
    else
    {
      if (!(bool) (Object) this.skipButton || !this.skipButton.gameObject.activeSelf)
        return;
      this.ClickSummaryShowButtonEvent();
    }
  }
}
