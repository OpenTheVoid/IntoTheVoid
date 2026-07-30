// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Playables.SpinePlayableHandleBase
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Playables;

public abstract class SpinePlayableHandleBase : MonoBehaviour
{
  public abstract SkeletonData SkeletonData { get; }

  public abstract Skeleton Skeleton { get; }

  public event SpineEventDelegate AnimationEvents;

  public virtual void HandleEvents(ExposedList<Spine.Event> eventBuffer)
  {
    if (eventBuffer == null || this.AnimationEvents == null)
      return;
    int index = 0;
    for (int count = eventBuffer.Count; index < count; ++index)
      this.AnimationEvents(eventBuffer.Items[index]);
  }
}
