// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraChromaticLerp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace TPS.RunTime;

public class CameraChromaticLerp : FloatLerpVolume
{
  private ChromaticAberration blur;

  protected override float Getter()
  {
    this.TryGetBlur();
    return this.blur.intensity.value;
  }

  protected override void Setter(float val)
  {
    this.TryGetBlur();
    this.blur.intensity.value = val;
  }

  private bool TryGetBlur()
  {
    Volume postProcessVolume = Singleton<VolumeManager>.GetInstance().PostProcessVolume;
    if ((Object) postProcessVolume == (Object) null)
      return false;
    postProcessVolume.profile.TryGet<ChromaticAberration>(out this.blur);
    if ((Object) this.blur == (Object) null)
      this.blur = postProcessVolume.profile.Add<ChromaticAberration>();
    return true;
  }

  protected override bool CanStart()
  {
    if (!this.TryGetBlur())
      return false;
    this.blur.active = true;
    this.blur.intensity.overrideState = true;
    return true;
  }

  public override void OnComplete()
  {
    this.blur.active = false;
    this.blur.intensity.overrideState = false;
  }
}
