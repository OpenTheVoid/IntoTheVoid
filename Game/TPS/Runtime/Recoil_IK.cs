// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Recoil_IK
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using System;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class Recoil_IK : IKSettingBase
{
  public bool EnableToggle = true;
  [SerializeField]
  public Recoil_IK.CameraRecoil CameraRecoilData;
  private RootMotion.FinalIK.Recoil _recoilIK;
  public float BlendTime;
  public float Weight;
  public bool TwoHanded;
  public float MagnitudeRandom;
  public AnimationCurve RecoilWeight;
  public Vector3 RotationRandom;
  public Vector3 handRotationOffset;
  public RootMotion.FinalIK.Recoil.RecoilOffset[] offsets;
  public float Magnitude;

  private RootMotion.FinalIK.Recoil TryGetRecoilIK(AnimatorMonitor monitor)
  {
    if ((UnityEngine.Object) this._recoilIK == (UnityEngine.Object) null)
      this._recoilIK = monitor.gameObject.GetComponent<RootMotion.FinalIK.Recoil>();
    return this._recoilIK;
  }

  public override void Update(AnimatorMonitor monitor)
  {
    if (this.Disable())
      return;
    this._recoilIK = this.TryGetRecoilIK(monitor);
    if ((UnityEngine.Object) this._recoilIK == (UnityEngine.Object) null)
    {
      LogManager.LogError("@策划 未配置 Recoil 组件");
    }
    else
    {
      this._recoilIK.weight = this.Weight;
      this._recoilIK.blendTime = this.BlendTime;
      this._recoilIK.twoHanded = this.TwoHanded;
      this._recoilIK.magnitudeRandom = this.MagnitudeRandom;
      this._recoilIK.recoilWeight = this.RecoilWeight;
      this._recoilIK.rotationRandom = this.RotationRandom;
      this._recoilIK.handRotationOffset = this.handRotationOffset;
      this._recoilIK.offsets = this.offsets;
      this._recoilIK.Fire(this.Magnitude);
      if (this.CameraRecoilData == null)
        return;
      this.CameraRecoilData.TakeEffect(monitor);
    }
  }

  protected bool Disable() => !this.EnableToggle;

  [Serializable]
  public class CameraRecoil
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

    public Vector3 Positional
    {
      get
      {
        return new Vector3(UnityEngine.Random.Range(this.positionMin.x, this.positionMax.x), UnityEngine.Random.Range(this.positionMin.y, this.positionMax.y), UnityEngine.Random.Range(this.positionMin.z, this.positionMax.z));
      }
    }

    public Vector3 Rotational
    {
      get
      {
        return new Vector3(UnityEngine.Random.Range(this.rotationMin.x, this.rotationMax.x), UnityEngine.Random.Range(this.rotationMin.y, this.rotationMax.y), UnityEngine.Random.Range(this.rotationMin.z, this.rotationMax.z));
      }
    }

    public void TakeEffect(AnimatorMonitor monitor, float speed = 1f)
    {
      if (!this.CheckCamera() || (double) this.posDamping == 0.0 || (double) this.rotDamping == 0.0)
        return;
      this.Recoil(monitor);
    }

    private bool CheckCamera()
    {
      if (this.thirdPerson != null && !((UnityEngine.Object) this.thirdPerson.GameObject == (UnityEngine.Object) null) || !(Singleton<CameraManager>.instance.CameraController.ActiveViewType is ThirdPerson activeViewType))
        return true;
      this.thirdPerson = activeViewType;
      return true;
    }

    private void Recoil(AnimatorMonitor monitor)
    {
      BeUnit beUnit = monitor.gameObject.TryGetBeUnit();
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
  }
}
