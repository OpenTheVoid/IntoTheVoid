// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.UIObject3DTimer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace UI.ThreeDimensional;

public static class UIObject3DTimer
{
  private static UIObject3DTimerComponent _timerComponent;

  private static UIObject3DTimerComponent timerComponent
  {
    get
    {
      if ((UnityEngine.Object) UIObject3DTimer._timerComponent == (UnityEngine.Object) null)
      {
        UIObject3DTimer._timerComponent = UnityEngine.Object.FindObjectOfType<UIObject3DTimerComponent>();
        if ((UnityEngine.Object) UIObject3DTimer._timerComponent == (UnityEngine.Object) null && !UIObject3DTimer.IsQuitting)
        {
          GameObject target = new GameObject(nameof (UIObject3DTimer));
          UIObject3DTimer._timerComponent = target.AddComponent<UIObject3DTimerComponent>();
          UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target);
        }
      }
      return UIObject3DTimer._timerComponent;
    }
  }

  public static bool IsFirstFrame => Time.frameCount <= 1;

  private static bool IsQuitting { get; set; }

  [RuntimeInitializeOnLoadMethod]
  public static void OnLoad()
  {
    Application.quitting += (Action) (() => UIObject3DTimer.IsQuitting = true);
  }

  public static WaitForSecondsRealtime GetWaitForSecondsRealtimeInstruction(float seconds)
  {
    return new WaitForSecondsRealtime(seconds);
  }

  public static WaitForSeconds GetWaitForSecondsInstruction(float seconds)
  {
    return new WaitForSeconds(seconds);
  }

  private static void EditorUpdate()
  {
  }

  public static void DelayedCall(
    float delay,
    Action action,
    MonoBehaviour actionTarget,
    bool forceEvenIfObjectIsInactive = false)
  {
    if (!Application.isPlaying || !((UnityEngine.Object) UIObject3DTimer.timerComponent != (UnityEngine.Object) null))
      return;
    UIObject3DTimer.timerComponent.DelayedCall(delay, action, actionTarget, forceEvenIfObjectIsInactive);
  }

  public static void AtEndOfFrame(
    Action action,
    MonoBehaviour actionTarget,
    bool forceEvenIfObjectIsInactive = false)
  {
    UIObject3DTimer.DelayedCall(0.0f, action, actionTarget, forceEvenIfObjectIsInactive);
  }

  public static void ClearAllEvent()
  {
    if (!Application.isPlaying || !((UnityEngine.Object) UIObject3DTimer.timerComponent != (UnityEngine.Object) null))
      return;
    UIObject3DTimer.timerComponent.ClearAllActions();
  }
}
