// Decompiled with JetBrains decompiler
// Type: Frame.Render.RenderMachineMgr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace Frame.Render;

public class RenderMachineMgr
{
  private static readonly PrefabLightmapData[] lightMaps = new PrefabLightmapData[13];
  private static Dictionary<RenderStateType, StateBase> stateDict;
  public static StateBase lastState;
  public static StateBase activeState;
  public static StateBase nextState;
  public static GameObject activeVolume;

  static RenderMachineMgr() => RenderMachineMgr.InitialState();

  private static void InitialState()
  {
    RenderMachineMgr.stateDict = new Dictionary<RenderStateType, StateBase>(13)
    {
      [RenderStateType.MainState] = (StateBase) new MainState(RenderStateType.MainState),
      [RenderStateType.WindowState] = (StateBase) new WindowState(RenderStateType.WindowState),
      [RenderStateType.TeamChooseState] = (StateBase) new TeamChooseState(RenderStateType.TeamChooseState),
      [RenderStateType.MapState] = (StateBase) new MapState(RenderStateType.MapState),
      [RenderStateType.FightingState] = (StateBase) new FightingState(RenderStateType.FightingState),
      [RenderStateType.JustPanelState] = (StateBase) new JustPanelState(RenderStateType.JustPanelState),
      [RenderStateType.FightEndState] = (StateBase) new FightEndState(RenderStateType.FightEndState),
      [RenderStateType.SkyCameraDisplayState] = (StateBase) new SkyCameraDisplayState(RenderStateType.SkyCameraDisplayState),
      [RenderStateType.CraftState] = (StateBase) new CraftState(RenderStateType.CraftState),
      [RenderStateType.WeaponRackState] = (StateBase) new WeaponRackState(RenderStateType.WeaponRackState),
      [RenderStateType.WindAnimatorTranslate] = (StateBase) new WindAnimatorTranslate(RenderStateType.WindAnimatorTranslate),
      [RenderStateType.FullDialogue] = (StateBase) new FullDialogueState(RenderStateType.FullDialogue),
      [RenderStateType.TimelineDialogue] = (StateBase) new TimelineDialogueState(RenderStateType.TimelineDialogue),
      [RenderStateType.ShopDisplayState] = (StateBase) new ShopDisplayState(RenderStateType.ShopDisplayState)
    };
  }

  public static void EnterState(RenderStateType stateType)
  {
    StateBase state;
    if (!RenderMachineMgr.stateDict.TryGetValue(stateType, out state))
      return;
    RenderMachineMgr.PrepareToNewState(state);
  }

  public static void EnterState(StateBase state) => RenderMachineMgr.PrepareToNewState(state);

  private static void PrepareToNewState(StateBase state)
  {
    if (state.Equals((object) RenderMachineMgr.activeState))
      return;
    StateBase activeState = RenderMachineMgr.activeState;
    if ((activeState != null ? (activeState.CanExit() ? 1 : 0) : 1) == 0 || !state.CanEnter())
      return;
    RenderMachineMgr.nextState = state;
    RenderMachineMgr.lastState = RenderMachineMgr.activeState;
    RenderMachineMgr.activeState?.OnExit();
    state.OnEnter();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<StateBase, StateBase>("RenderStateChange", state, RenderMachineMgr.lastState);
    RenderMachineMgr.activeState = state;
  }

  public static void RegisterLightMap(LightMapType lightType, PrefabLightmapData mapData)
  {
    if (!(bool) (Object) mapData)
      return;
    RenderStateType index = RenderMachineMgr.LightMapType2RenderState(lightType);
    if (index >= RenderStateType.TimelineDialogue)
      return;
    int num = (Object) RenderMachineMgr.lightMaps[(int) index] != (Object) null ? 1 : 0;
    RenderMachineMgr.lightMaps[(int) index] = mapData;
  }

  public static void SetPrefabLightMapData(RenderStateType stateType)
  {
    PrefabLightmapData lightMap = RenderMachineMgr.lightMaps[(int) stateType];
    if ((Object) lightMap == (Object) null)
      return;
    lightMap.ReActive();
  }

  public static RenderStateType LightMapType2RenderState(LightMapType lightMapType)
  {
    switch (lightMapType)
    {
      case LightMapType.MainType:
        return RenderStateType.MainState;
      case LightMapType.TeamChooseType:
        return RenderStateType.TeamChooseState;
      case LightMapType.MapType:
        return RenderStateType.MapState;
      case LightMapType.ShopDisplayType:
        return RenderStateType.ShopDisplayState;
      default:
        return RenderStateType.TimelineDialogue;
    }
  }

  public static bool IsMaskCamera(RenderStateType stateType)
  {
    switch (stateType)
    {
      case RenderStateType.MainState:
      case RenderStateType.FightingState:
      case RenderStateType.FightEndState:
      case RenderStateType.JustPanelState:
      case RenderStateType.WindAnimatorTranslate:
      case RenderStateType.TimelineDialogue:
        return true;
      default:
        return false;
    }
  }

  public static void SetCityGlobalVolumeState(bool isActive)
  {
    if (!((Object) Singleton<CutSceneManager>.instance.Volume != (Object) null))
      return;
    Singleton<CutSceneManager>.instance.Volume.gameObject.CustomActive(isActive);
  }
}
