// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraMotionBlurLerp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime.GameEvent;
using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace TPS.RunTime;

public class CameraMotionBlurLerp : FloatLerpVolume
{
  public int Priority;
  private PriorityFloat data;

  protected override bool CanStart()
  {
    return QualityManager.EffectLevel > EffectLevel.Low && !Application.isMobilePlatform && base.CanStart();
  }

  public override void TakeEffect()
  {
    base.TakeEffect();
    this.InitMotionBlur();
  }

  protected override float Getter() => this.data == null ? 0.0f : this.data.value;

  protected override void Setter(float val)
  {
    if (this.data == null)
      return;
    this.data.value = val;
  }

  public override void OnComplete() => this.UnInit();

  protected override void OnKill() => this.UnInit();

  private void InitMotionBlur()
  {
    VolumeManager instance = Singleton<VolumeManager>.GetInstance();
    if (!instance.HasEffectComponent<MotionBlur>())
      return;
    if (this.data != null)
    {
      MotionBlur effectComponent = instance.GetEffectComponent<MotionBlur>();
      this.data.value = effectComponent != null ? effectComponent.intensity.value : 0.0f;
    }
    else
    {
      this.data = ReferencePool.Acquire<PriorityFloat>();
      MotionBlur effectComponent = instance.GetEffectComponent<MotionBlur>();
      this.data.value = effectComponent != null ? effectComponent.intensity.value : 0.0f;
      this.data.priority = this.Priority;
      instance.AddMotionBlur(this.data);
    }
  }

  private void UnInit()
  {
    if (this.data == null)
      return;
    PriorityFloat data = this.data;
    if (data != null)
      ((IReference) data).Release();
    Singleton<VolumeManager>.instance.RemoveMotionBlur(this.data);
    this.data = (PriorityFloat) null;
  }
}
