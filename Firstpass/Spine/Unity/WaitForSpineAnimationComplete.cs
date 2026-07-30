// Decompiled with JetBrains decompiler
// Type: Spine.Unity.WaitForSpineAnimationComplete
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

public class WaitForSpineAnimationComplete : IEnumerator
{
  private bool m_WasFired;

  public WaitForSpineAnimationComplete(TrackEntry trackEntry) => this.SafeSubscribe(trackEntry);

  private void HandleComplete(TrackEntry trackEntry) => this.m_WasFired = true;

  private void SafeSubscribe(TrackEntry trackEntry)
  {
    if (trackEntry == null)
    {
      Debug.LogWarning((object) "TrackEntry was null. Coroutine will continue immediately.");
      this.m_WasFired = true;
    }
    else
      trackEntry.Complete += new Spine.AnimationState.TrackEntryDelegate(this.HandleComplete);
  }

  public WaitForSpineAnimationComplete NowWaitFor(TrackEntry trackEntry)
  {
    this.SafeSubscribe(trackEntry);
    return this;
  }

  bool IEnumerator.MoveNext()
  {
    if (!this.m_WasFired)
      return true;
    ((IEnumerator) this).Reset();
    return false;
  }

  void IEnumerator.Reset() => this.m_WasFired = false;

  object IEnumerator.Current => (object) null;
}
