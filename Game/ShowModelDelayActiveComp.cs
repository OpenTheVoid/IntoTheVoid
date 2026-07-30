// Decompiled with JetBrains decompiler
// Type: ShowModelDelayActiveComp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using UnityEngine;

#nullable disable
public class ShowModelDelayActiveComp : MonoBehaviour
{
  [SerializeField]
  public float delayTime = 1f;
  private CoroutineHandle _handle;
  private bool hadLaunch;

  private void Awake()
  {
    if (this.hadLaunch)
      return;
    this.gameObject.CustomActive(false);
  }

  public void Launch()
  {
    if (this.hadLaunch)
      Timing.KillCoroutines(this._handle);
    this.hadLaunch = true;
    GameObject go = this.gameObject;
    if ((double) this.delayTime <= 0.0)
    {
      if (!((UnityEngine.Object) go != (UnityEngine.Object) null))
        return;
      go.CustomActive(true);
    }
    else
      this._handle = Timing.CallDelayed(this.delayTime, (Action) (() =>
      {
        if (!((UnityEngine.Object) go != (UnityEngine.Object) null))
          return;
        go.CustomActive(true);
      }), this.gameObject);
  }

  public void Stop()
  {
    Timing.KillCoroutines(this._handle);
    this.hadLaunch = false;
    if (!((UnityEngine.Object) this.gameObject != (UnityEngine.Object) null))
      return;
    this.gameObject.CustomActive(false);
  }

  private void OnDisable()
  {
    Timing.KillCoroutines(this._handle);
    this.hadLaunch = false;
  }

  private void OnDestroy()
  {
    Timing.KillCoroutines(this._handle);
    this.hadLaunch = false;
  }
}
