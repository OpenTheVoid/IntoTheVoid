// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraRecoil_VFX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CameraRecoil_VFX : EffectComponent
{
  private ThirdPerson thirdPerson;
  public Vector3 positionMin;
  public Vector3 positionMax;
  public int posFrames;
  public float posStiffness = 0.5f;
  public float posDamping = 0.5f;
  public float posRestAccumulation;
  public Vector3 rotationMin;
  public Vector3 rotationMax;
  public int rotFrames;
  public float rotStiffness = 0.5f;
  public float rotDamping = 0.5f;
  public float rotRestAccumulation;
  public ExtraRecoilBase focusRecoil;

  public Vector3 Positional
  {
    get
    {
      return new Vector3(Random.Range(this.positionMin.x, this.positionMax.x), Random.Range(this.positionMin.y, this.positionMax.y), Random.Range(this.positionMin.z, this.positionMax.z));
    }
  }

  public Vector3 Rotational
  {
    get
    {
      return new Vector3(Random.Range(this.rotationMin.x, this.rotationMax.x), Random.Range(this.rotationMin.y, this.rotationMax.y), Random.Range(this.rotationMin.z, this.rotationMax.z));
    }
  }

  public override void Enter(GameObject ownerObj)
  {
  }

  public override void Exit(GameObject ownerObj)
  {
  }

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    if (!this.CheckCamera())
      return;
    ExtraRecoilBase focusRecoil = this.focusRecoil;
    if ((focusRecoil != null ? (focusRecoil.Condition(ownerObj) ? 1 : 0) : 0) != 0)
      this.focusRecoil.Invoke(this.thirdPerson, ownerObj);
    else if ((double) this.posDamping == 0.0 || (double) this.rotDamping == 0.0)
      LogManager.LogError($"@策划,请检查后坐力组件,{ownerObj.name}  damp = 0!!!");
    else
      this.Recoil(ownerObj);
  }

  private void Recoil(GameObject ownerObj)
  {
    BeUnit beUnit = ownerObj.TryGetBeUnit();
    // ISSUE: explicit non-virtual call
    float num1 = beUnit != null ? (beUnit.GetAttrValue(AttributeType.HoriRecoilFix, AttributeStateType.Final, false)) : 1f;
    // ISSUE: explicit non-virtual call
    float num2 = beUnit != null ? (beUnit.GetAttrValue(AttributeType.VertRecoilFix, AttributeStateType.Final, false)) : 1f;
    Vector3 positional = this.Positional;
    Vector3 rotational = this.Rotational;
    Vector3 force1 = new Vector3(positional.x * num1, positional.y * num2, positional.z * num1);
    Vector3 force2 = new Vector3(rotational.x * num2, rotational.y * num1, rotational.z * num2);
    this.thirdPerson.SecondaryPositionSpring.ClearDelayEvent();
    this.thirdPerson.SetSecondaryPositionSpring(this.posStiffness, this.posDamping);
    this.thirdPerson.AddSecondaryPositionalForce(force1, this.posFrames, this.posRestAccumulation);
    this.thirdPerson.SecondaryRotationSpring.ClearDelayEvent();
    this.thirdPerson.SetSecondaryRotationSpring(this.rotStiffness, this.rotDamping);
    this.thirdPerson.AddSecondaryRotationalForce(force2, this.rotFrames, this.rotRestAccumulation);
  }

  private bool CheckCamera()
  {
    if (this.thirdPerson != null && !((Object) this.thirdPerson.GameObject == (Object) null) || !(Singleton<CameraManager>.instance.CameraController.ActiveViewType is ThirdPerson activeViewType))
      return true;
    this.thirdPerson = activeViewType;
    return true;
  }
}
