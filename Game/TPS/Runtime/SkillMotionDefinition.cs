// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillMotionDefinition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SkillMotionDefinition
{
  [SerializeField]
  public RayCastCheck CheckCond;
  [SerializeField]
  public int Duration;
  [SerializeField]
  public Dictionary<int, TPS.RunTime.DynamicFrameMotionData> DynamicFrameMotionData;
  public Dictionary<int, FrameMotionData> PerFrameMotionData;
  [SerializeField]
  public int StarFrame;
  public bool UseAstarPath;

  public int EndFrame => this.StarFrame + this.Duration;

  public RayCastCheck GetCheckCond() => this.CheckCond;

  public void SaveDynamicFrameMotionData(Dictionary<int, TPS.RunTime.DynamicFrameMotionData> datas)
  {
    this.DynamicFrameMotionData = datas;
  }

  public bool RootMotionCanStart(int targetFrame)
  {
    return targetFrame >= this.StarFrame && targetFrame <= this.EndFrame;
  }

  public bool IsStartFrame(int targetFrame) => targetFrame == this.StarFrame;

  public void GetFrame(out int startFrame, out int duration)
  {
    startFrame = this.StarFrame;
    duration = this.Duration;
  }

  public bool IsEndFrame(int targetFrame) => targetFrame == this.EndFrame;

  public FrameMotionData GetFrameMotionData(int targetFrame)
  {
    if (this.PerFrameMotionData == null || targetFrame < 0)
      return (FrameMotionData) null;
    FrameMotionData frameMotionData;
    return this.PerFrameMotionData.TryGetValue(targetFrame, out frameMotionData) ? frameMotionData : (FrameMotionData) null;
  }

  public bool CalDynamicWorldPos(
    int excelID,
    int uid,
    int frame,
    Vector3 rootPos,
    ref Dictionary<int, Vector3> frameData)
  {
    TPS.RunTime.DynamicFrameMotionData dynamicFrameMotionData;
    return this.DynamicFrameMotionData != null && this.DynamicFrameMotionData.TryGetValue(frame, out dynamicFrameMotionData) && dynamicFrameMotionData.CalDeltaPos(excelID, uid, rootPos, ref frameData);
  }

  public bool CalStaticWorldPos(
    int frame,
    Vector3 rootPos,
    Matrix4x4 worldMatrix,
    ref Dictionary<int, Vector3> frameData)
  {
    if (this.PerFrameMotionData == null || !this.PerFrameMotionData.ContainsKey(frame))
      return false;
    foreach (KeyValuePair<int, FrameMotionData> keyValuePair in this.PerFrameMotionData)
    {
      Vector3 position = keyValuePair.Value.position;
      Vector3 vector3_1 = (Vector3) (worldMatrix * (Vector4) position);
      Vector3 vector3_2 = rootPos + vector3_1;
      rootPos = vector3_2;
      frameData[keyValuePair.Key] = vector3_2;
    }
    return true;
  }
}
