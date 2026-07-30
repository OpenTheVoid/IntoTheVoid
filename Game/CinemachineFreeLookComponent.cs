// Decompiled with JetBrains decompiler
// Type: CinemachineFreeLookComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CinemachineFreeLookComponent : EntityComponentBase
{
  public SharedPBool IsStop;
  public SharedPBeUnit LookAtTarget;
  public SharedPVector3 LookAtOffset;
  public SharedPBeUnit FollowTarget;
  public SharedPBool IsMainLens;
  public SharedPInt Index;
  public SharedPBool CanDragCamera;
  public SharedPFloat RecenteringWaitTime;
  public SharedPFloat RecenteringTime;
  public SharedPFloat[] TopRigData;
  public SharedPFloat[] MiddleRigData;
  public SharedPFloat[] BottomRigData;
  public SharedPFloat RotateSpeed;
  public SharedPFloat AimDamping;
  public SharedPFloat MinimumDistance;
  public SharedPFloat MaximumDistance;
  public SharedPFloat MinimumFOV;
  public SharedPFloat MaximumFOV;
  private LensSettings m_LensSettings;

  public override void OnAwake(int uid)
  {
    this.IsStop?.SafeSetReferenceID(uid);
    this.LookAtOffset?.SafeSetReferenceID(uid);
    this.IsMainLens?.SafeSetReferenceID(uid);
    this.Index?.SafeSetReferenceID(uid);
    this.CanDragCamera?.SafeSetReferenceID(uid);
    this.RecenteringWaitTime?.SafeSetReferenceID(uid);
    this.RecenteringTime?.SafeSetReferenceID(uid);
    SharedPFloat[] topRigData = this.TopRigData;
    if (topRigData != null)
      topRigData.SafeSetReferenceID(uid);
    SharedPFloat[] middleRigData = this.MiddleRigData;
    if (middleRigData != null)
      middleRigData.SafeSetReferenceID(uid);
    SharedPFloat[] bottomRigData = this.BottomRigData;
    if (bottomRigData != null)
      bottomRigData.SafeSetReferenceID(uid);
    this.RotateSpeed?.SafeSetReferenceID(uid);
    this.AimDamping?.SafeSetReferenceID(uid);
    this.MinimumDistance?.SafeSetReferenceID(uid);
    this.MaximumDistance?.SafeSetReferenceID(uid);
    this.MinimumFOV?.SafeSetReferenceID(uid);
    this.MaximumFOV?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CinemachineFreeLookComponent freeLookComponent = ReferencePool.Acquire<CinemachineFreeLookComponent>();
    freeLookComponent.IsStop = this.IsStop?.Copy();
    freeLookComponent.LookAtTarget = this.LookAtTarget?.Copy();
    freeLookComponent.LookAtOffset = this.LookAtOffset?.Copy();
    freeLookComponent.FollowTarget = this.FollowTarget;
    freeLookComponent.IsMainLens = this.IsMainLens?.Copy();
    freeLookComponent.Index = this.Index?.Copy();
    freeLookComponent.CanDragCamera = this.CanDragCamera?.Copy();
    freeLookComponent.RecenteringWaitTime = this.RecenteringWaitTime?.Copy();
    freeLookComponent.RecenteringTime = this.RecenteringTime?.Copy();
    SharedPFloat[] topRigData = this.TopRigData;
    freeLookComponent.TopRigData = topRigData != null ? topRigData.Copy() : (SharedPFloat[]) null;
    SharedPFloat[] middleRigData = this.MiddleRigData;
    freeLookComponent.MiddleRigData = middleRigData != null ? middleRigData.Copy() : (SharedPFloat[]) null;
    SharedPFloat[] bottomRigData = this.BottomRigData;
    freeLookComponent.BottomRigData = bottomRigData != null ? bottomRigData.Copy() : (SharedPFloat[]) null;
    freeLookComponent.RotateSpeed = this.RotateSpeed?.Copy();
    freeLookComponent.AimDamping = this.AimDamping?.Copy();
    freeLookComponent.MinimumDistance = this.MinimumDistance?.Copy();
    freeLookComponent.MaximumDistance = this.MaximumDistance?.Copy();
    freeLookComponent.MinimumFOV = this.MinimumFOV?.Copy();
    freeLookComponent.MaximumFOV = this.MaximumFOV?.Copy();
    return (IComponent) freeLookComponent;
  }

  public override void Clear()
  {
    SharedPBool isStop = this.IsStop;
    if (isStop != null)
      ((IReference) isStop).Release();
    SharedPBeUnit lookAtTarget = this.LookAtTarget;
    if (lookAtTarget != null)
      ((IReference) lookAtTarget).Release();
    SharedPVector3 lookAtOffset = this.LookAtOffset;
    if (lookAtOffset != null)
      ((IReference) lookAtOffset).Release();
    SharedPBeUnit followTarget = this.FollowTarget;
    if (followTarget != null)
      ((IReference) followTarget).Release();
    SharedPBool isMainLens = this.IsMainLens;
    if (isMainLens != null)
      ((IReference) isMainLens).Release();
    SharedPInt index = this.Index;
    if (index != null)
      ((IReference) index).Release();
    SharedPBool canDragCamera = this.CanDragCamera;
    if (canDragCamera != null)
      ((IReference) canDragCamera).Release();
    SharedPFloat recenteringWaitTime = this.RecenteringWaitTime;
    if (recenteringWaitTime != null)
      ((IReference) recenteringWaitTime).Release();
    SharedPFloat recenteringTime = this.RecenteringTime;
    if (recenteringTime != null)
      ((IReference) recenteringTime).Release();
    SharedPFloat[] topRigData = this.TopRigData;
    if (topRigData != null)
      topRigData.Release();
    SharedPFloat[] middleRigData = this.MiddleRigData;
    if (middleRigData != null)
      middleRigData.Release();
    SharedPFloat[] bottomRigData = this.BottomRigData;
    if (bottomRigData != null)
      bottomRigData.Release();
    SharedPFloat rotateSpeed = this.RotateSpeed;
    if (rotateSpeed != null)
      ((IReference) rotateSpeed).Release();
    SharedPFloat aimDamping = this.AimDamping;
    if (aimDamping != null)
      ((IReference) aimDamping).Release();
    SharedPFloat minimumDistance = this.MinimumDistance;
    if (minimumDistance != null)
      ((IReference) minimumDistance).Release();
    SharedPFloat maximumDistance = this.MaximumDistance;
    if (maximumDistance != null)
      ((IReference) maximumDistance).Release();
    SharedPFloat minimumFov = this.MinimumFOV;
    if (minimumFov != null)
      ((IReference) minimumFov).Release();
    SharedPFloat maximumFov = this.MaximumFOV;
    if (maximumFov == null)
      return;
    ((IReference) maximumFov).Release();
  }

  public override bool OnEnter()
  {
    if (this.IsStop != null && this.IsStop.Value)
      return true;
    this.SetCinemachineData(this.GetVirtualCameraComponent());
    return true;
  }

  public override bool OnExit()
  {
    this.ResetCameraLens();
    return true;
  }

  private CinemachineVirtualCameraBase GetVirtualCameraComponent()
  {
    if (this.Index == null || this.CanDragCamera == null)
      return (CinemachineVirtualCameraBase) null;
    CinemachineVirtualCamera virtualCamera;
    if (!Singleton<CameraManager>.instance.TryGetVirtualCamera(this.Index.Value, out virtualCamera))
      return (CinemachineVirtualCameraBase) null;
    this.RecordCameraLens();
    ((Behaviour) virtualCamera).enabled = !this.CanDragCamera.Value;
    if (!this.CanDragCamera.Value)
      return (CinemachineVirtualCameraBase) virtualCamera;
    CinemachineFreeLook virtualCameraComponent = ((Component) virtualCamera).gameObject.SafeAddComponent<CinemachineFreeLook>();
    ((Behaviour) virtualCamera).enabled = true;
    return (CinemachineVirtualCameraBase) virtualCameraComponent;
  }

  private void RecordCameraLens()
  {
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    if ((Object) mainCamera == (Object) null)
      return;
    this.m_LensSettings = LensSettings.FromCamera(mainCamera);
  }

  private void ResetCameraLens()
  {
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    if (!(bool) (Object) mainCamera)
      return;
    mainCamera.fieldOfView = this.m_LensSettings.FieldOfView;
    mainCamera.orthographicSize = this.m_LensSettings.OrthographicSize;
    mainCamera.nearClipPlane = this.m_LensSettings.NearClipPlane;
    mainCamera.farClipPlane = this.m_LensSettings.FarClipPlane;
    mainCamera.lensShift = this.m_LensSettings.LensShift;
    mainCamera.gateFit = this.m_LensSettings.GateFit;
    mainCamera.orthographic = (this.m_LensSettings).Orthographic;
    mainCamera.usePhysicalProperties = (this.m_LensSettings).IsPhysicalCamera;
    mainCamera.sensorSize = (this.m_LensSettings).SensorSize;
  }

  private void SetCinemachineData(CinemachineVirtualCameraBase cinemachine)
  {
    if ((Object) cinemachine == (Object) null)
      return;
    if (this.LookAtTarget != null && this.LookAtTarget.Value != null)
      cinemachine.LookAt = this.LookAtTarget.Value.beObject.transform;
    if (this.FollowTarget != null && this.FollowTarget.Value != null)
      cinemachine.Follow = this.FollowTarget.Value.beObject.transform;
    if (this.LookAtOffset != null)
      cinemachine.AddExtension((CinemachineExtension) new CinemachineCameraOffset()
      {
        m_Offset = this.LookAtOffset.Value,
        m_ApplyAfter = (CinemachineCore.Stage) 1,
        m_PreserveComposition = false
      });
    switch (cinemachine)
    {
      case CinemachineVirtualCamera virtualCamera:
        this.SetVirtualCameraData(virtualCamera);
        break;
      case CinemachineFreeLook freeLook:
        this.SetFreeLookData(freeLook);
        break;
    }
  }

  private void SetVirtualCameraData(CinemachineVirtualCamera virtualCamera)
  {
    if ((Object) virtualCamera == (Object) null)
      return;
    if (this.IsMainLens != null && this.IsMainLens.Value)
      virtualCamera.m_Lens = this.m_LensSettings;
    virtualCamera.AddCinemachineComponent<CinemachineFramingTransposer>();
    CinemachineGroupComposer cinemachineGroupComposer = virtualCamera.AddCinemachineComponent<CinemachineGroupComposer>();
    cinemachineGroupComposer.m_AdjustmentMode = (CinemachineGroupComposer.AdjustmentMode) 2;
    if (this.AimDamping != null)
      cinemachineGroupComposer.m_FrameDamping = this.AimDamping.Value;
    if (this.MinimumDistance != null)
      cinemachineGroupComposer.m_MinimumDistance = this.MinimumDistance.Value;
    if (this.MaximumDistance != null)
      cinemachineGroupComposer.m_MaximumDistance = this.MaximumDistance.Value;
    if (this.MinimumFOV != null)
      cinemachineGroupComposer.m_MinimumFOV = this.MinimumFOV.Value;
    if (this.MaximumFOV == null)
      return;
    cinemachineGroupComposer.m_MaximumFOV = this.MaximumFOV.Value;
  }

  private void SetFreeLookData(CinemachineFreeLook freeLook)
  {
    if ((Object) freeLook == (Object) null)
      return;
    if (this.IsMainLens != null && this.IsMainLens.Value)
      freeLook.m_Lens = this.m_LensSettings;
    if (this.RecenteringWaitTime != null && this.RecenteringTime != null)
    {
      freeLook.m_YAxisRecentering.m_enabled = true;
      freeLook.m_YAxisRecentering.m_WaitTime = this.RecenteringWaitTime.Value;
      freeLook.m_YAxisRecentering.m_RecenteringTime = this.RecenteringTime.Value;
    }
    if (this.TopRigData != null && this.TopRigData.Length == 2)
    {
      freeLook.m_Orbits[0].m_Height = this.TopRigData[0].Value;
      freeLook.m_Orbits[0].m_Radius = this.TopRigData[1].Value;
    }
    if (this.MiddleRigData != null && this.MiddleRigData.Length == 2)
    {
      freeLook.m_Orbits[1].m_Height = this.MiddleRigData[0].Value;
      freeLook.m_Orbits[1].m_Radius = this.MiddleRigData[1].Value;
    }
    if (this.BottomRigData == null || this.BottomRigData.Length != 2)
      return;
    freeLook.m_Orbits[2].m_Height = this.BottomRigData[0].Value;
    freeLook.m_Orbits[2].m_Radius = this.BottomRigData[1].Value;
  }
}
