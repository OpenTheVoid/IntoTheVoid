// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.AgentRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("Transform")]
[TaskDescription("怪物转向组件")]
public class AgentRotation : Action
{
  [Tooltip("旋转角度(0~360)")]
  public SharedVector3 angle;
  [Tooltip("旋转时间")]
  public SharedFloat time;
  [Tooltip("是否基于世界空间旋转")]
  public bool useWroldSpace;
  private bool b_RotateCompelete;

  public override void OnStart()
  {
    this.b_RotateCompelete = false;
    if (this.useWroldSpace)
      TweenSettingsExtensions.OnComplete<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(TweenSettingsExtensions.SetRelative<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(ShortcutExtensions.DORotate(this.transform, this.angle.Value, this.time.Value, RotateMode.FastBeyond360), true), (TweenCallback) (() => this.b_RotateCompelete = true));
    else
      TweenSettingsExtensions.OnComplete<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(TweenSettingsExtensions.SetRelative<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(ShortcutExtensions.DOLocalRotate(this.transform, this.angle.Value, this.time.Value, RotateMode.FastBeyond360), true), (TweenCallback) (() => this.b_RotateCompelete = true));
  }

  public override TaskStatus OnUpdate()
  {
    return this.b_RotateCompelete ? TaskStatus.Success : TaskStatus.Running;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.b_RotateCompelete = false;
  }
}
