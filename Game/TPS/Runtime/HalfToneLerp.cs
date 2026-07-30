// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.HalfToneLerp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class HalfToneLerp : Vector2LerpVolume
{
  public HalfTone.PostTypes Mode;
  private PriorityHalfTone data;

  public override void TakeEffect()
  {
    base.TakeEffect();
    this.Init();
  }

  protected override Vector2 Getter() => this.data.value;

  protected override void Setter(Vector2 val) => this.data.value = val;

  public override void OnComplete() => this.UnInit();

  protected override void OnKill() => this.UnInit();

  private void Init()
  {
    VolumeManager instance = Singleton<VolumeManager>.GetInstance();
    HalfTone effectComponent = instance.GetEffectComponent<HalfTone>();
    if ((Object) effectComponent == (Object) null)
      return;
    if (this.data != null)
    {
      this.data.value = new Vector2(effectComponent.radius.value, effectComponent.speed.value);
    }
    else
    {
      PriorityHalfTone priorityHalfTone = new PriorityHalfTone();
      priorityHalfTone.priority = this.Priority;
      priorityHalfTone.mode = this.Mode;
      priorityHalfTone.value = new Vector2(effectComponent.radius.value, effectComponent.speed.value);
      this.data = priorityHalfTone;
      instance.AddHalfTone(this.data);
    }
  }

  private void UnInit()
  {
    if (this.data == null)
      return;
    Singleton<VolumeManager>.GetInstance().RemoveHalfTone(this.data);
    this.data = (PriorityHalfTone) null;
  }
}
