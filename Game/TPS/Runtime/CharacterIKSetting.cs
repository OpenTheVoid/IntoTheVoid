// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CharacterIKSetting
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class CharacterIKSetting : IKSettingBase
{
  [SerializeField]
  public AnimatorMonitor.IKTargetType IKTarget;
  [SerializeField]
  private LayerMask ikLayerMask;
  [SerializeField]
  private float ikIgnoreDistance;
  [SerializeField]
  private AnimatorMonitor.IKPriority IKPriority = AnimatorMonitor.IKPriority.Skill;
  [SerializeField]
  private float maxAngleSpd = -1f;
  [SerializeField]
  private AnimatorMonitor.IKMask IKMask;

  public override void Update(AnimatorMonitor monitor)
  {
    monitor.inSkillLogicIkTrack = true;
    if (this.IKMask != AnimatorMonitor.IKMask.None)
      monitor.ikMask = this.IKMask;
    if (monitor.iKPriority > this.IKPriority)
      return;
    if (monitor.BeUnit is CharacterUnit beUnit)
      monitor.IKTarget = this.IKTarget != AnimatorMonitor.IKTargetType.SmartAim ? this.IKTarget : (!Singleton<CameraManager>.GetInstance().AimAssistEnable(beUnit) || !Singleton<CameraManager>.instance.AimAssist.HasSmartAdsorbTarget() ? AnimatorMonitor.IKTargetType.Crosshair : AnimatorMonitor.IKTargetType.LockTarget);
    else if (this.IKTarget == AnimatorMonitor.IKTargetType.SmartAim)
      monitor.IKTarget = AnimatorMonitor.IKTargetType.Crosshair;
    monitor.iKPriority = this.IKPriority;
    monitor.IKLayerMask = this.ikLayerMask;
    monitor.IkIgnoreDistance = this.ikIgnoreDistance;
    monitor.skillLogicIKBlendInTime = this.BlendInTime;
    monitor.skillLogicIKBlendOutTime = this.BlendOutTime;
    monitor.PoleTargetWeight = this.PoleTargetWeight;
    monitor.IKMaxAngleSpd = this.maxAngleSpd;
  }
}
