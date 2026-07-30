// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureBattlePreLoad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Frame.Render;
using GameFramework;
using GameFramework.Fsm;
using GameFramework.PreLoad;
using GameFramework.Procedure;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPS.Spawner;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class ProcedureBattlePreLoad : ProcedureBase
{
  private static bool HasLoadReference;

  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    Debug.Log((object) "OnEnter.ProcedureBattlePreLoad");
    base.OnEnter(procedureOwner);
    this.StartLoad().Forget();
  }

  private async UniTaskVoid StartLoad()
  {
    ProcedureBattlePreLoad procedureBattlePreLoad = this;
    Application.backgroundLoadingPriority = ThreadPriority.High;
    ResourceManager.DynamicSetLoadResourceAgentHelper(256 /*0x0100*/);
    if (!GameEntry.Entity.HasEntityGroup("BarEntity"))
      GameEntry.Entity.AddEntityGroup("BarEntity", 20f, 100, 60f, 0);
    UniTask<int> uniTask = UniTask.DelayFrame(0);
    int num1 = await uniTask;
    Singleton<MapManager>.instance.InitialMapData();
    await ResourceManager.HideAllEntities();
    procedureBattlePreLoad.UnLoadUnUseScene();
    Opsive.Shared.Events.EventHandler.ExecuteEvent(nameof (ProcedureBattlePreLoad));
    RenderMachineMgr.EnterState(RenderStateType.JustPanelState);
    uniTask = UniTask.DelayFrame(1);
    int num2 = await uniTask;
    await procedureBattlePreLoad.LoadAsync();
  }

  protected virtual async UniTaskVoid LoadAsync()
  {
    ProcedureBattlePreLoad procedureBattlePreLoad = this;
    procedureBattlePreLoad.PreAddGroup();
    GameGlobalManager.LoadTask = (OnPreLoadBase) new GameBattlePreLoad();
    GameGlobalManager.LoadTask.SetLoadLimit(256 /*0x0100*/);
    int num = await GameGlobalManager.LoadTask.Load() ? 1 : 0;
    PreloadCoordinator.Instance.EndScopeAndApplyTransition();
    await UniTask.WaitUntil((Func<bool>) (() => !GameEntry.Scene.SceneIsUnloading("Assets/Scenes/Room.unity")));
    procedureBattlePreLoad.ReferencePoolPreLoad();
    await ResourceManager.AsyncRelease();
    (procedureBattlePreLoad).ChangeState<ProcedureBattle>(procedureBattlePreLoad.m_ProcedureOwner);
    Application.backgroundLoadingPriority = ThreadPriority.BelowNormal;
  }

  private void ReferencePoolPreLoad()
  {
    if (ProcedureBattlePreLoad.HasLoadReference)
      return;
    ProcedureBattlePreLoad.HasLoadReference = true;
    ReferencePool.Add<SharedPInt>(1000);
    ReferencePool.Add<SharedPFloat>(3000);
    ReferencePool.Add<SharedPBool>(1000);
    ReferencePool.Add<SharedPVector3>(1000);
    ReferencePool.Add<DynSharedPFixedVector3>(500);
    ReferencePool.Add<SharedPBeUnitList>(100);
    ReferencePool.Add<EffectData>(500);
    ReferencePool.Add<LoopItemData>(500);
    ReferencePool.Add<SpawnerItemData>(100);
    ReferencePool.Add<Context>(200);
    ReferencePool.Add<EntityContextData>(1000);
    ReferencePool.Add<BuffContextData>(200);
    ReferencePool.Add<SkillContextData>(200);
  }
}
