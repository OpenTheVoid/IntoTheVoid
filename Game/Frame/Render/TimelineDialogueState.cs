// Decompiled with JetBrains decompiler
// Type: Frame.Render.TimelineDialogueState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.UI.SystemUI;
using Opsive.UltimateCharacterController.Game;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace Frame.Render;

public class TimelineDialogueState(RenderStateType renderType) : MainState(renderType)
{
  public override void OnEnter()
  {
    Camera currentMapCamera = UILevelManager.GetCurrentMapCamera();
    if ((bool) (Object) currentMapCamera)
    {
      currentMapCamera.depth = 0.0f;
      currentMapCamera.cullingMask = 0;
      UniversalAdditionalCameraData component = currentMapCamera.GetComponent<UniversalAdditionalCameraData>();
      if ((bool) (Object) component)
        component.renderPostProcessing = false;
    }
    base.OnEnter();
  }

  public override void OnExit()
  {
    Camera currentMapCamera = UILevelManager.GetCurrentMapCamera();
    if ((bool) (Object) currentMapCamera)
    {
      currentMapCamera.depth = 0.0f;
      currentMapCamera.cullingMask = 1 << LayerManager.WorldMap;
      UniversalAdditionalCameraData component = currentMapCamera.GetComponent<UniversalAdditionalCameraData>();
      if ((bool) (Object) component)
        component.renderPostProcessing = true;
    }
    base.OnExit();
  }

  public override bool CanExit() => !Singleton<PlotManager>.instance.IsPlotMode;
}
