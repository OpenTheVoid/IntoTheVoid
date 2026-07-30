// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueBaseUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.UI.SystemUI;
using DG.Tweening;
using DG.Tweening.Core;
using Michsky.UI.Hex;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace MyInk;

public class DialogueBaseUI : DialogueUI
{
  [Header("Dialogue UI")]
  [SerializeField]
  public TextMeshProUGUI dialogueText;
  [SerializeField]
  protected Button skipButton;
  [SerializeField]
  protected ButtonManager skipButton2;
  [SerializeField]
  protected Image PortraitIcon;
  [SerializeField]
  protected TextMeshProUGUI speakerName;
  [SerializeField]
  protected Button continueButton;
  public TextDisplay TextHandle;
  private Tween _tween;

  protected virtual TextDisplay _TextHandle
  {
    get => this.TextHandle;
    set => this.TextHandle = value;
  }

  protected IModelAction modelActionHandle { get; set; }

  protected virtual void FindComponent()
  {
  }

  public override void Awake()
  {
    this._TextHandle = this.dialogueText.GetComponent<TextDisplay>();
    this.FindComponent();
  }

  public void Start() => this.AddEvent();

  protected void Update()
  {
    if (!Input.anyKeyDown)
      return;
    this.CheckShortcuts();
  }

  protected virtual void CheckShortcuts()
  {
    if (!Input.GetKeyDown(KeyCode.Space) || !(bool) (UnityEngine.Object) this.continueButton || !this.continueButton.gameObject.activeSelf)
      return;
    this.ClickContinueListener();
  }

  protected virtual void AddEvent()
  {
    if ((bool) (UnityEngine.Object) this.skipButton)
      this.skipButton.onClick.AddListener(new UnityAction(this.ClickSkipListener));
    if ((bool) (UnityEngine.Object) this.skipButton2)
      this.skipButton2.onClick.AddListener(new UnityAction(this.ClickSkipListener));
    if (!(bool) (UnityEngine.Object) this.continueButton)
      return;
    this.continueButton.onClick.AddListener(new UnityAction(this.ClickContinueListener));
  }

  protected virtual void ClickContinueListener()
  {
    if (this._dialogueBase == null)
      return;
    this._dialogueBase.MakeContinueStory();
  }

  protected virtual void ClickSkipListener()
  {
    if (this._dialogueBase == null)
      return;
    this._dialogueBase.Exit();
  }

  protected override void ContinueStory(string content, Action CallBack)
  {
    this.SetDialogueTyperText(content, CallBack);
  }

  protected override void MakeContinueStory(string content) => this._TextHandle.Skip();

  protected override void RestartDialogue() => this._TextHandle.Skip(false);

  public override void SetModelStopTalking() => this.modelActionHandle?.StopTalking();

  public override void EnterDialogue()
  {
    this.gameObject.CustomActive(true);
    this.TrySetButtonActive();
  }

  protected virtual void SetDialogueTyperText(string content, Action CallBack)
  {
    this._TextHandle.Play(content, CallBack);
  }

  public void SetSpeakerInfo(int charID)
  {
    NpcSht npcSht = Singleton<ExcelDataLoader>.instance.Get<NpcSht>(charID);
    this.SetSpeakerName(npcSht.ShowName);
    this.SetSpeakerPortrait(npcSht.Icon);
  }

  public void SetSpeakerName(string name)
  {
    if (!(bool) (UnityEngine.Object) this.speakerName)
      return;
    this.speakerName.text = name;
  }

  public void SetSpeakerPortrait(int resID)
  {
    if (!(bool) (UnityEngine.Object) this.PortraitIcon)
      return;
    this.PortraitIcon.SetSprite(resID);
  }

  public override void SetCharacterIDTag(string[] splitTag)
  {
    string s;
    MonoSingleton<DialogueManager>.Instance.GetVariableState(splitTag[1].Trim(), out s);
    int num = int.Parse(s);
    this.SetSpeakerInfo(num);
    string empty = string.Empty;
    if (splitTag.Length > 2)
      MonoSingleton<DialogueManager>.Instance.GetVariableState(splitTag[2].Trim(), out empty);
    string[] actionPars = (string[]) null;
    if (splitTag.Length > 3)
      actionPars = RuntimeHelpers.GetSubArray<string>(splitTag, Range.StartAt((3)));
    this.modelActionHandle?.ChangeAction(num, empty, actionPars);
  }

  protected virtual void TrySetButtonActive()
  {
    if (!((UnityEngine.Object) this.skipButton != (UnityEngine.Object) null))
      return;
    this.skipButton.CustomActive(this._dialogueBase.dialogueData.currentFungusSht.SkipBlock == 0);
  }

  public override void ExitDialogue()
  {
    if (this._tween != null && TweenExtensions.IsActive(this._tween))
      TweenExtensions.Kill(this._tween);
    this._tween = (Tween) null;
    this._TextHandle.Skip(false);
    if (!(this._dialogueBase is NpcDialogue dialogueBase) || !dialogueBase.isRecursionEnter)
      this.modelActionHandle?.Exit();
    if ((UnityEngine.Object) this.PortraitIcon != (UnityEngine.Object) null)
      this.PortraitIcon.ReleaseImgSprite();
    this.gameObject.CustomActive(false);
    this.UnRegisterEvent();
  }

  public virtual void SetUIActive(bool isShow)
  {
  }

  public virtual void SetDroneMoveTo(string tagKey, string[] splitTag)
  {
    int key = int.Parse(splitTag[1].Trim());
    BaseObject currentMapEntity = UILevelManager.GetCurrentMapEntity();
    CommonEntityObject droneEntity = UILevelManager.DroneEntityObj;
    if (!(bool) (UnityEngine.Object) droneEntity || !(bool) (UnityEngine.Object) currentMapEntity)
      return;
    droneEntity.Visible = true;
    LevelGroupProcessing component = currentMapEntity.transform.GetComponent<LevelGroupProcessing>();
    NodeSht nodeSht = Singleton<ExcelDataLoader>.instance.Get<NodeSht>(key);
    Transform transform;
    if (nodeSht == null || !component.GetMapLevelFollowTarget().TryGetValue("Node" + nodeSht.NodeNumber.ToString(), out transform))
      return;
    if (this._tween != null && TweenExtensions.IsActive(this._tween))
      TweenExtensions.Kill(this._tween);
    int[] droneLowMiniPosition = GameConfigUtilities.MapDroneLow_Mini_Position;
    this._tween = (Tween) DOTween.To((DOGetter<Vector3>) (() => droneEntity.transform.localPosition), (DOSetter<Vector3>) (x => droneEntity.transform.localPosition = x), transform.localPosition + new Vector3((float) droneLowMiniPosition[0], (float) droneLowMiniPosition[1], (float) droneLowMiniPosition[2]), 1f);
  }
}
