// Decompiled with JetBrains decompiler
// Type: CommonNeoProjectilePredictionComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonNeoProjectilePredictionComponent : CommonComponentBase
{
  public SharedPVector3 mStartPos;
  public SharedPBeUnit mTargetUnit;
  public TPSData.PointType pointType;
  public SharedPFloat m_horizontalSpeed;
  public SharedPFloat m_Gravity;
  public SharedPFloat mTime;
  public SharedPVector3 mPredictedPos;
  public SharedPFloat angle;

  public override void EditorInit()
  {
    this.mStartPos = SharedPVector3.Acquire();
    this.mTargetUnit = SharedPBeUnit.Acquire();
    this.m_horizontalSpeed = SharedPFloat.Acquire();
    this.m_Gravity = SharedPFloat.Acquire();
    this.mTime = SharedPFloat.Acquire();
    this.mPredictedPos = SharedPVector3.Acquire();
    this.angle = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.mStartPos?.SafeSetReferenceID(uid);
    this.mTargetUnit?.SafeSetReferenceID(uid);
    this.m_horizontalSpeed?.SafeSetReferenceID(uid);
    this.m_Gravity?.SafeSetReferenceID(uid);
    this.mTime?.SafeSetReferenceID(uid);
    this.mPredictedPos?.SafeSetReferenceID(uid);
    this.angle?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonNeoProjectilePredictionComponent predictionComponent = ReferencePool.Acquire<CommonNeoProjectilePredictionComponent>();
    predictionComponent.mStartPos = this.mStartPos?.Copy();
    predictionComponent.mTargetUnit = this.mTargetUnit?.Copy();
    predictionComponent.pointType = this.pointType;
    predictionComponent.m_horizontalSpeed = this.m_horizontalSpeed?.Copy();
    predictionComponent.m_Gravity = this.m_Gravity?.Copy();
    predictionComponent.mTime = this.mTime?.Copy();
    predictionComponent.mPredictedPos = this.mPredictedPos?.Copy();
    predictionComponent.angle = this.angle?.Copy();
    return (IComponent) predictionComponent;
  }

  public override void Clear()
  {
    SharedPVector3 mStartPos = this.mStartPos;
    if (mStartPos != null)
      ((IReference) mStartPos).Release();
    SharedPBeUnit mTargetUnit = this.mTargetUnit;
    if (mTargetUnit != null)
      ((IReference) mTargetUnit).Release();
    SharedPFloat horizontalSpeed = this.m_horizontalSpeed;
    if (horizontalSpeed != null)
      ((IReference) horizontalSpeed).Release();
    SharedPFloat gravity = this.m_Gravity;
    if (gravity != null)
      ((IReference) gravity).Release();
    SharedPFloat mTime = this.mTime;
    if (mTime != null)
      ((IReference) mTime).Release();
    SharedPVector3 mPredictedPos = this.mPredictedPos;
    if (mPredictedPos != null)
      ((IReference) mPredictedPos).Release();
    SharedPFloat angle = this.angle;
    if (angle == null)
      return;
    ((IReference) angle).Release();
  }

  public override bool OnEnter()
  {
    SharedPFloat horizontalSpeed = this.m_horizontalSpeed;
    float num1 = horizontalSpeed != null ? horizontalSpeed.GetValue() : 0.0f;
    SharedPFloat gravity = this.m_Gravity;
    float num2 = gravity != null ? gravity.GetValue() : 0.0f;
    if (this.mStartPos == null)
    {
      LogManager.LogError($"(新)弹道预测组件 {this.Self.ExcelID}：创建位置不能为空");
      return false;
    }
    if (this.mTargetUnit == null)
    {
      LogManager.LogError($"(新)弹道预测组件 {this.Self.ExcelID}：预测目标不能为空");
      return false;
    }
    if ((double) num1 == 0.0)
    {
      LogManager.LogError($"(新)弹道预测组件 {this.Self.ExcelID}：水平初速度不能为空或0");
      return false;
    }
    if ((double) num2 < 0.0)
    {
      LogManager.LogError($"(新)弹道预测组件 {this.Self.ExcelID}：重力不能为空或小于0");
      return false;
    }
    Vector3 vector3_1 = this.mStartPos.GetValue();
    BeUnit beUnit = this.mTargetUnit.GetValue();
    if ((Object) beUnit?.beObject == (Object) null)
      return false;
    Vector3 pointPos = beUnit.beObject.GetPointPos(this.pointType);
    Vector3[] positionBuffer = beUnit.beObject.PositionBuffer;
    if (positionBuffer == null)
    {
      LogManager.LogError($"(新)弹道预测组件 单位{beUnit.ExcelID}没有位置缓存信息");
      return false;
    }
    if (positionBuffer.Length < 2)
    {
      LogManager.LogError($"(新)弹道预测组件 单位{beUnit.ExcelID}的位置缓存信息太少");
      return false;
    }
    Vector3[] vector3Array = new Vector3[positionBuffer.Length - 1];
    for (int index = 0; index < vector3Array.Length; ++index)
      vector3Array[index] = (positionBuffer[index] - positionBuffer[index + 1]) / beUnit.beObject.RecordIntervalTime;
    Vector3 vector3_2 = Vector3.zero + vector3Array[0] * 4f;
    for (int index = 1; index < vector3Array.Length; ++index)
      vector3_2 += vector3Array[index] * 2f;
    Vector3 v = vector3_2 / (float) (4 + (positionBuffer.Length - 1) * 2);
    Vector3 vector3_3 = v.WithY(0.0f);
    float magnitude = vector3_3.magnitude;
    float num3;
    if ((double) magnitude != (double) num1)
    {
      float num4 = (float) ((double) magnitude * (double) magnitude - (double) num1 * (double) num1);
      vector3_3 = pointPos - vector3_1;
      float num5 = (float) (2.0 * (double) vector3_3.magnitude) * magnitude;
      vector3_3 = pointPos - vector3_1;
      float num6 = Mathf.Pow(vector3_3.magnitude, 2f);
      if ((double) num5 * (double) num5 - 4.0 * (double) num4 * (double) num6 < 0.0)
      {
        num3 = 0.0f;
      }
      else
      {
        num3 = (float) ((-(double) num5 - (double) Mathf.Sqrt((float) ((double) num5 * (double) num5 - 4.0 * (double) num4 * (double) num6))) / (double) num4 / 2.0);
        if ((double) num3 < 0.0)
          num3 = (float) ((-(double) num5 + (double) Mathf.Sqrt((float) ((double) num5 * (double) num5 - 4.0 * (double) num4 * (double) num6))) / (double) num4 / 2.0);
      }
    }
    else
    {
      vector3_3 = pointPos - vector3_1;
      double num7 = -2.0 * (double) vector3_3.magnitude * (double) num1;
      vector3_3 = pointPos - vector3_1;
      double num8 = (double) Mathf.Pow(vector3_3.magnitude, 2f);
      num3 = (float) (num7 / num8);
    }
    Vector3 vector3_4 = pointPos + v * num3 - vector3_1;
    Vector3 vector3_5 = vector3_1 + vector3_4;
    this.mTime?.SetValue(num3);
    this.mPredictedPos?.SetValue(vector3_5);
    if ((double) num3 != 0.0)
    {
      float num9 = beUnit is CharacterUnit characterUnit ? characterUnit.beObject.CharacterLocomotion.GravityMagnitude : 9.8f;
      this.angle?.SetValue(Mathf.Atan(Mathf.Abs((float) ((double) pointPos.y / (double) num3 + (double) v.y - (double) vector3_1.y / (double) num3 + 0.5 * (double) num9 - 0.5 * (double) num2) / num1)) * 57.29578f);
    }
    else
      this.angle?.SetValue(0.0f);
    return true;
  }

  public override bool OnExit() => true;
}
