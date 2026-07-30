// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LiftGammaGainGammaLerp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace TPS.RunTime;

public class LiftGammaGainGammaLerp : Vector4LerpVolume
{
  private PriorityVector4 data;

  public override void TakeEffect()
  {
    base.TakeEffect();
    this.InitGamma();
  }

  protected override Vector4 Getter() => this.data.value;

  protected override void Setter(Vector4 val) => this.data.value = val;

  public override void OnComplete() => this.UnInitGamma();

  protected override void OnKill() => this.UnInitGamma();

  private void InitGamma()
  {
    VolumeManager instance = Singleton<VolumeManager>.GetInstance();
    if (!instance.HasEffectComponent<LiftGammaGain>())
      return;
    if (this.data != null)
    {
      LiftGammaGain effectComponent = instance.GetEffectComponent<LiftGammaGain>();
      this.data.value = effectComponent != null ? effectComponent.gamma.value : Vector4.zero;
    }
    else
    {
      PriorityVector4 priorityVector4 = new PriorityVector4();
      priorityVector4.priority = this.Priority;
      LiftGammaGain effectComponent = instance.GetEffectComponent<LiftGammaGain>();
      priorityVector4.value = effectComponent != null ? effectComponent.gamma.value : Vector4.zero;
      this.data = priorityVector4;
      instance.AddLiftGammaGain(this.data);
    }
  }

  private void UnInitGamma()
  {
    if (this.data == null)
      return;
    Singleton<VolumeManager>.GetInstance().RemoveLiftGammaGain(this.data);
    this.data = (PriorityVector4) null;
  }
}
