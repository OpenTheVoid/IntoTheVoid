// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueOutUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using TPS.RunTime;
using TPS.UI;
using TPSData;
using UI.ThreeDimensional;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;



#nullable disable
namespace MyInk;

public class DialogueOutUI : DialogueChoiceUI
{
  [Header("DialogueOut 独有UI")]
  [Header("DialogueOut 基础")]
  [SerializeField]
  private Button RestartButton;
  [SerializeField]
  private Button AutoPlayButton;
  [SerializeField]
  private Button HideButton;
  [SerializeField]
  private Button ReviewButton;
  [SerializeField]
  private Button PauseButton;
  [SerializeField]
  private Button CancelHideButton;
  [SerializeField]
  private Transform ButtonGroup;
  [SerializeField]
  private Transform OutPanel;
  [SerializeField]
  private Transform ChoiceGroup;
  protected TextDisplay _AsideTextHandle;
  [SerializeField]
  private TextMeshProUGUI m_AsideDialogueText;
  [SerializeField]
  private GameObject m_AsidePanel;
  [SerializeField]
  private Button m_AsideContinueBtn;
  [Header("DialogueOut 回顾")]
  [SerializeField]
  private Transform ReviewPanel;
  private Animator reviewAnimator;
  [SerializeField]
  private Button ExitReviewButton;
  private Button ExitReviewButton2;
  [SerializeField]
  private Transform reviewItemParent;
  [Header("UIObject3D")]
  public UIObject3D LeftUIObject3D;
  public UIObject3D Left2UIObject3D;
  public UIObject3D MiddleObject3D;
  public UIObject3D Middle2Object3D;
  public UIObject3D RightUObject3D;
  public UIObject3D RightU2Object3D;
  private Coroutine DelayCoroutine;
  private bool isAutoPlaying;
  private bool isAside;
  private readonly List<uint> instanceItemMap = new List<uint>();

  private bool _IsAside
  {
    get => this.isAside;
    set
    {
      this.isAside = value;
      this.m_AsidePanel.CustomActive(value);
    }
  }

  protected override TextDisplay _TextHandle
  {
    get => !this._IsAside ? this.TextHandle : this._AsideTextHandle;
    set => this.TextHandle = value;
  }

  protected override void FindComponent()
  {
    this.ExitReviewButton2 = this.ReviewPanel.Find("CloseBtn")?.GetComponent<Button>();
    this.reviewAnimator = this.ReviewPanel.transform.GetComponent<Animator>();
  }

  public override void Awake()
  {
    base.Awake();
    this.modelActionHandle = (IModelAction) new UIObject3DModelAction(new Dictionary<string, IUIObject3DDialogue>()
    {
      {
        "3DPosFrameLeft",
        (IUIObject3DDialogue) new Left(this.LeftUIObject3D)
      },
      {
        "3DPosFrameMiddle",
        (IUIObject3DDialogue) new Middle(this.MiddleObject3D)
      },
      {
        "3DPosFrameRight",
        (IUIObject3DDialogue) new Right(this.RightUObject3D)
      },
      {
        "3DPosFrameLeft2",
        (IUIObject3DDialogue) new Left2(this.Left2UIObject3D)
      },
      {
        "3DPosFrameMiddle2",
        (IUIObject3DDialogue) new Middle2(this.Middle2Object3D)
      },
      {
        "3DPosFrameRight2",
        (IUIObject3DDialogue) new Right2(this.RightU2Object3D)
      }
    });
    this.AutoPlayButton.CustomActive(true);
    this.PauseButton.CustomActive(false);
    this.SetAsideState(false);
    this.isAutoPlaying = false;
    this._AsideTextHandle = (TextDisplay) this.m_AsideDialogueText.gameObject.SafeAddComponent<CommonTextDisplay>();
    Transform transform = this.transform.Find("root");
    if (transform == null)
      return;
    transform.gameObject.UICustomActive(true);
  }

  public void OnEnable()
  {
  }

  public override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>("EnterAside", new Action<bool>(this.SetAsideState));
  }

  public override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>("EnterAside", new Action<bool>(this.SetAsideState));
  }

  protected override void AddEvent()
  {
    base.AddEvent();
    if ((bool) (UnityEngine.Object) this.RestartButton)
      this.RestartButton.onClick.AddListener((UnityAction) (() => this._dialogueBase.RestartDialogueMode()));
    if ((bool) (UnityEngine.Object) this.AutoPlayButton)
      this.AutoPlayButton.onClick.AddListener(new UnityAction(this.ClickAutoPlayButtonEvent));
    if ((bool) (UnityEngine.Object) this.HideButton)
      this.HideButton.onClick.AddListener(new UnityAction(this.ClickHideButtonEvent));
    if ((bool) (UnityEngine.Object) this.ReviewButton)
      this.ReviewButton.onClick.AddListener(new UnityAction(this.ClickReviewButtonEvent));
    if ((bool) (UnityEngine.Object) this.PauseButton)
      this.PauseButton.onClick.AddListener(new UnityAction(this.ClickPauseButtonEvent));
    if ((bool) (UnityEngine.Object) this.CancelHideButton)
      this.CancelHideButton.onClick.AddListener(new UnityAction(this.ClickCancelHideButtonEvent));
    if ((bool) (UnityEngine.Object) this.ExitReviewButton)
      this.ExitReviewButton.onClick.AddListener(new UnityAction(this.ExitReviewEvent));
    if ((bool) (UnityEngine.Object) this.m_AsideContinueBtn)
      this.m_AsideContinueBtn.onClick.AddListener(new UnityAction(this.ClickContinueListener));
    if (!(bool) (UnityEngine.Object) this.ExitReviewButton2)
      return;
    this.ExitReviewButton2.onClick.AddListener(new UnityAction(this.ExitReviewEvent));
  }

  protected override void TrySetButtonActive()
  {
    base.TrySetButtonActive();
    this.AutoPlayButton.CustomActive(!this._dialogueBase.dialogueData.isAutoContinue);
    this.PauseButton.CustomActive(this._dialogueBase.dialogueData.isAutoContinue);
  }

  private void ClickAutoPlayButtonEvent()
  {
    this.isAutoPlaying = true;
    this._dialogueBase.SetAutoContinue(true);
    this.AutoPlayButton.CustomActive(!this._dialogueBase.dialogueData.isAutoContinue);
    this.PauseButton.CustomActive(this._dialogueBase.dialogueData.isAutoContinue);
  }

  private void ClickHideButtonEvent()
  {
    if (this.isAutoPlaying)
      return;
    this.OutPanel.gameObject.CustomActive(false);
    this.HideButton.gameObject.CustomActive(false);
    this.ReviewButton.gameObject.CustomActive(false);
    this.skipButton.gameObject.CustomActive(false);
    this.AutoPlayButton.gameObject.CustomActive(false);
    this.ChoiceGroup.gameObject.CustomActive(false);
    if ((bool) (UnityEngine.Object) this.SummaryShowButton)
      this.SummaryShowButton.gameObject.CustomActive(false);
    this.CancelHideButton.CustomActive(true);
  }

  private void ClickReviewButtonEvent()
  {
    if (this.isAutoPlaying)
      return;
    this.ReviewPanel.gameObject.CustomActive(true);
    this.reviewAnimator.SetTrigger("Open");
    List<DialogueHistoryInfo> historyInfo = this._dialogueBase.dialogueData.historyInfoMap;
    if (historyInfo.Count < 1)
      return;
    for (int index1 = 0; index1 < historyInfo.Count; ++index1)
    {
      int num = (int) Singleton<UIResManager>.instance.LoadAssets(AssetPathUtility.GetResFullPath(61279018), (Action<uint, GameObject>) ((a, obj) =>
      {
        this.instanceItemMap.Add(a);
        int index2 = this.instanceItemMap.Count - 1;
        DialogueHistoryInfo dialogueHistoryInfo = historyInfo[index2];
        obj.SafeAddComponent<ReviewDialogItem>().Init(dialogueHistoryInfo.ID, dialogueHistoryInfo.Content);
        if (index2 != historyInfo.Count - 1)
          return;
        this.SetReviewViewPort();
      }), this.reviewItemParent.gameObject, true);
    }
  }

  private void ClickPauseButtonEvent()
  {
    this.isAutoPlaying = false;
    this._dialogueBase.SetAutoContinue(false);
    this.AutoPlayButton.CustomActive(!this._dialogueBase.dialogueData.isAutoContinue);
    this.PauseButton.CustomActive(this._dialogueBase.dialogueData.isAutoContinue);
  }

  private void ClickCancelHideButtonEvent()
  {
    this.OutPanel.gameObject.CustomActive(true);
    this.HideButton.gameObject.CustomActive(true);
    this.ReviewButton.gameObject.CustomActive(true);
    this.TrySetButtonActive();
    this.ChoiceGroup.gameObject.CustomActive(true);
    if ((bool) (UnityEngine.Object) this.SummaryShowButton)
      this.SummaryShowButton.gameObject.CustomActive(true);
    this.CancelHideButton.CustomActive(false);
  }

  private void ExitReviewEvent()
  {
    foreach (uint instanceItem in this.instanceItemMap)
      Singleton<UIResManager>.instance.ReleaseAsset(instanceItem);
    this.instanceItemMap.Clear();
    this.reviewAnimator.SetTrigger("Close");
    Timing.CallDelayed(0.16f, (Action) (() => this.ReviewPanel.gameObject.CustomActive(false)));
  }

  private void SetReviewViewPort()
  {
    if ((UnityEngine.Object) this.ReviewPanel == (UnityEngine.Object) null)
      return;
    Transform transform = this.ReviewPanel.Find("ReviewList");
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
      return;
    ScrollRect cachedComponent = GameObjectExtensions.GetCachedComponent<ScrollRect>(transform.gameObject);
    if ((UnityEngine.Object) cachedComponent == (UnityEngine.Object) null)
      return;
    if (this.DelayCoroutine != null)
      this.StopCoroutine(this.DelayCoroutine);
    this.DelayCoroutine = this.StartCoroutine(this.DelaySetPosition(cachedComponent));
  }

  private IEnumerator DelaySetPosition(ScrollRect scrollRect)
  {
    yield return (object) null;
    scrollRect.verticalNormalizedPosition = 1f;
    yield return (object) null;
    scrollRect.verticalNormalizedPosition = 0.0f;
  }

  private void SetAsideState(bool value) => this._IsAside = value;

  public override void ExitDialogue()
  {
    if (this.DelayCoroutine != null)
    {
      this.StopCoroutine(this.DelayCoroutine);
      this.DelayCoroutine = (Coroutine) null;
    }
    this.ExitDialogueCB();
  }

  private void ExitDialogueCB()
  {
    UIObject3DLight.CloseDirectionalLight((UIObject3DBase) null);
    this._IsAside = false;
    base.ExitDialogue();
  }

  public override void SetUIActive(bool isShow)
  {
    Transform transform = this.transform.Find("root/OutPanel");
    if (!(bool) (UnityEngine.Object) transform)
      return;
    transform.gameObject.UICustomActive(isShow);
  }

  protected override void CheckShortcuts()
  {
    base.CheckShortcuts();
    if (!Input.GetKeyDown(KeyCode.Escape))
      return;
    if ((bool) (UnityEngine.Object) this.SummaryPanel && this.SummaryPanel.gameObject.activeSelf)
    {
      this.ClickSummaryHideButtonEvent();
    }
    else
    {
      if (!(bool) (UnityEngine.Object) this.skipButton || !this.skipButton.gameObject.activeSelf)
        return;
      this.ClickSummaryShowButtonEvent();
    }
  }
}
