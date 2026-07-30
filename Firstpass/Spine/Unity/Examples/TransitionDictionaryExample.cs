// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.TransitionDictionaryExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public sealed class TransitionDictionaryExample : MonoBehaviour
{
  [SerializeField]
  private List<TransitionDictionaryExample.SerializedEntry> transitions = new List<TransitionDictionaryExample.SerializedEntry>();
  private readonly Dictionary<AnimationStateData.AnimationPair, Spine.Animation> dictionary = new Dictionary<AnimationStateData.AnimationPair, Spine.Animation>();

  private void Start()
  {
    this.dictionary.Clear();
    foreach (TransitionDictionaryExample.SerializedEntry transition in this.transitions)
      this.dictionary.Add(new AnimationStateData.AnimationPair(transition.from.Animation, transition.to.Animation), transition.transition.Animation);
  }

  public Spine.Animation GetTransition(Spine.Animation from, Spine.Animation to)
  {
    Spine.Animation transition;
    this.dictionary.TryGetValue(new AnimationStateData.AnimationPair(from, to), out transition);
    return transition;
  }

  [Serializable]
  public struct SerializedEntry
  {
    public AnimationReferenceAsset from;
    public AnimationReferenceAsset to;
    public AnimationReferenceAsset transition;
  }
}
