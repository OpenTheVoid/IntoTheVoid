// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ShoulderShootingAimHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class ShoulderShootingAimHelper
{
  private CameraOffsetType prevOffsetIndex;
  public CameraManager _CameraManager;
  private float lerpTime;
  private Vector3 ShootingPosBeforeChange;
  private Vector3 ShootingShoulderCamPos;
  private CameraInfo curCameraInfo;
  private Quaternion startQuat = Quaternion.identity;

  public ShoulderShootingAimHelper(CameraManager cameraManager)
  {
    this._CameraManager = cameraManager;
  }

  public bool changeShoulderShootingFlag { private set; get; }

  public void TryLockCrossHairPos(CameraInfo cameraData, CameraOffsetType offsetIndex)
  {
    this.lerpTime = 0.0f;
    this.startQuat = Quaternion.identity;
    this.curCameraInfo = cameraData;
    int num = this.prevOffsetIndex != CameraOffsetType.Walk || offsetIndex != CameraOffsetType.Focus ? (this.prevOffsetIndex != CameraOffsetType.Focus ? 0 : (offsetIndex == CameraOffsetType.Walk ? 1 : 0)) : 1;
    this.prevOffsetIndex = offsetIndex;
    if (num == 0)
    {
      this.changeShoulderShootingFlag = false;
    }
    else
    {
      Opsive.UltimateCharacterController.Camera.CameraController cameraController = this._CameraManager.CameraController;
      UnityEngine.Camera mainCamera = this._CameraManager.MainCamera;
      if (!(cameraController.ActiveViewType is ThirdPerson activeViewType))
        return;
      Vector3 crosshairTargetPoint = Utility.GetCrosshairTargetPoint(-1);
      if (crosshairTargetPoint == Vector3.zero)
        return;
      Vector3 vector3_1 = this._CameraManager.ApplyScaleLink(cameraData.lookOffset) - activeViewType.LookOffset;
      Vector3 vector3_2 = cameraData.anchorOffset - cameraController.AnchorOffset;
      Vector3 vector3_3 = mainCamera.transform.position + (vector3_1.x + vector3_2.x) * mainCamera.transform.right + (vector3_1.y + vector3_2.y) * mainCamera.transform.up + (vector3_1.z + vector3_2.z) * mainCamera.transform.forward;
      this.ShootingPosBeforeChange = crosshairTargetPoint;
      this.ShootingShoulderCamPos = vector3_3;
      this.changeShoulderShootingFlag = true;
    }
  }

  public Quaternion GetTargetRot(Quaternion cameraRotation)
  {
    if (!this.changeShoulderShootingFlag)
      return cameraRotation;
    if (this.startQuat == Quaternion.identity)
      this.startQuat = cameraRotation;
    Quaternion targetRot = Quaternion.LookRotation(this.ShootingPosBeforeChange - this.ShootingShoulderCamPos, cameraRotation * Vector3.up);
    this.lerpTime += Time.deltaTime;
    if (!this.IsQuaternionWithinRange(this.startQuat, targetRot, cameraRotation))
    {
      this.Cancel();
      return cameraRotation;
    }
    if ((double) this.lerpTime <= (double) this.curCameraInfo.lerpTimer - 0.0099999997764825821)
      return Quaternion.Lerp(this.startQuat, targetRot, this.lerpTime / this.curCameraInfo.lerpTimer);
    this.Cancel();
    return targetRot;
  }

  public void Cancel()
  {
    this.lerpTime = 0.0f;
    this.startQuat = Quaternion.identity;
    this.changeShoulderShootingFlag = false;
  }

  private bool IsQuaternionWithinRange(Quaternion start, Quaternion end, Quaternion test)
  {
    Quaternion b1 = Quaternion.Inverse(start) * end;
    Quaternion b2 = Quaternion.Inverse(start) * test;
    float num = Quaternion.Angle(Quaternion.identity, b1);
    return (double) Quaternion.Angle(Quaternion.identity, b2) <= (double) num;
  }
}
