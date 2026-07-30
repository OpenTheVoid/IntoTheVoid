// Decompiled with JetBrains decompiler
// Type: MyInk.ComicDialogue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Frame.Render;
using GameFramework;
using System;
using System.Collections;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace MyInk;

public class ComicDialogue : NormalDialogue
{
  private IComic3DHandle _comic3D;
  private EffectData _effectData;
  private bool _effectFinish;
  private bool _closeMainCam;
  private StateBase _lastMachineState;

  public override void EnterDialogue(
    FungusSht fungusSht,
    Action callback = null,
    params object[] userData)
  {
    base.EnterDialogue(fungusSht, callback, Array.Empty<object>());
    this.Block();
    this._comic3D = (IComic3DHandle) ReferencePool.Acquire<Comic3DHandle>();
    this._comic3D.Load(fungusSht, new Action((this).InternalEnterDialogue));
    Singleton<AudioManager>.instance.PlayLPF();
    if (this.dialogueData.currentFungusSht.BGM[0] == 0)
      Singleton<AudioManager>.instance.PauseBGM();
    this._effectData = TransitionEffect.StartTranslateEffect(new Action(this.BlackEvent), new Action(this.FinishEvent));
  }

  protected override IEnumerator LoadFungusRes(Action OnLoadFungusResCallBack)
  {
    ComicDialogue comicDialogue = this;
    // ISSUE: reference to a compiler-generated method
    yield return (object) new WaitUntil(new Func<bool>(() => this._effectFinish));
    // ISSUE: reference to a compiler-generated method
    // yield return (object) comicDialogue.\u003C\u003En__0(OnLoadFungusResCallBack);
    yield return ((Func<Action, IEnumerator>) ((Action ccb) => base.LoadFungusRes(ccb))).Invoke(OnLoadFungusResCallBack);
  }

  private void BlackEvent()
  {
    if (!this.dialogueData.isPlaying)
      return;
    if (this.dialogueData.currentFungusSht.CloseMainCam == 1)
    {
      RenderMachineMgr.EnterState(RenderStateType.FullDialogue);
      this._lastMachineState = RenderMachineMgr.lastState;
      this._closeMainCam = true;
    }
    this._comic3D.Show();
    this._effectFinish = true;
    Singleton<PlotManager>.instance.PlotResume();
  }

  private void FinishEvent()
  {
    this._effectData?.Exit();
    this._effectData = (EffectData) null;
  }

  public override void Exit()
  {
    if (!(GameEntry.Procedure.CurrentProcedure is ProcedureBattle))
      Singleton<AudioManager>.GetInstance().PlayBGM(61250220);
    DialogueBlockHandle.ComicResume();
    Singleton<PlotManager>.instance.PlotBlock();
    this._comic3D.UnLoad((Action) (() =>
    {
      ((IReference) this._comic3D).Release();
      this.Resume();
      this.CompleteExit();
    }));
    this.RecycleDialogueUI();
    base.Exit();
  }

  protected override void CompleteExit()
  {
    this._effectFinish = false;
    this._effectData?.Exit();
    this._effectData = (EffectData) null;
    if (this.dialogueData.currentFungusSht.CloseMainCam == 1 && this._closeMainCam)
    {
      this._closeMainCam = false;
      if (this._lastMachineState == RenderMachineMgr.lastState)
        RenderMachineMgr.EnterState(RenderMachineMgr.lastState);
    }
    base.CompleteExit();
  }

  private void Block()
  {
    GameEntry.Lua.SetLayerParentActive(LayerType.Fixed, false);
    GameEntry.Lua.SetLayerParentActive(LayerType.Normal, false);
    GameEntry.Lua.SetLayerParentActive(LayerType.TopBar, false);
    DialogueBlockHandle.OnlyBlockCharacter();
    DialogueBlockHandle.SetBlockState(true, this.dialogueData.currentFungusSht);
    DialogueBlockHandle.SetOtherUIActive(false);
    SkillActiveFlagEx.AddFlag(SkillActiveFlag.Dialogue);
  }

  private void Resume()
  {
    GameEntry.Lua.SetLayerParentActive(LayerType.Fixed, true);
    GameEntry.Lua.SetLayerParentActive(LayerType.Normal, true);
    GameEntry.Lua.SetLayerParentActive(LayerType.TopBar, true);
    DialogueBlockHandle.OnlyResumeCharacter();
    DialogueBlockHandle.SetBlockState(false, this.dialogueData.currentFungusSht);
    DialogueBlockHandle.SetOtherUIActive(true);
    SkillActiveFlagEx.RemoveFlag(SkillActiveFlag.Dialogue);
    Singleton<AudioManager>.instance.StopLPF();
    Singleton<AudioManager>.instance.ResumeBGM();
    Singleton<AudioManager>.instance.StopInkBGM();
  }
}
