// Decompiled with JetBrains decompiler
// Type: CommonTransformEulerAngleToSharedPVector3EachOtherComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonTransformEulerAngleToSharedPVector3EachOtherComponent : CommonComponentBase
{
  public CommonTransformEulerAngleToSharedPVector3EachOtherComponent.TransformType transformType;
  public SharedPVector3 input;
  public SharedPVector3 startRotSpaceDynamic;
  public SharedPVector3 output;

  public override void EditorInit()
  {
    this.input = SharedPVector3.Acquire();
    this.output = SharedPVector3.Acquire();
    this.startRotSpaceDynamic = SharedPVector3.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.input?.SafeSetReferenceID(uid);
    this.output?.SafeSetReferenceID(uid);
    this.startRotSpaceDynamic?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonTransformEulerAngleToSharedPVector3EachOtherComponent eachOtherComponent = ReferencePool.Acquire<CommonTransformEulerAngleToSharedPVector3EachOtherComponent>();
    eachOtherComponent.transformType = this.transformType;
    eachOtherComponent.input = this.input?.Copy();
    eachOtherComponent.output = this.output?.Copy();
    eachOtherComponent.startRotSpaceDynamic = this.startRotSpaceDynamic?.Copy();
    return (IComponent) eachOtherComponent;
  }

  public override void Clear()
  {
    SharedPVector3 input = this.input;
    if (input != null)
      ((IReference) input).Release();
    SharedPVector3 output = this.output;
    if (output != null)
      ((IReference) output).Release();
    SharedPVector3 startRotSpaceDynamic = this.startRotSpaceDynamic;
    if (startRotSpaceDynamic == null)
      return;
    ((IReference) startRotSpaceDynamic).Release();
  }

  public override bool OnEnter()
  {
    if (this.transformType == CommonTransformEulerAngleToSharedPVector3EachOtherComponent.TransformType.欧拉角转前方向量)
      this.output.SetValue(this.EulerAngle2ForwardVector(this.input.GetValue()));
    else if (this.transformType == CommonTransformEulerAngleToSharedPVector3EachOtherComponent.TransformType.前方向量转欧拉角)
      this.output.SetValue(this.ForwardVectorToEulerAngle(this.input.GetValue()));
    return true;
  }

  public override bool OnExit() => true;

  private Vector3 EulerAngle2ForwardVector(Vector3 eulerAngle)
  {
    if (float.IsNaN(eulerAngle.x) || float.IsNaN(eulerAngle.y) || float.IsNaN(eulerAngle.z) || float.IsInfinity(eulerAngle.x) || float.IsInfinity(eulerAngle.y) || float.IsInfinity(eulerAngle.z))
    {
      LogManager.LogError($"{this.OwnerExcelID}Invalid eulerAngle input: {eulerAngle}");
      return Vector3.zero;
    }
    eulerAngle.x = Mathf.Repeat(eulerAngle.x, 360f);
    eulerAngle.y = Mathf.Repeat(eulerAngle.y, 360f);
    eulerAngle.z = Mathf.Repeat(eulerAngle.z, 360f);
    Vector3 vector3 = new Vector3(0.0f, 0.0f, 1f);
    return (Quaternion.Euler(eulerAngle) * vector3).normalized;
  }

  private Vector3 ForwardVectorToEulerAngle(Vector3 direction)
  {
    Vector3 eulerAngle = Vector3.zero with
    {
      x = Mathf.Acos(Mathf.Sqrt((float) (((double) direction.x * (double) direction.x + (double) direction.z * (double) direction.z) / ((double) direction.x * (double) direction.x + (double) direction.y * (double) direction.y + (double) direction.z * (double) direction.z)))) * 57.29578f
    };
    if ((double) direction.y > 0.0)
      eulerAngle.x = 360f - eulerAngle.x;
    eulerAngle.y = Mathf.Atan2(direction.x, direction.z) * 57.29578f;
    if ((double) eulerAngle.y < 0.0)
      eulerAngle.y += 180f;
    if ((double) direction.x < 0.0)
      eulerAngle.y += 180f;
    eulerAngle.z = 0.0f;
    if (this.startRotSpaceDynamic != null)
    {
      if (direction == Vector3.zero)
        direction = new Vector3(0.0f, 0.0f, 0.0001f);
      Quaternion quaternion = Quaternion.LookRotation(direction);
      ref Quaternion local = ref quaternion;
      Vector3 eulerAngles = local.eulerAngles;
      SharedPVector3 startRotSpaceDynamic = this.startRotSpaceDynamic;
      Vector3 vector3 = startRotSpaceDynamic != null ? startRotSpaceDynamic.Value : Vector3.zero;
      local.eulerAngles = eulerAngles + vector3;
      eulerAngle = quaternion.eulerAngles;
    }
    return eulerAngle;
  }

  public enum TransformType : byte
  {
    欧拉角转前方向量,
    前方向量转欧拉角,
  }
}
