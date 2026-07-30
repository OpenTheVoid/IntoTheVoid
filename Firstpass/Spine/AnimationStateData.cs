// Decompiled with JetBrains decompiler
// Type: Spine.AnimationStateData
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Spine;

public class AnimationStateData
{
  internal SkeletonData skeletonData;
  private readonly Dictionary<AnimationStateData.AnimationPair, float> animationToMixTime = new Dictionary<AnimationStateData.AnimationPair, float>((IEqualityComparer<AnimationStateData.AnimationPair>) AnimationStateData.AnimationPairComparer.Instance);
  internal float defaultMix;

  public SkeletonData SkeletonData => this.skeletonData;

  public float DefaultMix
  {
    get => this.defaultMix;
    set => this.defaultMix = value;
  }

  public AnimationStateData(SkeletonData skeletonData)
  {
    this.skeletonData = skeletonData != null ? skeletonData : throw new ArgumentException("skeletonData cannot be null.", nameof (skeletonData));
  }

  public void SetMix(string fromName, string toName, float duration)
  {
    this.SetMix(this.skeletonData.FindAnimation(fromName) ?? throw new ArgumentException("Animation not found: " + fromName, nameof (fromName)), this.skeletonData.FindAnimation(toName) ?? throw new ArgumentException("Animation not found: " + toName, nameof (toName)), duration);
  }

  public void SetMix(Animation from, Animation to, float duration)
  {
    if (from == null)
      throw new ArgumentNullException(nameof (from), "from cannot be null.");
    AnimationStateData.AnimationPair key = to != null ? new AnimationStateData.AnimationPair(from, to) : throw new ArgumentNullException(nameof (to), "to cannot be null.");
    this.animationToMixTime.Remove(key);
    this.animationToMixTime.Add(key, duration);
  }

  public float GetMix(Animation from, Animation to)
  {
    if (from == null)
      throw new ArgumentNullException(nameof (from), "from cannot be null.");
    if (to == null)
      throw new ArgumentNullException(nameof (to), "to cannot be null.");
    float num;
    return this.animationToMixTime.TryGetValue(new AnimationStateData.AnimationPair(from, to), out num) ? num : this.defaultMix;
  }

  public struct AnimationPair(Animation a1, Animation a2)
  {
    public readonly Animation a1 = a1;
    public readonly Animation a2 = a2;

    public override string ToString() => $"{this.a1.name}->{this.a2.name}";
  }

  public class AnimationPairComparer : IEqualityComparer<AnimationStateData.AnimationPair>
  {
    public static readonly AnimationStateData.AnimationPairComparer Instance = new AnimationStateData.AnimationPairComparer();

    bool IEqualityComparer<AnimationStateData.AnimationPair>.Equals(
      AnimationStateData.AnimationPair x,
      AnimationStateData.AnimationPair y)
    {
      return x.a1 == y.a1 && x.a2 == y.a2;
    }

    int IEqualityComparer<AnimationStateData.AnimationPair>.GetHashCode(
      AnimationStateData.AnimationPair obj)
    {
      int hashCode = obj.a1.GetHashCode();
      return (hashCode << 5) + hashCode ^ obj.a2.GetHashCode();
    }
  }
}
