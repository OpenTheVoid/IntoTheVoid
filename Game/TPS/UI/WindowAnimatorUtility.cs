// Decompiled with JetBrains decompiler
// Type: TPS.UI.WindowAnimatorUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.UI;

public class WindowAnimatorUtility
{
  public const string OpenStep1EventFunName = "OpenStep1FunName";
  public const string OpenStep2EventFunName = "OpenStep2FunName";
  public const string OpenStep3EventFunName = "OpenStep3FunName";

  public static void AddConfigEvent(AnimationClip clip, string eventName, float eventTime)
  {
    foreach (AnimationEvent animationEvent in clip.events)
    {
      if (animationEvent.functionName == eventName)
      {
        animationEvent.time = Mathf.Min(eventTime, clip.length);
        return;
      }
    }
    AnimationEvent evt = new AnimationEvent()
    {
      functionName = eventName,
      time = eventTime
    };
    clip.AddEvent(evt);
  }

  public static AnimationClip GetClip(string clipName, AnimationClip[] clips)
  {
    foreach (AnimationClip clip in clips)
    {
      if (clip.name.Equals(clipName))
        return clip;
    }
    return (AnimationClip) null;
  }
}
