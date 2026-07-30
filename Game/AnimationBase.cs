// Decompiled with JetBrains decompiler
// Type: AnimationBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public abstract class AnimationBase : MonoBehaviour, IAnimation
{
  private Action<string> _onStart;
  private Action<string> _onEnd;

  protected void OnStart(string clipName)
  {
    try
    {
      if (this._onStart == null)
        return;
      this._onStart(clipName);
    }
    catch (Exception ex)
    {
      LogManager.LogError(ex.Message);
    }
  }

  protected void OnEnd(string clipName)
  {
    try
    {
      if (this._onEnd == null)
        return;
      this._onEnd(clipName);
    }
    catch (Exception ex)
    {
      LogManager.LogError(ex.Message);
    }
  }

  protected virtual void OnDestroy() => this.Dispose();

  public IAnimation OnStart(Action<string> onStart)
  {
    this._onStart += onStart;
    return (IAnimation) this;
  }

  public IAnimation OnEnd(Action<string> onEnd)
  {
    this._onEnd += onEnd;
    return (IAnimation) this;
  }

  public void Dispose()
  {
    this._onEnd = (Action<string>) null;
    this._onStart = (Action<string>) null;
  }

  public abstract IAnimation Play(string clipName);

  public abstract IAnimation Stop(string clipName);
}
