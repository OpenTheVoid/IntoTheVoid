// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SpineAnimationTesterTool
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class SpineAnimationTesterTool : MonoBehaviour, IHasSkeletonDataAsset, IHasSkeletonComponent
{
  public SkeletonAnimation skeletonAnimation;
  public bool useOverrideMixDuration;
  public float overrideMixDuration = 0.2f;
  public bool useOverrideAttachmentThreshold = true;
  [Range(0.0f, 1f)]
  public float attachmentThreshold = 0.5f;
  public bool useOverrideDrawOrderThreshold;
  [Range(0.0f, 1f)]
  public float drawOrderThreshold = 0.5f;
  [Space]
  public List<SpineAnimationTesterTool.ControlledTrack> trackControls = new List<SpineAnimationTesterTool.ControlledTrack>();
  [Header("UI")]
  public UnityEngine.UI.Text boundAnimationsText;
  public UnityEngine.UI.Text skeletonNameText;

  public SkeletonDataAsset SkeletonDataAsset => this.skeletonAnimation.SkeletonDataAsset;

  public ISkeletonComponent SkeletonComponent => (ISkeletonComponent) this.skeletonAnimation;

  private void OnValidate()
  {
    if ((UnityEngine.Object) this.skeletonNameText != (UnityEngine.Object) null && (UnityEngine.Object) this.skeletonAnimation != (UnityEngine.Object) null && (UnityEngine.Object) this.skeletonAnimation.skeletonDataAsset != (UnityEngine.Object) null)
      this.skeletonNameText.text = this.SkeletonDataAsset.name.Replace("_SkeletonData", "");
    if (!((UnityEngine.Object) this.boundAnimationsText != (UnityEngine.Object) null))
      return;
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine("Animation Controls:");
    for (int index = 0; index < this.trackControls.Count; ++index)
    {
      if (index > 0)
        stringBuilder.AppendLine();
      stringBuilder.AppendFormat("---- Track {0} ---- \n", (object) index);
      foreach (SpineAnimationTesterTool.AnimationControl control in this.trackControls[index].controls)
      {
        string str = control.animationName;
        if (string.IsNullOrEmpty(str))
          str = "SetEmptyAnimation";
        stringBuilder.AppendFormat("[{0}]  {1}\n", (object) control.key.ToString(), (object) str);
      }
    }
    this.boundAnimationsText.text = stringBuilder.ToString();
  }

  private void Start()
  {
    if (!this.useOverrideMixDuration)
      return;
    this.skeletonAnimation.AnimationState.Data.DefaultMix = this.overrideMixDuration;
  }

  private void Update()
  {
    Spine.AnimationState animationState = this.skeletonAnimation.AnimationState;
    for (int index = 0; index < this.trackControls.Count; ++index)
    {
      foreach (SpineAnimationTesterTool.AnimationControl control in this.trackControls[index].controls)
      {
        if (Input.GetKeyDown(control.key))
        {
          TrackEntry trackEntry;
          if (!string.IsNullOrEmpty(control.animationName))
          {
            trackEntry = animationState.SetAnimation(index, control.animationName, control.loop);
          }
          else
          {
            float mixDuration = control.useCustomMixDuration ? control.mixDuration : animationState.Data.DefaultMix;
            trackEntry = animationState.SetEmptyAnimation(index, mixDuration);
          }
          if (trackEntry != null)
          {
            if (control.useCustomMixDuration)
              trackEntry.MixDuration = control.mixDuration;
            if (this.useOverrideAttachmentThreshold)
              trackEntry.AttachmentThreshold = this.attachmentThreshold;
            if (this.useOverrideDrawOrderThreshold)
            {
              trackEntry.DrawOrderThreshold = this.drawOrderThreshold;
              break;
            }
            break;
          }
          break;
        }
      }
    }
  }

  [Serializable]
  public struct AnimationControl
  {
    [SpineAnimation("", "", true, false)]
    public string animationName;
    public bool loop;
    public KeyCode key;
    [Space]
    public bool useCustomMixDuration;
    public float mixDuration;
  }

  [Serializable]
  public class ControlledTrack
  {
    public List<SpineAnimationTesterTool.AnimationControl> controls = new List<SpineAnimationTesterTool.AnimationControl>();
  }
}
