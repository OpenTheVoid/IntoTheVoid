// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Utility.AnimationEventTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Utility;

[Serializable]
public class AnimationEventTrigger
{
  [SerializeField]
  private bool m_WaitForAnimationEvent;
  [Tooltip("The amount of time it takes to trigger the event if not using an animation event.")]
  [SerializeField]
  private float m_Duration;

  public bool WaitForAnimationEvent
  {
    get => false;
    set => this.m_WaitForAnimationEvent = value;
  }

  public float Duration
  {
    get => 0.0f;
    set => this.m_Duration = value;
  }

  public AnimationEventTrigger()
  {
  }

  public AnimationEventTrigger(bool waitForAnimationEvent, float duration)
  {
    this.m_Duration = duration;
  }
}
