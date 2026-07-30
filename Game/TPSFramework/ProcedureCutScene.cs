// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureCutScene
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Event;
using GameFramework.Fsm;
using GameFramework.Procedure;
using MEC;
using MyInk;
using System;
using TPS.RunTime;
using TPS.RunTime.Level;
using TPSData;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPSFramework;

public class ProcedureCutScene : ProcedureBase
{
  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnEnter(procedureOwner);
    this.StartBeforeDialogueCutScene();
  }

  private void StartCutScene()
  {
    this.UICloseLoadingWindow();
    int startCutScene = LevelParameterData.GetStartCutScene();
    if (startCutScene == 0)
      this.SkipCutScene();
    else
      Singleton<CutSceneManager>.GetInstance().LoadCutScene(startCutScene, stopped: new Action(this.SkipCutScene));
  }

  protected override void OnLoadSceneUpdate(object sender, GameEventArgs e)
  {
    LoadSceneUpdateEventArgs sceneUpdateEventArgs = (LoadSceneUpdateEventArgs) e;
    if (sceneUpdateEventArgs.UserData != this)
      return;
    this.UIUpdateLoadingWindow((int) sceneUpdateEventArgs.Progress);
  }

  private void SkipCutScene()
  {
    Singleton<CutSceneManager>.GetInstance().CloseCutScene();
    Singleton<VideoManager>.instance.PlayLoadingMedia();
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.LoadingWindow);
    GameEntry.Lua.TryOpenBroadcastWindow();
    (this).ChangeState<ProcedureBattle>(this.m_ProcedureOwner);
  }

  private void StartBeforeDialogueCutScene()
  {
    this.UICloseLoadingWindow();
    int initialCutScene = LevelParameterData.GetInitialCutScene();
    if (initialCutScene == 0)
      this.StartDialogue(0);
    else
      Singleton<CutSceneManager>.GetInstance().LoadCutScene(initialCutScene, stopped: (Action) (() => this.StartDialogue(0)));
  }

  private void StartDialogue(int index)
  {
    int startFungId = LevelParameterData.GetStartFungID(index);
    if (startFungId > 0)
      MonoSingleton<DialogueManager>.Instance.EnterDialogue(Singleton<ExcelDataLoader>.instance.Get<FungusSht>(startFungId), (Action) (() => Timing.CallDelayed(0.0f, (Action) (() =>
      {
        ++index;
        this.StartDialogue(index);
      }))));
    else
      this.StartCutScene();
  }
}
