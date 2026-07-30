// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraLookOffset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CameraLookOffset : Vector3LerpEffectComponent
{
  public int index;
  public int Priority;
  private ThirdPerson _thirdPerson;
  private const string cameraAssetPath = "Assets/ABResources/Data/Scriptables/CameraAsset";
  private PriorityVector3 priorityData;
  private bool reset;

  public override void Enter(GameObject ownerObj)
  {
  }

  public override void Exit(GameObject ownerObj)
  {
  }

  public override void OnSkillEnd(GameObject ownerObj, SkillUnitBase skillUnitBase)
  {
    if (this.reset)
    {
      this.TryGetActiveViewType();
      this._thirdPerson?.ResetLookOffset2Tween();
      this.reset = false;
    }
    this.UnInit();
  }

  public override void OnComplete(GameObject effectOwner) => this.UnInit();

  public override void OnKill(GameObject effectOwner) => this.UnInit();

  private void Play(GameObject ownerObj, float speed = 1f)
  {
    this.TryGetActiveViewType();
    if (this._thirdPerson == null)
      return;
    base.TakeEffect(ownerObj, speed);
    this.reset = true;
    if (this.priorityData != null)
    {
      this.priorityData.value = this._thirdPerson.LookOffset2;
    }
    else
    {
      this.priorityData = ReferencePool.Acquire<PriorityVector3>();
      this.priorityData.priority = this.Priority;
      this.priorityData.value = this._thirdPerson.LookOffset2;
      this._thirdPerson.AddLookOffset2(this.SkillID, this.priorityData);
      this._thirdPerson.KillLookOffset2Tween();
    }
  }

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    if (this.index == -1)
    {
      this.Play(ownerObj, speed);
    }
    else
    {
      string path = GameFramework.Utility.Text.Format<string, int>("{0}/CameraAsset{1}.asset", "Assets/ABResources/Data/Scriptables/CameraAsset", this.index);
      CameraAsset data = Singleton<CameraManager>.GetInstance().GetData(path);
      if ((Object) data != (Object) null)
      {
        if (data.cameraData != null)
        {
          this.TargetValue = data.cameraData.GetLookOffset();
          this.EndValue = data.cameraData.GetLookOffset();
        }
        this.Play(ownerObj, speed);
      }
      else
        ResourceManager.LoadAsset<CameraAsset>(path, (CallBack<CameraAsset>) (asset =>
        {
          Singleton<CameraManager>.GetInstance().AddData(path, asset);
          if (asset.cameraData != null)
          {
            this.TargetValue = asset.cameraData.GetLookOffset();
            this.EndValue = asset.cameraData.GetLookOffset();
          }
          this.Play(ownerObj, speed);
        }));
    }
  }

  private void TryGetActiveViewType()
  {
    if (this._thirdPerson != null && (Object) this._thirdPerson.GameObject != (Object) null)
      return;
    this._thirdPerson = (ThirdPerson) Singleton<CameraManager>.instance.CameraController.ActiveViewType;
  }

  public override Vector3 Getter()
  {
    PriorityVector3 priorityData = this.priorityData;
    return priorityData == null ? Vector3.zero : priorityData.value;
  }

  public override void Setter(Vector3 val)
  {
    if (this.priorityData == null)
      return;
    this.priorityData.value = val;
  }

  private void UnInit()
  {
    if (this.priorityData == null)
      return;
    this.TryGetActiveViewType();
    this._thirdPerson?.RemoveLookOffset2(this.priorityData);
    PriorityVector3 priorityData = this.priorityData;
    if (priorityData != null)
      ((IReference) priorityData).Release();
    this.priorityData = (PriorityVector3) null;
  }

  protected override Vector3 GetTargetValue(GameObject ownerObj)
  {
    return new Vector3(this.TargetValue.x, this.TargetValue.y * this.ApplyScaleLink(ownerObj), this.TargetValue.z);
  }

  protected override Vector3 GetEndValue(GameObject ownerObj)
  {
    return new Vector3(this.EndValue.x, this.EndValue.y * this.ApplyScaleLink(ownerObj), this.EndValue.z);
  }

  private float ApplyScaleLink(GameObject ownerObj)
  {
    float num = 1f;
    Transform transform = (Object) ownerObj != (Object) null ? ownerObj.transform : (Transform) null;
    if ((Object) transform == (Object) null)
    {
      SelfObject characterObj = Singleton<CharacterManager>.instance?.CharacterObj;
      transform = (Object) characterObj != (Object) null ? characterObj.transform : (Transform) null;
    }
    if ((Object) transform != (Object) null)
      num = transform.lossyScale.y;
    return num;
  }
}
