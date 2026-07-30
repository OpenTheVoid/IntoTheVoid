// Decompiled with JetBrains decompiler
// Type: EffectEventBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class EffectEventBehaviour : PlayableBehaviour
{
  private CommonEntityData _CommonEntityData;
  private TPSFramework.CreateBeObjectSuccessCallback _OnShowEntity;
  [HideInInspector]
  public CharacterObject characterObject;
  public bool EffectFollow;
  public int EffectID;
  public EffectParentType EffectParentType;
  public Vector3 EffectPos;
  public Vector3 EffectRot;
  public bool IsLocalRot;
  public TPSData.PointType Point;
  public float Speed;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if (this._CommonEntityData != null || this.EffectID == 0)
      return;
    if (this._OnShowEntity == null)
      this._OnShowEntity = (TPSFramework.CreateBeObjectSuccessCallback) (e =>
      {
        this.SetEntityPositionAndRotation((BaseObject) e);
        this.SetParticleSystemSpeed((BaseObject) e, this.Speed);
      });
    this._CommonEntityData = EntityExtension.ShowCutSceneEntity(this.EffectID, this._OnShowEntity);
  }

  public override void OnBehaviourPause(Playable playable, FrameData info) => this.Dispose();

  public override void OnGraphStop(Playable playable) => this.Dispose();

  private void SetEntityPositionAndRotation(BaseObject e)
  {
    if ((Object) e == (Object) null)
      return;
    if (this.EffectParentType == EffectParentType.Character)
    {
      this.SetEntityWithChara(e);
    }
    else
    {
      if (this.EffectParentType != EffectParentType.Camera && this.EffectParentType != EffectParentType.FrameCamera)
        return;
      this.SetEntityWithCamera(e);
    }
  }

  private void SetEntityWithChara(BaseObject e)
  {
    if ((Object) e == (Object) null)
      return;
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    if (!(bool) (Object) characterObj)
      return;
    GameObject pointGameObject = characterObj.BeObject.GetPointGameObject(this.Point);
    if (!(bool) (Object) pointGameObject)
      return;
    Transform transform = e.transform;
    if (this.EffectFollow)
    {
      transform.SetParent(pointGameObject.transform);
      transform.localPosition = Vector3.zero;
    }
    else
      transform.position = pointGameObject.transform.position;
    transform.transform.localPosition = this.EffectPos;
    if (this.IsLocalRot)
      transform.localEulerAngles = this.EffectRot;
    else
      transform.eulerAngles = this.EffectRot;
  }

  private void SetEntityWithCamera(BaseObject e)
  {
    if ((Object) e == (Object) null)
      return;
    Camera camera = (Camera) null;
    if (this.EffectParentType == EffectParentType.Camera)
      camera = Singleton<CameraManager>.instance.MainCamera;
    else if (this.EffectParentType == EffectParentType.FrameCamera)
      camera = Singleton<CameraManager>.instance.MainCamera;
    if (!(bool) (Object) camera)
      return;
    Transform transform = e.transform;
    transform.SetParent(camera.transform);
    transform.transform.localPosition = this.EffectPos;
    if (this.IsLocalRot)
      transform.localEulerAngles = this.EffectRot;
    else
      transform.eulerAngles = this.EffectRot;
  }

  private void SetParticleSystemSpeed(BaseObject e, float speed)
  {
    if ((Object) e == (Object) null)
      return;
    foreach (ParticleSystem componentsInChild in e.GetComponentsInChildren<ParticleSystem>())
    {
      ParticleSystem.MainModule main = componentsInChild.main;
      (main).simulationSpeed = speed;
    }
  }

  private void Dispose()
  {
    if (this._CommonEntityData != null)
    {
      EntityExtension.HideEntityWithLoading(this._CommonEntityData.Id);
      this._CommonEntityData = (CommonEntityData) null;
    }
    this._OnShowEntity = (TPSFramework.CreateBeObjectSuccessCallback) null;
  }
}
