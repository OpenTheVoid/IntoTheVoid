// Decompiled with JetBrains decompiler
// Type: Frame.Render.StateBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace Frame.Render;

public class StateBase
{
  public RenderStateType renderStateType { get; }

  public StateBase(RenderStateType renderType) => this.renderStateType = renderType;

  public virtual void OnEnter()
  {
  }

  public virtual void OnExit()
  {
  }

  public virtual bool CanEnter() => true;

  public virtual bool CanExit() => true;

  protected void SetMainCameraState(int depth, int cullingMask, bool isOpenPostProcessing)
  {
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    if (!(bool) (Object) mainCamera)
      return;
    mainCamera.depth = (float) depth;
    mainCamera.cullingMask = cullingMask;
    UniversalAdditionalCameraData additionalCameraData = Singleton<CameraManager>.instance._stackCamerUniversal;
    if (!(bool) (Object) additionalCameraData)
      additionalCameraData = mainCamera.GetComponent<UniversalAdditionalCameraData>();
    if (!(bool) (Object) additionalCameraData)
      return;
    additionalCameraData.renderPostProcessing = isOpenPostProcessing;
  }
}
