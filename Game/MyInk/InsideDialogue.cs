// Decompiled with JetBrains decompiler
// Type: MyInk.InsideDialogue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections;
using TPS.Lua;
using TPS.RunTime;
using TPSData;
using UnityEngine;



#nullable disable
namespace MyInk;

public class InsideDialogue : CommonDialogue
{
  private bool _standForTimeline;
  private EffectData _effectData;
  private bool _effectFinish;

  public override void EnterDialogue(
    FungusSht fungusSht,
    Action callback = null,
    params object[] userData)
  {
    Singleton<AudioManager>.instance.PlayLPF();
    base.EnterDialogue(fungusSht, callback, Array.Empty<object>());
    this.Block();
    this._effectData = TransitionEffect.StartTranslateEffect(new Action(this.BlackEvent), new Action(this.FinishEvent));
  }

  protected override IEnumerator LoadFungusRes(Action OnLoadFungusResCallBack)
  {
    // InsideDialogue insideDialogue = this;
    // ISSUE: reference to a compiler-generated method
    yield return (object) new WaitUntil(new Func<bool>(() => this._effectFinish));
    // ISSUE: reference to a compiler-generated method
    // yield return (object) insideDialogue.\u003C\u003En__0(OnLoadFungusResCallBack);
    yield return ((Func<Action, IEnumerator>)((o) => base.LoadFungusRes(o))).Invoke(OnLoadFungusResCallBack);
  }

  private void BlackEvent()
  {
    if (!this.dialogueData.isPlaying)
      return;
    this._effectFinish = true;
    if (this.dialogueData.currentFungusSht.LinkTimeline == 0)
      return;
    this._standForTimeline = true;
    Singleton<CutSceneManager>.instance.EnterTimelineCutscene(this.dialogueData.currentFungusSht.LinkTimeline, stoppedCB: new Action(this.EndTimelineAndContinue));
  }

  private void FinishEvent()
  {
    this._effectData?.Exit();
    this._effectData = (EffectData) null;
  }

  public override void Exit()
  {
    base.Exit();
    this.RecycleDialogueUI();
    if (this._standForTimeline)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<DialogueType>("CameraMoveEndEvent", this.dialogueData.currentFungusSht.DialogueType);
    else
      this.CompleteExit();
  }

  protected override void CompleteExit()
  {
    this.Resume();
    this._standForTimeline = false;
    this._effectFinish = false;
    this._effectData?.Exit();
    this._effectData = (EffectData) null;
    Singleton<AudioManager>.instance.StopLPF();
    base.CompleteExit();
  }

  private void EndTimelineAndContinue()
  {
    this._standForTimeline = false;
    this.CompleteExit();
  }

  private void Block()
  {
    GameEntry.Lua.SetLayerParentActive(LayerType.Fixed, false);
    GameEntry.Lua.SetLayerParentActive(LayerType.Normal, false);
    DialogueBlockHandle.OnlyBlockCharacter();
    DialogueBlockHandle.SetBlockState(true, this.dialogueData.currentFungusSht);
    DialogueBlockHandle.SetOtherUIActive(false);
  }

  private void Resume()
  {
    GameEntry.Lua.SetLayerParentActive(LayerType.Fixed, true);
    GameEntry.Lua.SetLayerParentActive(LayerType.Normal, true);
    DialogueBlockHandle.OnlyResumeCharacter();
    DialogueBlockHandle.SetBlockState(false, this.dialogueData.currentFungusSht);
    DialogueBlockHandle.SetOtherUIActive(true);
  }
}
