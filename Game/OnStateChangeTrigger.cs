// Decompiled with JetBrains decompiler
// Type: OnStateChangeTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
public abstract class OnStateChangeTrigger : OnChangeTrigger, IModifyState, IReference
{
  protected bool LastState;

  protected virtual bool CurState { get; private set; }

  public virtual void ModifyState()
  {
    if (this.CurState == this.LastState)
      return;
    this.LastState = this.CurState;
    this.OnChange(this.CurState);
  }

  public virtual void Dispose() => ReferencePool.Release((IReference) this);

  public abstract void OnChange(bool curState);

  public virtual void Clear()
  {
    this.LastState = false;
    this.CurState = false;
  }
}
