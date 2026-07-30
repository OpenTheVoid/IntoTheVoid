// Decompiled with JetBrains decompiler
// Type: AnimationMonoEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public class AnimationMonoEvent : MonoBehaviour
{
  public Action Event;
  public Action OverEvent;

  public void StartEvent()
  {
    Action action = this.Event;
    if (action == null)
      return;
    action();
  }

  public void EndEvent()
  {
    Action overEvent = this.OverEvent;
    if (overEvent == null)
      return;
    overEvent();
  }
}
