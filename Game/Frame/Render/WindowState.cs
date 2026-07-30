// Decompiled with JetBrains decompiler
// Type: Frame.Render.WindowState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Procedure;
using TPS.RunTime;
using TPSFramework;
using UnityEngine.Rendering.Universal;

using ProcedureBase = GameFramework.Procedure.ProcedureBase;

#nullable disable
namespace Frame.Render;

public class WindowState(RenderStateType renderType) : StateBase(renderType)
{
  public override void OnEnter()
  {
    this.SetMainCameraState(0, 0, false);
    Singleton<URPRenderManager>.instance.RealtimeDepthFeatureEnable(true);
  }

  public override bool CanEnter()
  {
    if (RenderMachineMgr.activeState is TeamChooseState)
      return false;
    ProcedureBase currentProcedure = GameEntry.Procedure.CurrentProcedure;
    return currentProcedure is ProcedureCity || currentProcedure is ProcedureBattle;
  }
}
