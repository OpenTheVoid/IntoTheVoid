// Decompiled with JetBrains decompiler
// Type: Frame.Render.WindAnimatorTranslate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.UltimateCharacterController.Game;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace Frame.Render;

public class WindAnimatorTranslate(RenderStateType renderType) : StateBase(renderType)
{
  private CoroutineHandle corHandle;

  public override void OnEnter()
  {
    if (this.corHandle.IsValid)
      Timing.KillCoroutines(this.corHandle);
    int num = ~(1 << LayerMask.NameToLayer("UI") | 1 << LayerMask.NameToLayer("3DUI") | 1 << LayerMask.NameToLayer("WorldMap") | 1 << LayerMask.NameToLayer("TeamView") | 1 << LayerManager.CameraIgnore);
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    if (!(bool) (Object) mainCamera)
      return;
    mainCamera.depth = 0.0f;
    mainCamera.cullingMask = num;
  }
}
