// Decompiled with JetBrains decompiler
// Type: PlotManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using MEC;
using MyInk;
using Opsive.Shared.Events;
using Protos;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime;
using TPS.RunTime.Level;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
public class PlotManager : Singleton<PlotManager>
{
  private int[] startFungIDs;
  private int[] endFungIDs;
  private int[] startCutsceneIDs;
  private int[] battleCutsceneIDs;
  private int m_LevelID;
  private Action PassCallBack;

  public bool IsPlotMode { get; private set; }

  public void PlotBlock()
  {
    if (!this.IsPlotMode)
      return;
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.PlotWindow);
  }

  public void PlotResume()
  {
    if (!this.IsPlotMode || !GameEntry.Lua.NewWindowIsOpen(LuaWindowConfig.PlotWindow))
      return;
    GameEntry.Lua.RecycleUIWindow(LuaWindowConfig.PlotWindow);
  }

  public void EnterPlotLevel(LevelSht levelSht, Action PassEvent = null)
  {
    this.IsPlotMode = true;
    this.startFungIDs = levelSht.StartFunGus;
    this.endFungIDs = levelSht.EndFunGus;
    this.startCutsceneIDs = levelSht.StartCutscene;
    this.battleCutsceneIDs = levelSht.BattleCutscenes;
    this.m_LevelID = levelSht.ID;
    this.PassCallBack = PassEvent;
    Singleton<AudioManager>.instance.StopBGM();
    this.PlayInitialCutscene();
  }

  private void PlayInitialCutscene()
  {
    int initialCutScene = LevelParameterData.GetInitialCutScene();
    if (initialCutScene != 0)
      Singleton<CutSceneManager>.GetInstance().LoadCutScene(initialCutScene, (Action) (() => this.SetLock(false)), (Action) (() =>
      {
        this.SetLock(true);
        this.ContinueDialogue(0, true);
      }));
    else
      this.ContinueDialogue(0, true);
  }

  private void StartDialogue(int index)
  {
    if (this.startFungIDs.Length > index && this.startFungIDs[index] != 0)
    {
      FungusSht fungusSht = Singleton<ExcelDataLoader>.instance.Get<FungusSht>(this.startFungIDs[index]);
      if (fungusSht == null)
        this.ContinueDialogue(index + 1, true);
      else
        MonoSingleton<DialogueManager>.Instance.EnterDialogue(fungusSht, (Action) (() => this.ContinueDialogue(index + 1, true)));
    }
    else
      this.ContinueCutCamera(0, true);
  }

  private void StartCutscene(int index)
  {
    if (this.startCutsceneIDs.Length > index && this.startCutsceneIDs[index] != 0)
      Singleton<CutSceneManager>.GetInstance().LoadCutScene(this.startCutsceneIDs[index], (Action) (() => this.SetLock(false)), (Action) (() =>
      {
        this.SetLock(true);
        this.ContinueCutCamera(index + 1, true);
      }));
    else
      this.ContinueDialogue(0, false);
  }

  private void EndDialogue(int index)
  {
    if (this.endFungIDs.Length > index && this.endFungIDs[index] != 0)
    {
      FungusSht fungusSht = Singleton<ExcelDataLoader>.instance.Get<FungusSht>(this.endFungIDs[index]);
      if (fungusSht == null)
        this.ContinueDialogue(index + 1, false);
      else
        MonoSingleton<DialogueManager>.Instance.EnterDialogue(fungusSht, (Action) (() => this.ContinueDialogue(index + 1, false)));
    }
    else
      this.ContinueCutCamera(0, false);
  }

  private void EndCutscene()
  {
    int endCutScene = LevelParameterData.GetEndCutScene();
    if (endCutScene != 0)
      Singleton<CutSceneManager>.GetInstance().LoadCutScene(endCutScene, (Action) (() => this.SetLock(false)), (Action) (() =>
      {
        this.SetLock(true);
        this.ExitedEvent();
      }));
    else
      this.ExitedEvent();
  }

  private void ContinueDialogue(int index, bool bStart)
  {
    Timing.CallDelayed(0.0f, (Action) (() =>
    {
      if (bStart)
        this.StartDialogue(index);
      else
        this.EndDialogue(index);
    }));
  }

  private void ContinueCutCamera(int index, bool bStart)
  {
    if (bStart)
      this.StartCutscene(index);
    else
      this.EndCutscene();
  }

  private void ExitedEvent()
  {
    Singleton<AudioManager>.instance.StopAMB();
    if (!(GameEntry.Procedure.CurrentProcedure is ProcedureBattle))
    {
      Singleton<AudioManager>.GetInstance().PlayBGM(61250220);
      Singleton<AudioManager>.GetInstance().PlayAMB(61255092);
    }
    if (LuaCSharpBridgeUtil.GetEnterFightPort() != "MemoryEnter")
      NetworkManager.SendProtoMessage((IMessage) new SettleDataRequest()
      {
        LevelClear = true,
        LevelID = this.m_LevelID,
        CityID = Singleton<LevelManager>.instance.chapterID
      });
    Action passCallBack = this.PassCallBack;
    if (passCallBack != null)
      passCallBack();
    this.PassCallBack = (Action) null;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("Any_FinishLevel", Singleton<LevelManager>.GetInstance().levelID, 0, 0, 0, 0);
    Singleton<LevelManager>.instance.PlotLevelEnd();
    if (LuaCSharpBridgeUtil.GetEnterFightPort() != "MemoryEnter")
    {
      LevelSht levelSht = Singleton<ExcelDataLoader>.GetInstance().Get<LevelSht>(this.m_LevelID);
      if (levelSht.WinContinue == LevelContinue.WinToHome)
        Singleton<LevelManager>.instance.EnterNewLevel(LevelManager.MainLevelID, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (PetItemData) null);
      else if (levelSht.WinContinue == LevelContinue.WinToMap)
      {
        GameEntry.Lua.OpenUIWindow(LuaWindowConfig.LevelWindow);
        GameEntry.Lua.CloseUIWindow(LuaWindowConfig.PlotWindow);
      }
      else
      {
        GameEntry.Lua.CloseUIWindow(LuaWindowConfig.PlotWindow);
        LogManager.LogError($"剧情关卡不支持其他类型 WinContinue={levelSht.WinContinue},levelID={this.m_LevelID}");
      }
    }
    else
      GameEntry.Lua.CloseUIWindow(LuaWindowConfig.PlotWindow);
    this.IsPlotMode = false;
  }

  private void SetLock(bool show)
  {
    GameEntry.Lua.Get2DUICanvas().gameObject.CustomActive(show);
    Camera mapCamera = LuaCSharpBridgeUtil.GetMapCamera();
    if ((bool) (UnityEngine.Object) mapCamera)
      mapCamera.enabled = show;
    Camera mainCamera = Singleton<UICameraManager>.instance.MainCamera;
    if ((bool) (UnityEngine.Object) mainCamera)
      mainCamera.enabled = show;
    if (show)
      this.PlotResume();
    else
      this.PlotBlock();
  }
}
