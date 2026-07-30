// Decompiled with JetBrains decompiler
// Type: Frame.Render.FightingState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Procedure;
using Opsive.UltimateCharacterController.Game;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

using ProcedureBase = GameFramework.Procedure.ProcedureBase;

#nullable disable
namespace Frame.Render;

public class FightingState(RenderStateType renderType) : StateBase(renderType)
{
  public override void OnEnter()
  {
    CameraManager.EnterBattleCameraMode();
    Singleton<URPRenderManager>.GetInstance().CustomPostFeatureEnable(true);
    Volume volume = Singleton<CutSceneManager>.instance.Volume;
    if ((bool) (Object) volume)
    {
      Volume component1 = volume.GetComponent<Volume>();
      if ((bool) (Object) component1 && (bool) (Object) component1.profile)
      {
        HalfTone component2;
        if (component1.profile.TryGet<HalfTone>(out component2))
          component2.active = false;
        RadialBlur component3;
        if (component1.profile.TryGet<RadialBlur>(out component3))
          component3.active = false;
      }
    }
    this.SetMainCameraState(0, ~(1 << LayerMask.NameToLayer("UI") | 1 << LayerMask.NameToLayer("3DUI") | 1 << LayerManager.CameraIgnore), true);
  }

  public override bool CanEnter()
  {
    ProcedureBase currentProcedure = GameEntry.Procedure.CurrentProcedure;
    return currentProcedure is ProcedureBattle || currentProcedure is ProcedureBattleTest;
  }
}
