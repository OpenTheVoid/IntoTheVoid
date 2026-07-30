// Decompiled with JetBrains decompiler
// Type: CameraControlPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class CameraControlPlayable : PlayableAsset
{
  [Header("FOV")]
  public bool setFOV;
  public bool fovIsAdd;
  public float fieldOfView;
  [Header("偏移")]
  public bool setOffset;
  public bool offsetIsAdd;
  public Vector3 lookOffset;
  [Header("CullingMask")]
  public bool setCullingMask;
  public LayerMask cullingMask = (LayerMask) LayerManager.Default;
  private CameraControlBehaviour _cameraControlBehaviour;
  [HideInInspector]
  public ThirdPerson thirdPerson;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<CameraControlBehaviour> playable = ScriptPlayable<CameraControlBehaviour>.Create(graph);
    CameraControlBehaviour behaviour = playable.GetBehaviour();
    if (Singleton<CameraManager>.instance != null && (Object) Singleton<CameraManager>.instance.CameraController != (Object) null && Singleton<CameraManager>.instance.CameraController.ActiveViewType != null)
      behaviour.thirdPerson = (ThirdPerson) Singleton<CameraManager>.GetInstance().CameraController.ActiveViewType;
    behaviour.setFOV = this.setFOV;
    behaviour.fovIsAdd = this.fovIsAdd;
    behaviour.fieldOfView = this.fieldOfView;
    behaviour.setOffset = this.setOffset;
    behaviour.offsetIsAdd = this.offsetIsAdd;
    behaviour.lookOffset = this.lookOffset;
    behaviour.setCullingMask = this.setCullingMask;
    behaviour.cullingMask = this.cullingMask;
    return (Playable) playable;
  }

  public void ResetBehaviourData()
  {
    if (this._cameraControlBehaviour == null)
      return;
    this._cameraControlBehaviour.thirdPerson = this.thirdPerson;
    this._cameraControlBehaviour.setFOV = this.setFOV;
    this._cameraControlBehaviour.fovIsAdd = this.fovIsAdd;
    this._cameraControlBehaviour.fieldOfView = this.fieldOfView;
    this._cameraControlBehaviour.setOffset = this.setOffset;
    this._cameraControlBehaviour.offsetIsAdd = this.offsetIsAdd;
    this._cameraControlBehaviour.lookOffset = this.lookOffset;
    this._cameraControlBehaviour.setCullingMask = this.setCullingMask;
    this._cameraControlBehaviour.cullingMask = this.cullingMask;
  }
}
