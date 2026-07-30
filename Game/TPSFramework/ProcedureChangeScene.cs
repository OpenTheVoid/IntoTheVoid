// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureChangeScene
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Event;
using GameFramework.Fsm;
using GameFramework.Procedure;
using System;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPSFramework;

public class ProcedureChangeScene : ProcedureBase
{
  private const int MenuSceneId = 1;
  private bool m_ChangeToMenu;
  private bool m_IsChangeSceneComplete;
  private int m_BackgroundMusicId;

  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnEnter(procedureOwner);
    this.m_IsChangeSceneComplete = false;
    GameEntry.Event.Subscribe(LoadSceneDependencyAssetEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadSceneDependencyAsset));
    GameEntry.Sound.StopAllLoadingSounds();
    GameEntry.Sound.StopAllLoadedSounds();
    GameEntry.Entity.HideAllLoadingEntities();
    GameEntry.Entity.HideAllLoadedEntities();
    foreach (string loadedSceneAssetName in GameEntry.Scene.GetLoadedSceneAssetNames())
      GameEntry.Scene.UnloadScene(loadedSceneAssetName);
    GameEntry.Base.ResetNormalGameSpeed();
  }

  protected override void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
  {
    GameEntry.Event.Unsubscribe(LoadSceneDependencyAssetEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadSceneDependencyAsset));
    base.OnLeave(procedureOwner, isShutdown);
  }

  protected override void OnUpdate(
    IFsm<IProcedureManager> procedureOwner,
    float elapseSeconds,
    float realElapseSeconds)
  {
    base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
    if (!this.m_IsChangeSceneComplete)
      return;
    (this).ChangeState<ProcedureLaunch>(procedureOwner);
  }

  protected override void OnLoadSceneSuccess(object sender, GameEventArgs e)
  {
    if (((LoadSceneSuccessEventArgs) e).UserData != this)
      return;
    int backgroundMusicId = this.m_BackgroundMusicId;
    this.m_IsChangeSceneComplete = true;
  }

  protected override void OnLoadSceneFailure(object sender, GameEventArgs e)
  {
    LoadSceneFailureEventArgs failureEventArgs = (LoadSceneFailureEventArgs) e;
    if (failureEventArgs.UserData != this)
      return;
    Log.Error<string, string>("Load scene '{0}' failure, error message '{1}'.", failureEventArgs.SceneAssetName, failureEventArgs.ErrorMessage);
  }

  protected override void OnLoadSceneUpdate(object sender, GameEventArgs e)
  {
    object userData = ((LoadSceneUpdateEventArgs) e).UserData;
    ProcedureChangeScene procedureChangeScene = this;
  }

  private void OnLoadSceneDependencyAsset(object sender, GameEventArgs e)
  {
    object userData = ((LoadSceneDependencyAssetEventArgs) e).UserData;
    ProcedureChangeScene procedureChangeScene = this;
  }
}
