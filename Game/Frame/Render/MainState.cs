// Decompiled with JetBrains decompiler
// Type: Frame.Render.MainState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Procedure;
using MEC;
using Opsive.UltimateCharacterController.Game;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Map;
using TPSFramework;
using UnityEngine;
using UnityEngine.Rendering.Universal;

using ProcedureBase = GameFramework.Procedure.ProcedureBase;

#nullable disable
namespace Frame.Render;

public class MainState(RenderStateType renderType) : StateBase(renderType)
{
  private CoroutineHandle corHandle;

  public override void OnEnter()
  {
    if (this.corHandle.IsValid)
      Timing.KillCoroutines(this.corHandle);
    int cullingMask = ~(1 << LayerMask.NameToLayer("UI") | 1 << LayerMask.NameToLayer("3DUI") | 1 << LayerMask.NameToLayer("WorldMap") | 1 << LayerMask.NameToLayer("TeamView") | 1 << LayerManager.CameraIgnore);
    Singleton<MapManager>.instance.activeRoom?.ResetLightMap();
    this.SetMainCameraState(0, cullingMask, true);
    CameraManager.EnterBattleCameraMode();
    GameEventInteractBubble.SetCanvasActive(true);
    Singleton<UIGuidManager>.instance.SetActive(true);
    Singleton<URPRenderManager>.GetInstance().CustomCharacterVFXEnable(false);
    Singleton<URPRenderManager>.instance.RealtimeDepthFeatureEnable(false);
  }

  public override void OnExit()
  {
  }

  public override bool CanEnter()
  {
    ProcedureBase currentProcedure = GameEntry.Procedure.CurrentProcedure;
    return currentProcedure is ProcedureCity || currentProcedure is ProcedureBattle;
  }
}
