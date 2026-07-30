// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraLensDistortion_VFX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace TPS.RunTime;

public class CameraLensDistortion_VFX : FloatLerpEffectComponent
{
  private LensDistortion distortion;
  private bool _isReplacing;

  public override float Getter()
  {
    this.TryGetDistortion();
    return this.distortion.intensity.value;
  }

  public override void Setter(float val)
  {
    if ((Object) this.distortion == (Object) null)
      this.TryGetDistortion();
    this.distortion.intensity.value = val;
  }

  private bool TryGetDistortion()
  {
    if ((Object) this.distortion != (Object) null)
      return true;
    Volume postProcessVolume = Singleton<VolumeManager>.GetInstance().PostProcessVolume;
    if ((Object) postProcessVolume == (Object) null)
      return false;
    postProcessVolume.profile.TryGet<LensDistortion>(out this.distortion);
    if (!((Object) this.distortion == (Object) null))
      return true;
    this.distortion = postProcessVolume.profile.Add<LensDistortion>();
    return true;
  }

  public override bool CanStart(GameObject ownerObj)
  {
    if (!base.CanStart(ownerObj) || !this.TryGetDistortion())
      return false;
    this.distortion.active = true;
    this.distortion.intensity.overrideState = true;
    this.distortion.intensity.value = this.Getter();
    return true;
  }

  public override void OnComplete(GameObject ownerObj)
  {
    if ((Object) this.distortion == (Object) null)
      return;
    this.distortion.active = false;
    this.distortion.intensity.overrideState = false;
  }

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    this._isReplacing = true;
    base.TakeEffect(ownerObj, speed);
    this._isReplacing = false;
  }

  public override void OnKill(GameObject ownerObj)
  {
    if (this._isReplacing || (Object) this.distortion == (Object) null)
      return;
    this.distortion.active = false;
    this.distortion.intensity.overrideState = false;
  }

  public override void Enter(GameObject ownerObj)
  {
  }

  public override void Exit(GameObject ownerObj)
  {
  }
}
