// Decompiled with JetBrains decompiler
// Type: ContinuousTriggerBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
public abstract class ContinuousTriggerBase : IContinuousTrigger, IModifyState, IReference
{
  public virtual void ModifyState() => this.OnContinuousTrigger();

  public virtual void Dispose() => ReferencePool.Release((IReference) this);

  public void OnContinuousTrigger()
  {
  }

  public void Clear()
  {
  }
}
