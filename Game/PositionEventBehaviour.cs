// Decompiled with JetBrains decompiler
// Type: PositionEventBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using System;
using TPS.RunTime;
using TPS.Spawner;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class PositionEventBehaviour : PlayableBehaviour
{
  public string enemyUID;
  public bool isActive;
  public TargetEnum mode;
  public Vector3 position;
  public Quaternion rotation;
  public GameObject targetObj;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if ((UnityEngine.Object) this.targetObj == (UnityEngine.Object) null)
      return;
    switch (this.mode)
    {
      case TargetEnum.Default:
        if (!(bool) (UnityEngine.Object) this.targetObj)
          break;
        this.targetObj.CustomActive(this.isActive);
        break;
      case TargetEnum.Zero:
        this.targetObj.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        goto case TargetEnum.Default;
      case TargetEnum.Character:
        this.SetTargetWithChara();
        goto case TargetEnum.Default;
      case TargetEnum.Custom:
        this.SetTarget();
        goto case TargetEnum.Default;
      case TargetEnum.Enemy:
        this.SetTargetWithEnemy();
        goto case TargetEnum.Default;
      case TargetEnum.MainCamera:
        this.SetTargetWithCamera();
        goto case TargetEnum.Default;
      default:
        throw new ArgumentOutOfRangeException("mode", (object) this.mode, (string) null);
    }
  }

  private void SetTargetWithChara()
  {
    Transform transform = Singleton<CharacterManager>.instance.CharacterObj?.transform;
    if (!(bool) (UnityEngine.Object) transform)
      return;
    this.targetObj.transform.SetPositionAndRotation(transform.position, transform.rotation);
  }

  private void SetTargetWithEnemy()
  {
    if (this.enemyUID == string.Empty)
      return;
    SpawnerPerformerGroup performerGroup = TimelineManager.GetPerformerGroup();
    if ((UnityEngine.Object) performerGroup == (UnityEngine.Object) null)
      return;
    BeObject objectById = performerGroup.GetObjectById(this.enemyUID);
    if ((UnityEngine.Object) objectById == (UnityEngine.Object) null)
      return;
    this.targetObj.transform.SetPositionAndRotation(objectById.transform.position, objectById.transform.rotation);
  }

  private void SetTarget()
  {
    this.targetObj.transform.SetPositionAndRotation(this.position, this.rotation);
  }

  private void SetTargetWithCamera()
  {
    Transform transform = Singleton<CameraManager>.instance.MainCamera.transform;
    if (!(bool) (UnityEngine.Object) transform)
      return;
    ThirdPerson activeViewType = (ThirdPerson) Singleton<CameraManager>.instance.CameraController.ActiveViewType;
    Opsive.UltimateCharacterController.Camera.CameraController component = transform.GetComponent<Opsive.UltimateCharacterController.Camera.CameraController>();
    if (!(bool) (UnityEngine.Object) component || activeViewType == null)
      return;
    Transform anchor = component.Anchor;
    Vector3 anchorOffset = component.AnchorOffset;
    Vector3 vector3 = activeViewType.LookOffset + activeViewType.UpdateLookOffset2();
    this.targetObj.transform.SetPositionAndRotation(anchor.position + anchorOffset + vector3.x * anchor.right + vector3.y * anchor.up + vector3.z * anchor.forward, anchor.rotation);
  }
}
