// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureBattleRepeatPreLoad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Fsm;
using GameFramework.Procedure;
using System;
using TPS.RunTime;
using TPSData;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class ProcedureBattleRepeatPreLoad : ProcedureBattlePreLoad
{
  protected override async UniTaskVoid LoadAsync()
  {
    ProcedureBattleRepeatPreLoad battleRepeatPreLoad = this;
    UniTask uniTask = ResourceManager.HideAllEntities();
    await uniTask;
    Singleton<VideoManager>.instance.PlayLoadingMedia();
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.LoadingWindow);
    GameEntry.Lua.TryOpenBroadcastWindow();
    uniTask = UniTask.WaitUntil((Func<bool>) (() => !GameEntry.Scene.SceneIsUnloading("Assets/Scenes/Room.unity")));
    await uniTask;
    (battleRepeatPreLoad).ChangeState<ProcedureBattle>(battleRepeatPreLoad.m_ProcedureOwner);
    Application.backgroundLoadingPriority = ThreadPriority.BelowNormal;
  }
}
