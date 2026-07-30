// Decompiled with JetBrains decompiler
// Type: CommonGetPointsInAreaComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
[Serializable]
public class CommonGetPointsInAreaComponent : CommonComponentBase
{
  public CommonGetPointsInAreaComponent.AreaType m_AreaType;
  public SharedPVector3 centerPoint;
  public SharedPInt randomNumber;
  public SharedPVector3 boxSize;
  public SharedPVector3 boxDir;
  public SharedPInt pieces;
  public SharedPVector3 randomOffset;
  public SharedPVector3[] returnPoints;

  public override void EditorInit()
  {
    this.centerPoint = SharedPVector3.Acquire();
    this.randomNumber = SharedPInt.Acquire();
    this.boxSize = SharedPVector3.Acquire();
    this.boxDir = SharedPVector3.Acquire();
    this.pieces = SharedPInt.Acquire();
    this.randomOffset = SharedPVector3.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.centerPoint?.SafeSetReferenceID(uid);
    this.randomNumber?.SafeSetReferenceID(uid);
    this.boxSize?.SafeSetReferenceID(uid);
    this.boxDir?.SafeSetReferenceID(uid);
    this.pieces?.SafeSetReferenceID(uid);
    this.randomOffset?.SafeSetReferenceID(uid);
    SharedPVector3[] returnPoints = this.returnPoints;
    if (returnPoints == null)
      return;
    returnPoints.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetPointsInAreaComponent pointsInAreaComponent = ReferencePool.Acquire<CommonGetPointsInAreaComponent>();
    pointsInAreaComponent.m_AreaType = this.m_AreaType;
    pointsInAreaComponent.centerPoint = this.centerPoint?.Copy();
    pointsInAreaComponent.randomNumber = this.randomNumber?.Copy();
    pointsInAreaComponent.boxSize = this.boxSize?.Copy();
    pointsInAreaComponent.boxDir = this.boxDir?.Copy();
    pointsInAreaComponent.pieces = this.pieces?.Copy();
    pointsInAreaComponent.randomOffset = this.randomOffset?.Copy();
    SharedPVector3[] returnPoints = this.returnPoints;
    pointsInAreaComponent.returnPoints = returnPoints != null ? returnPoints.Copy() : (SharedPVector3[]) null;
    return (IComponent) pointsInAreaComponent;
  }

  public override void Clear()
  {
    SharedPVector3 centerPoint = this.centerPoint;
    if (centerPoint != null)
      ((IReference) centerPoint).Release();
    SharedPInt randomNumber = this.randomNumber;
    if (randomNumber != null)
      ((IReference) randomNumber).Release();
    SharedPVector3 boxSize = this.boxSize;
    if (boxSize != null)
      ((IReference) boxSize).Release();
    SharedPVector3 boxDir = this.boxDir;
    if (boxDir != null)
      ((IReference) boxDir).Release();
    SharedPInt pieces = this.pieces;
    if (pieces != null)
      ((IReference) pieces).Release();
    SharedPVector3 randomOffset = this.randomOffset;
    if (randomOffset != null)
      ((IReference) randomOffset).Release();
    SharedPVector3[] returnPoints = this.returnPoints;
    if (returnPoints == null)
      return;
    returnPoints.Release();
  }

  public override bool OnEnter()
  {
    if (this.randomNumber.Value <= 0)
    {
      Debug.LogError((object) (this.OwnerExcelID.ToString() + "通用空间内随机取点组件:randomNumer 配置错误！"));
      return true;
    }
    switch (this.m_AreaType)
    {
      case CommonGetPointsInAreaComponent.AreaType.Box:
        if (this.pieces.Value <= 0)
        {
          Debug.LogError((object) (this.OwnerExcelID.ToString() + "通用空间内随机取点组件:分割数量 配置错误！"));
          return true;
        }
        if ((double) this.boxDir.Value.magnitude == 0.0)
        {
          Debug.LogError((object) (this.OwnerExcelID.ToString() + "通用空间内随机取点组件:box朝向 配置错误！"));
          return true;
        }
        int[] indexGroup1 = new int[this.randomNumber.Value];
        for (int index1 = 0; index1 < this.randomNumber.Value && this.returnPoints.Length - 1 >= index1; ++index1)
        {
          int index2;
          do
          {
            index2 = UnityEngine.Random.Range(0, this.pieces.Value * this.pieces.Value * this.pieces.Value);
          }
          while (!this.CheckNoValueInIndexGroup(index2, indexGroup1));
          indexGroup1[index1] = index2;
          this.returnPoints[index1].Value = this.GetRandomPointByIndexInBox(index2);
        }
        break;
      case CommonGetPointsInAreaComponent.AreaType.Sphere:
        Debug.LogError((object) "尚未实现的功能");
        break;
      case CommonGetPointsInAreaComponent.AreaType.Plane:
        if (this.pieces.Value <= 0)
        {
          Debug.LogError((object) (this.OwnerExcelID.ToString() + "通用空间内随机取点组件:分割数量 配置错误！"));
          return true;
        }
        if ((double) this.boxDir.Value.magnitude == 0.0)
        {
          Debug.LogError((object) (this.OwnerExcelID.ToString() + "通用空间内随机取点组件:box朝向 配置错误！"));
          return true;
        }
        int[] indexGroup2 = new int[this.randomNumber.Value];
        for (int index3 = 0; index3 < this.randomNumber.Value && this.returnPoints.Length - 1 >= index3; ++index3)
        {
          int index4;
          do
          {
            index4 = UnityEngine.Random.Range(0, this.pieces.Value * this.pieces.Value);
          }
          while (!this.CheckNoValueInIndexGroup(index4, indexGroup2));
          indexGroup2[index3] = index4;
          this.returnPoints[index3].Value = this.GetRandomPointByIndexInPlane(index4);
        }
        break;
    }
    return true;
  }

  public override bool OnExit() => true;

  private Vector3 GetRandomPointByIndexInBox(int index)
  {
    int num1 = index / (this.pieces.Value * this.pieces.Value);
    int num2 = (index - num1 * this.pieces.Value * this.pieces.Value) / this.pieces.Value;
    int num3 = index - num1 * this.pieces.Value * this.pieces.Value - num2 * this.pieces.Value;
    float x = (float) (((double) num1 + 0.5) * (double) this.boxSize.Value.x / (double) this.pieces.Value - 0.5 * (double) this.boxSize.Value.x);
    float y = (float) (((double) num2 + 0.5) * (double) this.boxSize.Value.y / (double) this.pieces.Value - 0.5 * (double) this.boxSize.Value.y);
    float z = (float) (((double) num3 + 0.5) * (double) this.boxSize.Value.z / (double) this.pieces.Value - 0.5 * (double) this.boxSize.Value.z);
    return Quaternion.Euler(this.ForwardVectorToEulerAngle(this.boxDir.Value)) * new Vector3(x, y, z) + this.centerPoint.Value + new Vector3(UnityEngine.Random.Range(-this.randomOffset.Value.x, this.randomOffset.Value.x), UnityEngine.Random.Range(-this.randomOffset.Value.y, this.randomOffset.Value.y), UnityEngine.Random.Range(-this.randomOffset.Value.z, this.randomOffset.Value.z));
  }

  private Vector3 GetRandomPointByIndexInPlane(int index)
  {
    int num1 = index / this.pieces.Value;
    int num2 = index % this.pieces.Value;
    float x = (float) (((double) num1 + 0.5) * (double) this.boxSize.Value.x / (double) this.pieces.Value - 0.5 * (double) this.boxSize.Value.x);
    float z = (float) (((double) num2 + 0.5) * (double) this.boxSize.Value.z / (double) this.pieces.Value - 0.5 * (double) this.boxSize.Value.z);
    return Quaternion.Euler(this.ForwardVectorToEulerAngle(this.boxDir.Value)) * new Vector3(x, 0.0f, z) + this.centerPoint.Value + new Vector3(UnityEngine.Random.Range(-this.randomOffset.Value.x, this.randomOffset.Value.x), UnityEngine.Random.Range(-this.randomOffset.Value.y, this.randomOffset.Value.y), UnityEngine.Random.Range(-this.randomOffset.Value.z, this.randomOffset.Value.z));
  }

  private Vector3 ForwardVectorToEulerAngle(Vector3 direction)
  {
    Vector3 zero = Vector3.zero with
    {
      x = Mathf.Acos(Mathf.Sqrt((float) (((double) direction.x * (double) direction.x + (double) direction.z * (double) direction.z) / ((double) direction.x * (double) direction.x + (double) direction.y * (double) direction.y + (double) direction.z * (double) direction.z)))) * 57.29578f
    };
    if ((double) direction.y > 0.0)
      zero.x = 360f - zero.x;
    zero.y = Mathf.Atan2(direction.x, direction.z) * 57.29578f;
    if ((double) zero.y < 0.0)
      zero.y += 180f;
    if ((double) direction.x < 0.0)
      zero.y += 180f;
    zero.z = 0.0f;
    return zero;
  }

  private bool CheckNoValueInIndexGroup(int index, int[] indexGroup)
  {
    foreach (int num in indexGroup)
    {
      if (index == num)
        return false;
    }
    return true;
  }

  public enum AreaType : byte
  {
    Box,
    Sphere,
    Plane,
  }
}
