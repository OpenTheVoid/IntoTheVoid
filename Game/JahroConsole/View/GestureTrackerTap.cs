// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.GestureTrackerTap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace JahroConsole.View;

internal class GestureTrackerTap : MonoBehaviour
{
  public const int TAP_COUNT_LAUNCH = 4;
  public const float TAPS_DELTA = 0.5f;
  private int _tapCount;
  private float _prevTapTimestemp;
  public Action OnTapsTracked = (Action) (() => { });

  private void Update()
  {
    if (Input.touches.Length == 0)
      return;
    Touch touch = Input.GetTouch(0);
    if (touch.phase != TouchPhase.Ended || (double) touch.position.y <= (double) Screen.height * 0.75)
      return;
    if ((double) Time.realtimeSinceStartup - (double) this._prevTapTimestemp < 0.5)
    {
      ++this._tapCount;
      if (this._tapCount == 4)
        this.OnTapsTracked();
    }
    else
      this._tapCount = 1;
    this._prevTapTimestemp = Time.realtimeSinceStartup;
  }
}
