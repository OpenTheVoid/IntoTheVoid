// Decompiled with JetBrains decompiler
// Type: PickScaleListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public class PickScaleListener : MonoBehaviour
{
  private Touch oldTouch1;
  private Touch oldTouch2;
  private Action<float> touchEvent;

  public void Init(Action<float> act)
  {
    this.touchEvent = (Action<float>) null;
    this.touchEvent = act;
  }

  public void Dispose() => this.touchEvent = (Action<float>) null;

  private void Update()
  {
    if (!Application.isMobilePlatform || this.touchEvent == null || Input.touchCount <= 1)
      return;
    Touch touch1 = Input.GetTouch(0);
    Touch touch2 = Input.GetTouch(1);
    if (touch2.phase == TouchPhase.Began)
    {
      this.oldTouch2 = touch2;
      this.oldTouch1 = touch1;
    }
    else
    {
      float num1 = Vector2.Distance(this.oldTouch1.position, this.oldTouch2.position);
      float num2 = Vector2.Distance(touch1.position, touch2.position) - num1;
      Action<float> touchEvent = this.touchEvent;
      if (touchEvent != null)
        touchEvent(num2);
      this.oldTouch1 = touch1;
      this.oldTouch2 = touch2;
    }
  }

  private void OnDestroy() => this.Dispose();
}
