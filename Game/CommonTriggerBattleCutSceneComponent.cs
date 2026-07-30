// Decompiled with JetBrains decompiler
// Type: CommonTriggerBattleCutSceneComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.GameCheat.Runtime;
using TPS.RunTime;
using TPSData;
using UnityEngine.SceneManagement;

#nullable disable
public class CommonTriggerBattleCutSceneComponent : CommonComponentBase
{
  public SharedPInt index;

  public override void OnAwake(int uid) => this.index?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonTriggerBattleCutSceneComponent cutSceneComponent = ReferencePool.Acquire<CommonTriggerBattleCutSceneComponent>();
    cutSceneComponent.index = this.index?.Copy();
    return (IComponent) cutSceneComponent;
  }

  public override void Clear()
  {
    SharedPInt index = this.index;
    if (index == null)
      return;
    ((IReference) index).Release();
  }

  public override bool OnEnter()
  {
    if (this.index == null)
      return false;
    LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
    if (this.index.Value < 0 || this.index.Value >= levelSht.BattleCutscenes.Length)
      return false;
    int battleCutscene = levelSht.BattleCutscenes[this.index.Value];
    if (battleCutscene <= 0)
      return false;
    Singleton<CutSceneManager>.GetInstance().LoadCutScene(battleCutscene, (Action) (() =>
    {
      CheatCommands.CommandSetQuest(true);
      GameGlobalManager.Pause(PauseFlag.Component);
      SceneManager.SetActiveScene(SceneManager.GetSceneByName("LaunchScene"));
    }), (Action) (() =>
    {
      CheatCommands.CommandSetQuest(false);
      GameGlobalManager.Resume(PauseFlag.Component);
      SceneManager.SetActiveScene(SceneManager.GetSceneByName("Room"));
      Singleton<CutSceneManager>.instance.RevertSkyBox();
    }));
    return true;
  }

  public override bool OnExit() => true;
}
