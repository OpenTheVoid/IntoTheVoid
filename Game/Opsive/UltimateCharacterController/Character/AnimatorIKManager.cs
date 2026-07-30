// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.AnimatorIKManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character;

public class AnimatorIKManager
{
  private readonly AnimatorMonitor _monitor;
  public float _rotateDamp;

  public AnimatorMonitor.IKMask _ikMask { get; set; }

  public AnimatorMonitor.IKMask ikMask
  {
    get => this._ikMask;
    set
    {
      if (value == this._ikMask)
        return;
      this._ikMask = value;
    }
  }

  public AnimatorMonitor.IKTargetType _IKTarget { get; set; }

  public AnimatorMonitor.IKTargetType IKTarget
  {
    get => this._IKTarget;
    set => this._IKTarget = value;
  }

  public float RotateDamp
  {
    get => this._rotateDamp;
    set => this._rotateDamp = value;
  }

  public LayerMask IKLayerMask { get; set; }

  public float IkIgnoreDistance { get; set; }

  public IKSettingBase vfxIKData { get; set; }

  public bool VfxIKValid { get; set; }

  public bool inSkillLogicIkTrack { get; set; }

  public float skillLogicIKBlendInTime { get; set; } = 0.2f;

  public float skillLogicIKBlendOutTime { get; set; } = 0.3f;

  public float IKMaxAngleSpd { get; set; }

  public float PoleTargetWeight { get; set; }

  public AnimatorMonitor.IKPriority iKPriority { get; set; }

  public AnimatorIKManager(AnimatorMonitor monitor)
  {
    this._monitor = monitor;
    this.Reset();
  }

  public void Reset()
  {
    this._ikMask = AnimatorMonitor.IKMask.None;
    this._IKTarget = AnimatorMonitor.IKTargetType.None;
    this._rotateDamp = 0.0f;
    this.IKLayerMask = (LayerMask) 0;
    this.IkIgnoreDistance = 0.0f;
    this.vfxIKData = (IKSettingBase) null;
    this.VfxIKValid = false;
    this.inSkillLogicIkTrack = false;
    this.IKMaxAngleSpd = 0.0f;
    this.PoleTargetWeight = 0.0f;
    this.iKPriority = AnimatorMonitor.IKPriority.Normal;
  }

  public void SetIKTarget(
    AnimatorMonitor.IKTargetType targetType,
    AnimatorMonitor.IKPriority priority = AnimatorMonitor.IKPriority.Normal)
  {
    if (priority < this.iKPriority)
      return;
    this.IKTarget = targetType;
    this.iKPriority = priority;
  }

  public void OnAnimatorIK(int layerIndex)
  {
  }
}
