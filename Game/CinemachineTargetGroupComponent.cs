// Decompiled with JetBrains decompiler
// Type: CinemachineTargetGroupComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using CommonInterface;
using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CinemachineTargetGroupComponent : EntityComponentBase
{
  public SharedPBool bStop;
  public SharedPBool createObj;
  public ITransform lookAtTarget;
  public SharedPBeUnit followTarget;
  public SharedPInt index;
  public SharedPBool setAsCamera;
  public CinemachineTargetGroupComponent.PositionMode positionMode;
  public CinemachineTargetGroupComponent.RotationMode rotationMode;
  public CinemachineTargetGroupComponent.UpdateMethod updateMethod = CinemachineTargetGroupComponent.UpdateMethod.LateUpdate;
  public ICinemachineTarget[] targets;
  private GameObject _gameObject;

  public override void OnAwake(int uid)
  {
    this.bStop?.SafeSetReferenceID(uid);
    this.index?.SafeSetReferenceID(uid);
    ICinemachineTarget[] targets = this.targets;
    if (targets != null)
      targets.SafeSetReferenceID(uid);
    this.createObj?.SafeSetReferenceID(uid);
    this.setAsCamera?.SafeSetReferenceID(uid);
    this.followTarget?.SafeSetReferenceID(uid);
    this.lookAtTarget?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CinemachineTargetGroupComponent targetGroupComponent = ReferencePool.Acquire<CinemachineTargetGroupComponent>();
    targetGroupComponent.bStop = this.bStop?.Copy();
    targetGroupComponent.index = this.index?.Copy();
    ICinemachineTarget[] targets = this.targets;
    targetGroupComponent.targets = targets != null ? targets.Copy() : (ICinemachineTarget[]) null;
    targetGroupComponent.createObj = this.createObj?.Copy();
    targetGroupComponent.setAsCamera = this.setAsCamera?.Copy();
    targetGroupComponent.lookAtTarget = this.lookAtTarget?.Copy();
    targetGroupComponent.followTarget = this.followTarget?.Copy();
    targetGroupComponent.positionMode = this.positionMode;
    targetGroupComponent.rotationMode = this.rotationMode;
    targetGroupComponent.updateMethod = this.updateMethod;
    return (IComponent) targetGroupComponent;
  }

  public override void Clear()
  {
    SharedPBool bStop = this.bStop;
    if (bStop != null)
      ((IReference) bStop).Release();
    SharedPInt index = this.index;
    if (index != null)
      ((IReference) index).Release();
    ICinemachineTarget[] targets = this.targets;
    if (targets != null)
      targets.Release();
    SharedPBool createObj = this.createObj;
    if (createObj != null)
      ((IReference) createObj).Release();
    SharedPBool setAsCamera = this.setAsCamera;
    if (setAsCamera != null)
      ((IReference) setAsCamera).Release();
    ITransform lookAtTarget = this.lookAtTarget;
    if (lookAtTarget != null)
      ((IReference) lookAtTarget).Release();
    SharedPBeUnit followTarget = this.followTarget;
    if (followTarget == null)
      return;
    ((IReference) followTarget).Release();
  }

  public override bool OnEnter()
  {
    Transform transform;
    if (this.createObj != null && !this.createObj.Value && this.lookAtTarget != null)
    {
      transform = this.lookAtTarget.GetValue();
    }
    else
    {
      this._gameObject = new GameObject("CinemachineTarget");
      transform = this._gameObject.transform;
    }
    CinemachineVirtualCamera virtualCamera = this.GetVirtualCamera(this.index);
    CinemachineTargetGroup cinemachineTargetGroup = this.GetCinemachineTargetGroup(transform);
    if ((bool) (Object) virtualCamera && (bool) (Object) cinemachineTargetGroup)
    {
      ((Behaviour) cinemachineTargetGroup).enabled = this.bStop != null && !this.bStop.Value;
      this.SetVirtualCameraData(virtualCamera, transform);
      this.SetTargetGroupPositionMode(cinemachineTargetGroup, this.positionMode);
      this.SetTargetGroupRotationMode(cinemachineTargetGroup, this.rotationMode);
      this.SetTargetGroupUpdateMethod(cinemachineTargetGroup, this.updateMethod);
      if (!LinqExtensions.IsNullOrEmpty<ICinemachineTarget>((IList<ICinemachineTarget>) this.targets))
      {
        for (int index = 0; index < this.targets.Length; ++index)
          this.targets[index]?.Modifier(cinemachineTargetGroup);
      }
    }
    return true;
  }

  public override bool OnExit()
  {
    if ((Object) this._gameObject != (Object) null)
      Object.Destroy((Object) this._gameObject);
    this._gameObject = (GameObject) null;
    return true;
  }

  private CinemachineVirtualCamera GetVirtualCamera(SharedPInt index)
  {
    if (index == null)
      return (CinemachineVirtualCamera) null;
    if (index.Value < 0)
      return (CinemachineVirtualCamera) null;
    CinemachineVirtualCamera virtualCamera;
    return Singleton<CameraManager>.instance.TryGetVirtualCamera(index.Value, out virtualCamera) ? virtualCamera : (CinemachineVirtualCamera) null;
  }

  private CinemachineTargetGroup GetCinemachineTargetGroup(Transform lookTarget)
  {
    return (Object) lookTarget == (Object) null ? (CinemachineTargetGroup) null : lookTarget.gameObject.SafeAddComponent<CinemachineTargetGroup>();
  }

  private void SetVirtualCameraData(CinemachineVirtualCamera virtualCamera, Transform lookAt)
  {
    if ((Object) virtualCamera == (Object) null || (Object) lookAt == (Object) null)
      return;
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    if ((Object) mainCamera == (Object) null)
      return;
    mainCamera.gameObject.SafeAddComponent<CinemachineBrain>();
    if (this.setAsCamera != null && this.setAsCamera.Value)
      ((Component) virtualCamera).transform.SetPositionAndRotation(mainCamera.transform.position, mainCamera.transform.rotation);
    if (this.followTarget != null)
      ((CinemachineVirtualCameraBase) virtualCamera).Follow = this.followTarget.Value.beObject.transform;
    ((CinemachineVirtualCameraBase) virtualCamera).LookAt = lookAt;
    virtualCamera.m_Lens = LensSettings.FromCamera(mainCamera);
  }

  private void SetTargetGroupPositionMode(
    CinemachineTargetGroup targetGroup,
    CinemachineTargetGroupComponent.PositionMode mode)
  {
    if ((Object) targetGroup == (Object) null)
      return;
    if (mode == CinemachineTargetGroupComponent.PositionMode.GroupCenter)
    {
      targetGroup.m_PositionMode = (CinemachineTargetGroup.PositionMode) 0;
    }
    else
    {
      if (mode != CinemachineTargetGroupComponent.PositionMode.GroupAverage)
        return;
      targetGroup.m_PositionMode = (CinemachineTargetGroup.PositionMode) 1;
    }
  }

  private void SetTargetGroupRotationMode(
    CinemachineTargetGroup targetGroup,
    CinemachineTargetGroupComponent.RotationMode mode)
  {
    if ((Object) targetGroup == (Object) null)
      return;
    if (mode == CinemachineTargetGroupComponent.RotationMode.Manual)
    {
      targetGroup.m_RotationMode = (CinemachineTargetGroup.RotationMode) 0;
    }
    else
    {
      if (mode != CinemachineTargetGroupComponent.RotationMode.GroupAverage)
        return;
      targetGroup.m_RotationMode = (CinemachineTargetGroup.RotationMode) 1;
    }
  }

  private void SetTargetGroupUpdateMethod(
    CinemachineTargetGroup targetGroup,
    CinemachineTargetGroupComponent.UpdateMethod method)
  {
    if ((Object) targetGroup == (Object) null)
      return;
    switch (method)
    {
      case CinemachineTargetGroupComponent.UpdateMethod.Update:
        targetGroup.m_UpdateMethod = (CinemachineTargetGroup.UpdateMethod) 0;
        break;
      case CinemachineTargetGroupComponent.UpdateMethod.FixedUpdate:
        targetGroup.m_UpdateMethod = (CinemachineTargetGroup.UpdateMethod) 1;
        break;
      case CinemachineTargetGroupComponent.UpdateMethod.LateUpdate:
        targetGroup.m_UpdateMethod = (CinemachineTargetGroup.UpdateMethod) 2;
        break;
    }
  }

  public enum PositionMode : byte
  {
    GroupCenter,
    GroupAverage,
  }

  public enum RotationMode : byte
  {
    Manual,
    GroupAverage,
  }

  public enum UpdateMethod : byte
  {
    Update,
    FixedUpdate,
    LateUpdate,
  }
}
