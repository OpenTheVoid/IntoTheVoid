// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameGlobalManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using ControlFreak2;
using GameFramework.PreLoad;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Threading;
using TPS.RunTime.Battle;
using TPS.Spawner;
using Unity.Profiling;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class GameGlobalManager : BattleSingletonBase<GameGlobalManager>
{
  public static CancellationTokenSource Token = new CancellationTokenSource();
  public static OnPreLoadBase LoadTask;
  private AreaCtrl _areaCtrl;
  public static Action<float> s_OnApplicationLogicUpdate = (Action<float>) null;
  public static Action<float> s_OnApplicationUpdate = (Action<float>) null;
  public static Action<float> s_OnApplicationLateUpdate = (Action<float>) null;
  public static Action<float> s_OnApplicationLateUpdateEnd = (Action<float>) null;
  private static Func<float> _getTimeScale = (Func<float>) (() => GameGlobalManager._mGlobalTimeScale * GameGlobalManager._systemTimeScale);
  private static Action<float> _setTimeScale = new Action<float>(GameGlobalManager.SetTimeScaleNormal);
  private static PauseFlag _pauseFlag;
  private static PauseFlag _charaFlag;
  private static PauseFlag _charaInputFlag;
  private static PauseFlag _animatorFlag;
  private static PauseFlag _enemyFlag;
  private static float _mGlobalAnimatorTimeScale = 1f;
  private static float _systemTimeScale = 1f;
  private static float _mGlobalTimeScale = 1f;
  public static float TimeScaleZeroTime;
  public static float TimeScaleOneTime;
  public static float ScaleZero2OneOffset;
  private static readonly ProfilerMarker ApplicationUpdateMark = new ProfilerMarker("ApplicationUpdate");
  private static readonly ProfilerMarker ApplicationLogicUpdateMarker = new ProfilerMarker("ApplicationLogicUpdate");
  private static readonly ProfilerMarker ApplicationLateUpdateMarker = new ProfilerMarker("ApplicationLateUpdate");
  private static readonly ProfilerMarker ApplicationLateUpdateEndMarker = new ProfilerMarker("ApplicationLateUpdateEnd");

  public AreaCtrl areaCtrl
  {
    get
    {
      if ((UnityEngine.Object) this._areaCtrl == (UnityEngine.Object) null)
        this.InitialAreaCtrl();
      return this._areaCtrl;
    }
  }

  public CharacterObject Character
  {
    get => (CharacterObject) Singleton<CharacterManager>.GetInstance().CharacterObj;
  }

  public override void Init()
  {
    base.Init();
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>("OnMultiplayerStateChanged", new Action<bool>(GameGlobalManager.UpdateTimeScaleDelegates));
  }

  public override void UnInit()
  {
    base.UnInit();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>("OnMultiplayerStateChanged", new Action<bool>(GameGlobalManager.UpdateTimeScaleDelegates));
  }

  public override void OnEnter()
  {
    GameGlobalManager.Token = new CancellationTokenSource();
    base.OnEnter();
  }

  public static float GlobalAnimatorTimeScale => GameGlobalManager._mGlobalAnimatorTimeScale;

  public static float GlobalTimeScale
  {
    get
    {
      Func<float> getTimeScale = GameGlobalManager._getTimeScale;
      return getTimeScale == null ? GameGlobalManager._mGlobalTimeScale * GameGlobalManager._systemTimeScale : getTimeScale();
    }
    set
    {
      Action<float> setTimeScale = GameGlobalManager._setTimeScale;
      if (setTimeScale == null)
        return;
      setTimeScale(value);
    }
  }

  private static void UpdateTimeScaleDelegates(bool isInMultiplayerBattle)
  {
    if (isInMultiplayerBattle)
    {
      GameGlobalManager._getTimeScale = (Func<float>) (() => 1f);
      GameGlobalManager._setTimeScale = (Action<float>) (value => GameGlobalManager._mGlobalTimeScale = 1f);
    }
    else
    {
      GameGlobalManager._getTimeScale = (Func<float>) (() => GameGlobalManager._mGlobalTimeScale * GameGlobalManager._systemTimeScale);
      GameGlobalManager._setTimeScale = new Action<float>(GameGlobalManager.SetTimeScaleNormal);
    }
  }

  private static void SetTimeScaleNormal(float value)
  {
    if ((double) Math.Abs(GameGlobalManager._mGlobalTimeScale - value) <= 0.0)
      return;
    GameGlobalManager._mGlobalTimeScale = Mathf.Max(0.01f, value);
    Opsive.Shared.Events.EventHandler.ExecuteEvent("OnGameGlobalTimeScale");
  }

  public static float GlobalDeltaTime => Time.deltaTime * GameGlobalManager.GlobalTimeScale;

  public static void Pause(PauseFlag flag, PauseType type = PauseType.Null)
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      if (flag != PauseFlag.UI)
        return;
      Singleton<RoomManagerDemo>.instance.IsStopSkill = true;
    }
    else
    {
      switch (type)
      {
        case PauseType.Null:
          GameGlobalManager.CharacterPause(flag);
          break;
        case PauseType.IgnoreCharacterScale:
          GameGlobalManager.CharacterPause(flag, true);
          break;
        case PauseType.IgnoreCharacterAndInteractiveScale:
          GameGlobalManager.SetAnimatorEnable(flag);
          break;
      }
      if (GameGlobalManager._pauseFlag == (GameGlobalManager._pauseFlag | flag))
        return;
      GameGlobalManager._pauseFlag |= flag;
      GameGlobalManager.CheckPause();
      if (flag != PauseFlag.UI)
        return;
      GameGlobalManager.CheckTimelinePause();
    }
  }

  public static void Resume(PauseFlag flag, PauseType type = PauseType.Null)
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle && flag == PauseFlag.UI)
      Singleton<RoomManagerDemo>.instance.IsStopSkill = false;
    switch (type)
    {
      case PauseType.Null:
        GameGlobalManager.CharacterResume(flag);
        break;
      case PauseType.IgnoreCharacterScale:
        GameGlobalManager.CharacterResume(flag, true);
        break;
      case PauseType.IgnoreCharacterAndInteractiveScale:
        GameGlobalManager.SetAnimatorDisable(flag);
        break;
    }
    if ((GameGlobalManager._pauseFlag & flag) == 0)
      return;
    GameGlobalManager._pauseFlag &= ~flag;
    GameGlobalManager.CheckPause();
    GameGlobalManager.CheckAnimatorPause();
    if (flag == PauseFlag.UI)
      GameGlobalManager.CheckTimelinePause();
    if (type != PauseType.IgnoreCharacterAndInteractiveScale)
      return;
    GameGlobalManager._mGlobalAnimatorTimeScale = 1f;
  }

  private static void CheckPause()
  {
    if (GameGlobalManager._pauseFlag != PauseFlag.none)
    {
      GameGlobalManager._systemTimeScale = 0.0f;
      GameGlobalManager.TimeScaleZeroTime = Time.time;
      Opsive.Shared.Events.EventHandler.ExecuteEvent("OnGameGlobalTimeScale");
    }
    else
    {
      GameGlobalManager._systemTimeScale = 1f;
      GameGlobalManager.ScaleZero2OneOffset = Time.time - GameGlobalManager.TimeScaleZeroTime;
      GameGlobalManager.TimeScaleOneTime = Time.time;
      Opsive.Shared.Events.EventHandler.ExecuteEvent("OnGameGlobalTimeScale");
    }
  }

  private static void CheckAnimatorPause()
  {
    if (GameGlobalManager._pauseFlag != PauseFlag.none)
      GameGlobalManager._mGlobalAnimatorTimeScale = 0.0f;
    else
      GameGlobalManager._mGlobalAnimatorTimeScale = 1f;
  }

  private static void CheckTimelinePause()
  {
    Dictionary<int, TimelineRegister> timelineRegister = Singleton<CutSceneManager>.instance.GetTimelineRegister();
    if (timelineRegister == null || timelineRegister.Count == 0)
      return;
    bool flag = GameGlobalManager._pauseFlag != 0;
    foreach (KeyValuePair<int, TimelineRegister> keyValuePair in timelineRegister)
    {
      if (keyValuePair.Value.IsPlaying)
      {
        if (flag)
          keyValuePair.Value.PauseTimeline();
        else
          keyValuePair.Value.ResumeTimeline();
      }
    }
  }

  private static void SetAnimatorEnable(PauseFlag flag)
  {
    if (GameGlobalManager._animatorFlag == (GameGlobalManager._animatorFlag | flag))
      return;
    GameGlobalManager._animatorFlag |= flag;
    GameGlobalManager.CheckAnimatorState(flag);
  }

  private static void SetAnimatorDisable(PauseFlag flag)
  {
    if ((GameGlobalManager._animatorFlag & flag) == 0)
      return;
    GameGlobalManager._animatorFlag &= ~flag;
    GameGlobalManager.CheckAnimatorState(flag);
  }

  private static void CheckAnimatorState(PauseFlag flag)
  {
    if (GameGlobalManager._animatorFlag != 0)
      GameGlobalManager.CharacterPause(flag, true);
    else
      GameGlobalManager.CharacterResume(flag, true);
  }

  public static void CharacterPause(PauseFlag flag, bool IgnoreScale = false)
  {
    if (GameGlobalManager._charaFlag != (GameGlobalManager._charaFlag | flag))
    {
      GameGlobalManager._charaFlag |= flag;
      GameGlobalManager.CheckCharacterPause(IgnoreScale);
    }
    GameGlobalManager.CharacterInputPause(flag);
  }

  public static void CharacterResume(PauseFlag flag, bool ResumeIgnoreScale = false)
  {
    if ((GameGlobalManager._charaFlag & flag) != 0)
    {
      GameGlobalManager._charaFlag &= ~flag;
      GameGlobalManager.CheckCharacterPause(ResumeIgnoreScale);
    }
    GameGlobalManager.CharacterInputResume(flag);
  }

  private static void CheckCharacterPause(bool IgnoreScale)
  {
    bool flag = GameGlobalManager._charaFlag != 0;
    foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
    {
      if (characterUnit is SelfUnit selfUnit)
      {
        if (flag)
        {
          selfUnit.BeginDialogue();
          if (IgnoreScale)
            characterUnit.SystemIgnoreGlobalTimeScale = true;
        }
        else
        {
          selfUnit.StopDialogue();
          if (IgnoreScale)
            characterUnit.SystemIgnoreGlobalTimeScale = false;
        }
      }
    }
  }

  public static void CharacterInputPause(PauseFlag flag)
  {
    if (GameGlobalManager._charaInputFlag == (GameGlobalManager._charaInputFlag | flag))
      return;
    GameGlobalManager._charaInputFlag |= flag;
    GameGlobalManager.CheckCharacterInputPause();
  }

  public static void CharacterInputResume(PauseFlag flag)
  {
    if ((GameGlobalManager._charaInputFlag & flag) == 0)
      return;
    GameGlobalManager._charaInputFlag &= ~flag;
    GameGlobalManager.CheckCharacterInputPause();
  }

  private static void CheckCharacterInputPause()
  {
    if (GameGlobalManager._charaInputFlag != 0)
    {
      InputRig.globalInput = false;
    }
    else
    {
      InputRig.globalInput = true;
      InputRig.reset = true;
    }
  }

  public static void EnemyBTForcePause(PauseFlag flag)
  {
    if (GameGlobalManager._enemyFlag != (GameGlobalManager._enemyFlag | flag))
      GameGlobalManager._enemyFlag |= flag;
    GameGlobalManager.CheckEnemyBTPause();
  }

  public static void EnemyBTPause(PauseFlag flag)
  {
    if (GameGlobalManager._enemyFlag == (GameGlobalManager._enemyFlag | flag))
      return;
    GameGlobalManager._enemyFlag |= flag;
    GameGlobalManager.CheckEnemyBTPause();
  }

  public static void EnemyBTResume(PauseFlag flag)
  {
    if ((GameGlobalManager._enemyFlag & flag) == 0)
      return;
    GameGlobalManager._enemyFlag &= ~flag;
    GameGlobalManager.CheckEnemyBTPause();
  }

  private static void CheckEnemyBTPause()
  {
    bool flag = GameGlobalManager._enemyFlag != 0;
    foreach (EnemyUnit enemyUnit in (IEnumerable<EnemyUnit>) Singleton<EnemyManager>.GetInstance().GetAllUnit())
      enemyUnit.beObject?.ChangeAIState(!flag);
  }

  public static bool HasPauseFlag() => GameGlobalManager._pauseFlag != 0;

  public static bool GetCharacterHasFlag() => GameGlobalManager._charaFlag != 0;

  private bool InitialAreaCtrl()
  {
    this._areaCtrl = UnityEngine.Object.FindObjectOfType<AreaCtrl>();
    if (!((UnityEngine.Object) this._areaCtrl == (UnityEngine.Object) null))
      return true;
    Debug.LogError((object) "[BAG BUG]-> dont find AreaCtrl !!!!!!!!!!!!");
    return false;
  }

  public void OnUpdate(float elapseSeconds, float realElapseSeconds)
  {
    using (GameGlobalManager.ApplicationUpdateMark.Auto())
    {
      Action<float> applicationUpdate = GameGlobalManager.s_OnApplicationUpdate;
      if (applicationUpdate != null)
        applicationUpdate(elapseSeconds);
    }
    using (GameGlobalManager.ApplicationLogicUpdateMarker.Auto())
    {
      Action<float> applicationLogicUpdate = GameGlobalManager.s_OnApplicationLogicUpdate;
      if (applicationLogicUpdate == null)
        return;
      applicationLogicUpdate(elapseSeconds);
    }
  }

  public void OnLateUpdate(float elapseSeconds, float realElapseSeconds)
  {
    using (GameGlobalManager.ApplicationLateUpdateMarker.Auto())
    {
      Action<float> applicationLateUpdate = GameGlobalManager.s_OnApplicationLateUpdate;
      if (applicationLateUpdate != null)
        applicationLateUpdate(elapseSeconds);
    }
    using (GameGlobalManager.ApplicationLateUpdateEndMarker.Auto())
    {
      Action<float> applicationLateUpdateEnd = GameGlobalManager.s_OnApplicationLateUpdateEnd;
      if (applicationLateUpdateEnd == null)
        return;
      applicationLateUpdateEnd(elapseSeconds);
    }
  }
}
