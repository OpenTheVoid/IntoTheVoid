// Decompiled with JetBrains decompiler
// Type: OneTimeTriggerBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
public abstract class OneTimeTriggerBase : IOneTimeTrigger, IModifyState, IReference
{
  public bool CanTrigger { get; set; }

  protected bool trigger { get; private set; }

  public virtual void ModifyState()
  {
    if (this.trigger || !this.CanTrigger)
      return;
    this.OnTrigger();
    this.trigger = true;
  }

  public virtual void Dispose() => ReferencePool.Release((IReference) this);

  public void OnTrigger()
  {
  }

  public void Clear()
  {
    this.CanTrigger = false;
    this.trigger = false;
  }
}
