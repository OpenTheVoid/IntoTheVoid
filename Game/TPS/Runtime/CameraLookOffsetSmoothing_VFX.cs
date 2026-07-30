// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraLookOffsetSmoothing_VFX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CameraLookOffsetSmoothing_VFX : FloatLerpEffectComponent
{
  private ThirdPerson mViewType;

  public override bool CanStart(GameObject ownerObj)
  {
    if (!base.CanStart(ownerObj))
      return false;
    this.mViewType = (ThirdPerson) Singleton<CameraManager>.instance.CameraController.ActiveViewType;
    return this.mViewType != null;
  }

  public override float Getter() => this.mViewType.LookOffsetSmoothing;

  public override void Setter(float val) => this.mViewType.LookOffsetSmoothing = val;

  public override void Enter(GameObject ownerObj)
  {
  }

  public override void Exit(GameObject ownerObj)
  {
  }
}
