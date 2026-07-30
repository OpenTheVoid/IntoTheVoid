// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DynamicFrameMotionData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime.Spline;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class DynamicFrameMotionData
{
  [SerializeField]
  private readonly Vector3[] _perFrameMotionData;
  public CurveType CurveType;
  public int duration;
  private Dictionary<int, Vector3> perFramePos;
  public DynamicVector3 position;
  public int startFrame;
  public AnimationCurve YScaleCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);

  public DynamicFrameMotionData(
    int startFrame,
    int duration,
    DynamicVector3 pos,
    Vector3[] perFrameMotionData,
    CurveType curveType,
    AnimationCurve yScaleCurve)
  {
    this.position = pos;
    this.startFrame = startFrame;
    this.duration = duration;
    this._perFrameMotionData = perFrameMotionData;
    this.CurveType = curveType;
    this.YScaleCurve = yScaleCurve;
  }

  public Vector3 GetDynamicPos(int excelID, int uid) => this.position.GetValue(excelID, uid);

  public bool CalDeltaPos(
    int excelID,
    int uid,
    Vector3 rootPos,
    ref Dictionary<int, Vector3> perFramePos)
  {
    if (!this.position.InvalidHashKey())
      return false;
    if (this._perFrameMotionData == null || this._perFrameMotionData.Length == 0)
    {
      LogManager.LogError($"_perFrameMotionData 配置错误 {excelID} ,uid {uid} ");
      return false;
    }
    Vector3 dynamicPos = this.GetDynamicPos(excelID, uid);
    if (dynamicPos == Vector3.zero)
      return false;
    if (this.CurveType == CurveType.KeyFrame)
    {
      Vector3[] perFrameMotionData = new Vector3[this._perFrameMotionData.Length];
      Vector3 vector3_1 = this._perFrameMotionData[0];
      for (int startFrame = this.startFrame; startFrame < this.startFrame + this.duration; ++startFrame)
      {
        Vector3 vector3_2 = this._perFrameMotionData[startFrame - this.startFrame];
        vector3_1 += vector3_2;
        perFrameMotionData[startFrame - this.startFrame] = vector3_1;
      }
      Singleton<SplineManager>.GetInstance().CalFramePos(perFrameMotionData, this.startFrame, this.duration, rootPos, dynamicPos, this.YScaleCurve, ref perFramePos);
    }
    else
      Singleton<SplineManager>.GetInstance().CalFramePos(this._perFrameMotionData, this.startFrame, this.duration, rootPos, dynamicPos, this.YScaleCurve, ref perFramePos);
    return true;
  }
}
