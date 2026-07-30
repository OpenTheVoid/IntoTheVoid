// Decompiled with JetBrains decompiler
// Type: GameObjectEventBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using System;
using TPS.RunTime;
using TPS.Spawner;
using TPSData;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class GameObjectEventBehaviour : PlayableBehaviour
{
  public GameObject Target;
  public GameObjectEventEnum Mode;
  public Vector3 Position;
  public Quaternion Rotation;
  public string EnemyUID;
  public bool IsActive;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if ((UnityEngine.Object) this.Target == (UnityEngine.Object) null)
      return;
    switch (this.Mode)
    {
      case GameObjectEventEnum.Default:
        this.Target.CustomActive(this.IsActive);
        break;
      case GameObjectEventEnum.Zero:
        this.Target.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        goto case GameObjectEventEnum.Default;
      case GameObjectEventEnum.Character:
        this.SetTargetWithChara();
        goto case GameObjectEventEnum.Default;
      case GameObjectEventEnum.Custom:
        this.SetTarget();
        goto case GameObjectEventEnum.Default;
      case GameObjectEventEnum.Enemy:
        this.SetTargetWithEnemy();
        goto case GameObjectEventEnum.Default;
      case GameObjectEventEnum.MainCamera:
        this.SetTargetWithCamera();
        goto case GameObjectEventEnum.Default;
      default:
        throw new ArgumentOutOfRangeException("Mode", (object) this.Mode, (string) null);
    }
  }

  private void SetTargetWithChara()
  {
    Transform transform = Singleton<CharacterManager>.instance.CharacterObj?.transform;
    if (!(bool) (UnityEngine.Object) transform)
      return;
    this.Target.transform.SetPositionAndRotation(transform.position, transform.rotation);
  }

  private void SetTargetWithEnemy()
  {
    if (string.IsNullOrEmpty(this.EnemyUID))
      return;
    SpawnerPerformerGroup performerGroup = TimelineManager.GetPerformerGroup();
    if ((UnityEngine.Object) performerGroup == (UnityEngine.Object) null)
      return;
    BeObject objectById = performerGroup.GetObjectById(this.EnemyUID);
    if ((UnityEngine.Object) objectById == (UnityEngine.Object) null)
      return;
    this.Target.transform.SetPositionAndRotation(objectById.transform.position, objectById.transform.rotation);
  }

  private void SetTarget()
  {
    this.Target.transform.SetPositionAndRotation(this.Position, this.Rotation);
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
    this.Target.transform.SetPositionAndRotation(anchor.position + anchorOffset + vector3.x * anchor.right + vector3.y * anchor.up + vector3.z * anchor.forward, anchor.rotation);
  }
}
