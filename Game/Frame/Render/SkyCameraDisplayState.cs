// Decompiled with JetBrains decompiler
// Type: Frame.Render.SkyCameraDisplayState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace Frame.Render;

public class SkyCameraDisplayState(RenderStateType renderType) : StateBase(renderType)
{
  private LayerMask beforeChangedMask;

  public override void OnEnter()
  {
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    if (!(bool) (Object) mainCamera)
      return;
    this.beforeChangedMask = mainCamera.GetComponent<UniversalAdditionalCameraData>().volumeLayerMask;
    mainCamera.clearFlags = CameraClearFlags.Nothing;
    mainCamera.cullingMask = 0;
  }

  public override void OnExit()
  {
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    if (!(bool) (Object) mainCamera)
      return;
    mainCamera.GetComponent<UniversalAdditionalCameraData>();
    mainCamera.clearFlags = CameraClearFlags.Skybox;
  }
}
