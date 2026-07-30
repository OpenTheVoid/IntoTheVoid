// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SkeletonMecanim
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

[RequireComponent(typeof (Animator))]
public class SkeletonMecanim : SkeletonRenderer, ISkeletonAnimation
{
  [SerializeField]
  protected SkeletonMecanim.MecanimTranslator translator;

  public SkeletonMecanim.MecanimTranslator Translator => this.translator;

  protected event UpdateBonesDelegate _UpdateLocal;

  protected event UpdateBonesDelegate _UpdateWorld;

  protected event UpdateBonesDelegate _UpdateComplete;

  public event UpdateBonesDelegate UpdateLocal
  {
    add => this._UpdateLocal += value;
    remove => this._UpdateLocal -= value;
  }

  public event UpdateBonesDelegate UpdateWorld
  {
    add => this._UpdateWorld += value;
    remove => this._UpdateWorld -= value;
  }

  public event UpdateBonesDelegate UpdateComplete
  {
    add => this._UpdateComplete += value;
    remove => this._UpdateComplete -= value;
  }

  public override void Initialize(bool overwrite)
  {
    if (this.valid && !overwrite)
      return;
    base.Initialize(overwrite);
    if (!this.valid)
      return;
    if (this.translator == null)
      this.translator = new SkeletonMecanim.MecanimTranslator();
    this.translator.Initialize(this.GetComponent<Animator>(), this.skeletonDataAsset);
  }

  public void Update()
  {
    if (!this.valid)
      return;
    this.translator.Apply(this.skeleton);
    if (this._UpdateLocal != null)
      this._UpdateLocal((ISkeletonAnimation) this);
    this.skeleton.UpdateWorldTransform();
    if (this._UpdateWorld != null)
    {
      this._UpdateWorld((ISkeletonAnimation) this);
      this.skeleton.UpdateWorldTransform();
    }
    if (this._UpdateComplete == null)
      return;
    this._UpdateComplete((ISkeletonAnimation) this);
  }

  [Serializable]
  public class MecanimTranslator
  {
    public bool autoReset = true;
    public SkeletonMecanim.MecanimTranslator.MixMode[] layerMixModes = new SkeletonMecanim.MecanimTranslator.MixMode[0];
    public MixBlend[] layerBlendModes = new MixBlend[0];
    private readonly Dictionary<int, Spine.Animation> animationTable = new Dictionary<int, Spine.Animation>(SkeletonMecanim.MecanimTranslator.IntEqualityComparer.Instance);
    private readonly Dictionary<AnimationClip, int> clipNameHashCodeTable = new Dictionary<AnimationClip, int>(SkeletonMecanim.MecanimTranslator.AnimationClipEqualityComparer.Instance);
    private readonly List<Spine.Animation> previousAnimations = new List<Spine.Animation>();
    protected SkeletonMecanim.MecanimTranslator.ClipInfos[] layerClipInfos = new SkeletonMecanim.MecanimTranslator.ClipInfos[0];
    private Animator animator;

    public Animator Animator => this.animator;

    public void Initialize(Animator animator, SkeletonDataAsset skeletonDataAsset)
    {
      this.animator = animator;
      this.previousAnimations.Clear();
      this.animationTable.Clear();
      foreach (Spine.Animation animation in skeletonDataAsset.GetSkeletonData(true).Animations)
        this.animationTable.Add(animation.Name.GetHashCode(), animation);
      this.clipNameHashCodeTable.Clear();
      this.ClearClipInfosForLayers();
    }

    public void Apply(Skeleton skeleton)
    {
      if (this.layerMixModes.Length < this.animator.layerCount)
        Array.Resize<SkeletonMecanim.MecanimTranslator.MixMode>(ref this.layerMixModes, this.animator.layerCount);
      this.InitClipInfosForLayers();
      int layer = 0;
      for (int layerCount = this.animator.layerCount; layer < layerCount; ++layer)
        this.GetStateUpdatesFromAnimator(layer);
      if (this.autoReset)
      {
        List<Spine.Animation> previousAnimations = this.previousAnimations;
        int index1 = 0;
        for (int count = previousAnimations.Count; index1 < count; ++index1)
          previousAnimations[index1].SetKeyedItemsToSetupPose(skeleton);
        previousAnimations.Clear();
        int num1 = 0;
        for (int layerCount = this.animator.layerCount; num1 < layerCount; ++num1)
        {
          float num2 = num1 == 0 ? 1f : this.animator.GetLayerWeight(num1);
          if ((double) num2 > 0.0)
          {
            bool flag = this.animator.GetNextAnimatorStateInfo(num1).fullPathHash != 0;
            bool isInterruptionActive;
            int clipInfoCount;
            int nextClipInfoCount;
            int interruptingClipInfoCount;
            IList<AnimatorClipInfo> clipInfo;
            IList<AnimatorClipInfo> nextClipInfo;
            IList<AnimatorClipInfo> interruptingClipInfo;
            bool shallInterpolateWeightTo1;
            this.GetAnimatorClipInfos(num1, out isInterruptionActive, out clipInfoCount, out nextClipInfoCount, out interruptingClipInfoCount, out clipInfo, out nextClipInfo, out interruptingClipInfo, out shallInterpolateWeightTo1);
            for (int index2 = 0; index2 < clipInfoCount; ++index2)
            {
              AnimatorClipInfo animatorClipInfo = clipInfo[index2];
              if ((double) animatorClipInfo.weight * (double) num2 != 0.0)
                previousAnimations.Add(this.GetAnimation(animatorClipInfo.clip));
            }
            if (flag)
            {
              for (int index3 = 0; index3 < nextClipInfoCount; ++index3)
              {
                AnimatorClipInfo animatorClipInfo = nextClipInfo[index3];
                if ((double) animatorClipInfo.weight * (double) num2 != 0.0)
                  previousAnimations.Add(this.GetAnimation(animatorClipInfo.clip));
              }
            }
            if (isInterruptionActive)
            {
              for (int index4 = 0; index4 < interruptingClipInfoCount; ++index4)
              {
                AnimatorClipInfo animatorClipInfo = interruptingClipInfo[index4];
                if ((shallInterpolateWeightTo1 ? ((double) animatorClipInfo.weight + 1.0) * 0.5 : (double) animatorClipInfo.weight) * (double) num2 != 0.0)
                  previousAnimations.Add(this.GetAnimation(animatorClipInfo.clip));
              }
            }
          }
        }
      }
      int index5 = 0;
      for (int layerCount = this.animator.layerCount; index5 < layerCount; ++index5)
      {
        float num = index5 == 0 ? 1f : this.animator.GetLayerWeight(index5);
        bool isInterruptionActive;
        AnimatorStateInfo stateInfo;
        AnimatorStateInfo nextStateInfo;
        AnimatorStateInfo interruptingStateInfo;
        float interruptingClipTimeAddition;
        this.GetAnimatorStateInfos(index5, out isInterruptionActive, out stateInfo, out nextStateInfo, out interruptingStateInfo, out interruptingClipTimeAddition);
        bool flag = nextStateInfo.fullPathHash != 0;
        int clipInfoCount;
        int nextClipInfoCount;
        int interruptingClipInfoCount;
        IList<AnimatorClipInfo> clipInfo;
        IList<AnimatorClipInfo> nextClipInfo;
        IList<AnimatorClipInfo> interruptingClipInfo;
        bool shallInterpolateWeightTo1;
        this.GetAnimatorClipInfos(index5, out isInterruptionActive, out clipInfoCount, out nextClipInfoCount, out interruptingClipInfoCount, out clipInfo, out nextClipInfo, out interruptingClipInfo, out shallInterpolateWeightTo1);
        SkeletonMecanim.MecanimTranslator.MixMode layerMixMode = this.layerMixModes[index5];
        MixBlend blend = index5 < this.layerBlendModes.Length ? this.layerBlendModes[index5] : MixBlend.Replace;
        if (layerMixMode == SkeletonMecanim.MecanimTranslator.MixMode.AlwaysMix)
        {
          for (int index6 = 0; index6 < clipInfoCount; ++index6)
          {
            AnimatorClipInfo animatorClipInfo = clipInfo[index6];
            float alpha = animatorClipInfo.weight * num;
            if ((double) alpha != 0.0)
              this.GetAnimation(animatorClipInfo.clip).Apply(skeleton, 0.0f, SkeletonMecanim.MecanimTranslator.AnimationTime(stateInfo.normalizedTime, animatorClipInfo.clip.length, stateInfo.loop, (double) stateInfo.speed < 0.0), stateInfo.loop, (ExposedList<Spine.Event>) null, alpha, blend, MixDirection.In);
          }
          if (flag)
          {
            for (int index7 = 0; index7 < nextClipInfoCount; ++index7)
            {
              AnimatorClipInfo animatorClipInfo = nextClipInfo[index7];
              float alpha = animatorClipInfo.weight * num;
              if ((double) alpha != 0.0)
                this.GetAnimation(animatorClipInfo.clip).Apply(skeleton, 0.0f, SkeletonMecanim.MecanimTranslator.AnimationTime(nextStateInfo.normalizedTime, animatorClipInfo.clip.length, (double) nextStateInfo.speed < 0.0), nextStateInfo.loop, (ExposedList<Spine.Event>) null, alpha, blend, MixDirection.In);
            }
          }
          if (isInterruptionActive)
          {
            for (int index8 = 0; index8 < interruptingClipInfoCount; ++index8)
            {
              AnimatorClipInfo animatorClipInfo = interruptingClipInfo[index8];
              float alpha = (shallInterpolateWeightTo1 ? (float) (((double) animatorClipInfo.weight + 1.0) * 0.5) : animatorClipInfo.weight) * num;
              if ((double) alpha != 0.0)
                this.GetAnimation(animatorClipInfo.clip).Apply(skeleton, 0.0f, SkeletonMecanim.MecanimTranslator.AnimationTime(interruptingStateInfo.normalizedTime + interruptingClipTimeAddition, animatorClipInfo.clip.length, (double) interruptingStateInfo.speed < 0.0), interruptingStateInfo.loop, (ExposedList<Spine.Event>) null, alpha, blend, MixDirection.In);
            }
          }
        }
        else
        {
          int index9;
          for (index9 = 0; index9 < clipInfoCount; ++index9)
          {
            AnimatorClipInfo animatorClipInfo = clipInfo[index9];
            if ((double) animatorClipInfo.weight * (double) num != 0.0)
            {
              this.GetAnimation(animatorClipInfo.clip).Apply(skeleton, 0.0f, SkeletonMecanim.MecanimTranslator.AnimationTime(stateInfo.normalizedTime, animatorClipInfo.clip.length, stateInfo.loop, (double) stateInfo.speed < 0.0), stateInfo.loop, (ExposedList<Spine.Event>) null, 1f, blend, MixDirection.In);
              break;
            }
          }
          for (; index9 < clipInfoCount; ++index9)
          {
            AnimatorClipInfo animatorClipInfo = clipInfo[index9];
            float alpha = animatorClipInfo.weight * num;
            if ((double) alpha != 0.0)
              this.GetAnimation(animatorClipInfo.clip).Apply(skeleton, 0.0f, SkeletonMecanim.MecanimTranslator.AnimationTime(stateInfo.normalizedTime, animatorClipInfo.clip.length, stateInfo.loop, (double) stateInfo.speed < 0.0), stateInfo.loop, (ExposedList<Spine.Event>) null, alpha, blend, MixDirection.In);
          }
          int index10 = 0;
          if (flag)
          {
            if (layerMixMode == SkeletonMecanim.MecanimTranslator.MixMode.SpineStyle)
            {
              for (; index10 < nextClipInfoCount; ++index10)
              {
                AnimatorClipInfo animatorClipInfo = nextClipInfo[index10];
                if ((double) animatorClipInfo.weight * (double) num != 0.0)
                {
                  this.GetAnimation(animatorClipInfo.clip).Apply(skeleton, 0.0f, SkeletonMecanim.MecanimTranslator.AnimationTime(nextStateInfo.normalizedTime, animatorClipInfo.clip.length, (double) nextStateInfo.speed < 0.0), nextStateInfo.loop, (ExposedList<Spine.Event>) null, 1f, blend, MixDirection.In);
                  break;
                }
              }
            }
            for (; index10 < nextClipInfoCount; ++index10)
            {
              AnimatorClipInfo animatorClipInfo = nextClipInfo[index10];
              float alpha = animatorClipInfo.weight * num;
              if ((double) alpha != 0.0)
                this.GetAnimation(animatorClipInfo.clip).Apply(skeleton, 0.0f, SkeletonMecanim.MecanimTranslator.AnimationTime(nextStateInfo.normalizedTime, animatorClipInfo.clip.length, (double) nextStateInfo.speed < 0.0), nextStateInfo.loop, (ExposedList<Spine.Event>) null, alpha, blend, MixDirection.In);
            }
          }
          int index11 = 0;
          if (isInterruptionActive)
          {
            if (layerMixMode == SkeletonMecanim.MecanimTranslator.MixMode.SpineStyle)
            {
              for (; index11 < interruptingClipInfoCount; ++index11)
              {
                AnimatorClipInfo animatorClipInfo = interruptingClipInfo[index11];
                if ((shallInterpolateWeightTo1 ? ((double) animatorClipInfo.weight + 1.0) * 0.5 : (double) animatorClipInfo.weight) * (double) num != 0.0)
                {
                  this.GetAnimation(animatorClipInfo.clip).Apply(skeleton, 0.0f, SkeletonMecanim.MecanimTranslator.AnimationTime(interruptingStateInfo.normalizedTime + interruptingClipTimeAddition, animatorClipInfo.clip.length, (double) interruptingStateInfo.speed < 0.0), interruptingStateInfo.loop, (ExposedList<Spine.Event>) null, 1f, blend, MixDirection.In);
                  break;
                }
              }
            }
            for (; index11 < interruptingClipInfoCount; ++index11)
            {
              AnimatorClipInfo animatorClipInfo = interruptingClipInfo[index11];
              float alpha = (shallInterpolateWeightTo1 ? (float) (((double) animatorClipInfo.weight + 1.0) * 0.5) : animatorClipInfo.weight) * num;
              if ((double) alpha != 0.0)
                this.GetAnimation(animatorClipInfo.clip).Apply(skeleton, 0.0f, SkeletonMecanim.MecanimTranslator.AnimationTime(interruptingStateInfo.normalizedTime + interruptingClipTimeAddition, animatorClipInfo.clip.length, (double) interruptingStateInfo.speed < 0.0), interruptingStateInfo.loop, (ExposedList<Spine.Event>) null, alpha, blend, MixDirection.In);
            }
          }
        }
      }
    }

    private static float AnimationTime(
      float normalizedTime,
      float clipLength,
      bool loop,
      bool reversed)
    {
      if (reversed)
        normalizedTime = 1f - normalizedTime + (float) (int) normalizedTime + (float) (int) normalizedTime;
      float num = normalizedTime * clipLength;
      return loop || (double) clipLength - (double) num >= 0.033333335071802139 ? num : clipLength;
    }

    private static float AnimationTime(float normalizedTime, float clipLength, bool reversed)
    {
      if (reversed)
        normalizedTime = 1f - normalizedTime + (float) (int) normalizedTime + (float) (int) normalizedTime;
      return normalizedTime * clipLength;
    }

    private void InitClipInfosForLayers()
    {
      if (this.layerClipInfos.Length >= this.animator.layerCount)
        return;
      Array.Resize<SkeletonMecanim.MecanimTranslator.ClipInfos>(ref this.layerClipInfos, this.animator.layerCount);
      int index = 0;
      for (int layerCount = this.animator.layerCount; index < layerCount; ++index)
      {
        if (this.layerClipInfos[index] == null)
          this.layerClipInfos[index] = new SkeletonMecanim.MecanimTranslator.ClipInfos();
      }
    }

    private void ClearClipInfosForLayers()
    {
      int index = 0;
      for (int length = this.layerClipInfos.Length; index < length; ++index)
      {
        if (this.layerClipInfos[index] == null)
        {
          this.layerClipInfos[index] = new SkeletonMecanim.MecanimTranslator.ClipInfos();
        }
        else
        {
          this.layerClipInfos[index].isInterruptionActive = false;
          this.layerClipInfos[index].isLastFrameOfInterruption = false;
          this.layerClipInfos[index].clipInfos.Clear();
          this.layerClipInfos[index].nextClipInfos.Clear();
          this.layerClipInfos[index].interruptingClipInfos.Clear();
        }
      }
    }

    private void GetStateUpdatesFromAnimator(int layer)
    {
      SkeletonMecanim.MecanimTranslator.ClipInfos layerClipInfo = this.layerClipInfos[layer];
      int animatorClipInfoCount1 = this.animator.GetCurrentAnimatorClipInfoCount(layer);
      int animatorClipInfoCount2 = this.animator.GetNextAnimatorClipInfoCount(layer);
      List<AnimatorClipInfo> clipInfos = layerClipInfo.clipInfos;
      List<AnimatorClipInfo> nextClipInfos = layerClipInfo.nextClipInfos;
      List<AnimatorClipInfo> interruptingClipInfos = layerClipInfo.interruptingClipInfos;
      layerClipInfo.isInterruptionActive = animatorClipInfoCount1 == 0 && clipInfos.Count != 0 && animatorClipInfoCount2 == 0 && nextClipInfos.Count != 0;
      if (layerClipInfo.isInterruptionActive)
      {
        AnimatorStateInfo animatorStateInfo = this.animator.GetNextAnimatorStateInfo(layer);
        layerClipInfo.isLastFrameOfInterruption = animatorStateInfo.fullPathHash == 0;
        if (layerClipInfo.isLastFrameOfInterruption)
          return;
        layerClipInfo.interruptingClipInfoCount = interruptingClipInfos.Count;
        this.animator.GetNextAnimatorClipInfo(layer, interruptingClipInfos);
        float normalizedTime1 = layerClipInfo.interruptingStateInfo.normalizedTime;
        float normalizedTime2 = animatorStateInfo.normalizedTime;
        layerClipInfo.interruptingClipTimeAddition = normalizedTime2 - normalizedTime1;
        layerClipInfo.interruptingStateInfo = animatorStateInfo;
      }
      else
      {
        layerClipInfo.clipInfoCount = animatorClipInfoCount1;
        layerClipInfo.nextClipInfoCount = animatorClipInfoCount2;
        layerClipInfo.interruptingClipInfoCount = 0;
        layerClipInfo.isLastFrameOfInterruption = false;
        if (clipInfos.Capacity < animatorClipInfoCount1)
          clipInfos.Capacity = animatorClipInfoCount1;
        if (nextClipInfos.Capacity < animatorClipInfoCount2)
          nextClipInfos.Capacity = animatorClipInfoCount2;
        this.animator.GetCurrentAnimatorClipInfo(layer, clipInfos);
        this.animator.GetNextAnimatorClipInfo(layer, nextClipInfos);
        layerClipInfo.stateInfo = this.animator.GetCurrentAnimatorStateInfo(layer);
        layerClipInfo.nextStateInfo = this.animator.GetNextAnimatorStateInfo(layer);
      }
    }

    private void GetAnimatorClipInfos(
      int layer,
      out bool isInterruptionActive,
      out int clipInfoCount,
      out int nextClipInfoCount,
      out int interruptingClipInfoCount,
      out IList<AnimatorClipInfo> clipInfo,
      out IList<AnimatorClipInfo> nextClipInfo,
      out IList<AnimatorClipInfo> interruptingClipInfo,
      out bool shallInterpolateWeightTo1)
    {
      SkeletonMecanim.MecanimTranslator.ClipInfos layerClipInfo = this.layerClipInfos[layer];
      isInterruptionActive = layerClipInfo.isInterruptionActive;
      clipInfoCount = layerClipInfo.clipInfoCount;
      nextClipInfoCount = layerClipInfo.nextClipInfoCount;
      interruptingClipInfoCount = layerClipInfo.interruptingClipInfoCount;
      clipInfo = (IList<AnimatorClipInfo>) layerClipInfo.clipInfos;
      nextClipInfo = (IList<AnimatorClipInfo>) layerClipInfo.nextClipInfos;
      interruptingClipInfo = isInterruptionActive ? (IList<AnimatorClipInfo>) layerClipInfo.interruptingClipInfos : (IList<AnimatorClipInfo>) null;
      shallInterpolateWeightTo1 = layerClipInfo.isLastFrameOfInterruption;
    }

    private void GetAnimatorStateInfos(
      int layer,
      out bool isInterruptionActive,
      out AnimatorStateInfo stateInfo,
      out AnimatorStateInfo nextStateInfo,
      out AnimatorStateInfo interruptingStateInfo,
      out float interruptingClipTimeAddition)
    {
      SkeletonMecanim.MecanimTranslator.ClipInfos layerClipInfo = this.layerClipInfos[layer];
      isInterruptionActive = layerClipInfo.isInterruptionActive;
      stateInfo = layerClipInfo.stateInfo;
      nextStateInfo = layerClipInfo.nextStateInfo;
      interruptingStateInfo = layerClipInfo.interruptingStateInfo;
      interruptingClipTimeAddition = layerClipInfo.isLastFrameOfInterruption ? layerClipInfo.interruptingClipTimeAddition : 0.0f;
    }

    private Spine.Animation GetAnimation(AnimationClip clip)
    {
      int hashCode;
      if (!this.clipNameHashCodeTable.TryGetValue(clip, out hashCode))
      {
        hashCode = clip.name.GetHashCode();
        this.clipNameHashCodeTable.Add(clip, hashCode);
      }
      Spine.Animation animation;
      this.animationTable.TryGetValue(hashCode, out animation);
      return animation;
    }

    public enum MixMode
    {
      AlwaysMix,
      MixNext,
      SpineStyle,
    }

    protected class ClipInfos
    {
      public bool isInterruptionActive;
      public bool isLastFrameOfInterruption;
      public int clipInfoCount;
      public int nextClipInfoCount;
      public int interruptingClipInfoCount;
      public readonly List<AnimatorClipInfo> clipInfos = new List<AnimatorClipInfo>();
      public readonly List<AnimatorClipInfo> nextClipInfos = new List<AnimatorClipInfo>();
      public readonly List<AnimatorClipInfo> interruptingClipInfos = new List<AnimatorClipInfo>();
      public AnimatorStateInfo stateInfo;
      public AnimatorStateInfo nextStateInfo;
      public AnimatorStateInfo interruptingStateInfo;
      public float interruptingClipTimeAddition;
    }

    private class AnimationClipEqualityComparer : IEqualityComparer<AnimationClip>
    {
      internal static readonly IEqualityComparer<AnimationClip> Instance = (IEqualityComparer<AnimationClip>) new SkeletonMecanim.MecanimTranslator.AnimationClipEqualityComparer();

      public bool Equals(AnimationClip x, AnimationClip y)
      {
        return x.GetInstanceID() == y.GetInstanceID();
      }

      public int GetHashCode(AnimationClip o) => o.GetInstanceID();
    }

    private class IntEqualityComparer : IEqualityComparer<int>
    {
      internal static readonly IEqualityComparer<int> Instance = (IEqualityComparer<int>) new SkeletonMecanim.MecanimTranslator.IntEqualityComparer();

      public bool Equals(int x, int y) => x == y;

      public int GetHashCode(int o) => o;
    }
  }
}
