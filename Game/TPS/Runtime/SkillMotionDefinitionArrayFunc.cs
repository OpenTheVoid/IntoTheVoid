// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillMotionDefinitionArrayFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class SkillMotionDefinitionArrayFunc
{
  public static SkillMotionDefinition SelectSkillMotionDefinition(
    this SkillMotionDefinition[] SkillMotionDef,
    int frame)
  {
    if (SkillMotionDef != null)
    {
      for (int index = SkillMotionDef.Length - 1; index >= 0; --index)
      {
        SkillMotionDefinition motionDefinition = SkillMotionDef[index];
        if (motionDefinition != null && frame >= motionDefinition.StarFrame && frame <= motionDefinition.EndFrame)
          return motionDefinition;
      }
    }
    return (SkillMotionDefinition) null;
  }

  public static bool GetUseAstar(this SkillMotionDefinition[] SkillMotionDef, int frame)
  {
    SkillMotionDefinition motionDefinition = SkillMotionDef.SelectSkillMotionDefinition(frame);
    return motionDefinition != null && motionDefinition.UseAstarPath;
  }

  public static bool CalDynamicWorldPos(
    this SkillMotionDefinition[] SkillMotionDef,
    int excelID,
    int uid,
    int frame,
    Vector3 rootPos,
    ref Dictionary<int, Vector3> frameData)
  {
    SkillMotionDefinition motionDefinition = SkillMotionDef.SelectSkillMotionDefinition(frame);
    return motionDefinition != null && motionDefinition.CalDynamicWorldPos(excelID, uid, frame, rootPos, ref frameData);
  }

  public static bool CalStaticWorldPos(
    this SkillMotionDefinition[] SkillMotionDef,
    int frame,
    Vector3 rootPos,
    Matrix4x4 worldMatrix,
    ref Dictionary<int, Vector3> frameData)
  {
    SkillMotionDefinition motionDefinition = SkillMotionDef.SelectSkillMotionDefinition(frame);
    return motionDefinition != null && motionDefinition.CalStaticWorldPos(frame, rootPos, worldMatrix, ref frameData);
  }

  public static bool RootMotionCanStart(
    this SkillMotionDefinition[] SkillMotionDef,
    int targetFrame)
  {
    SkillMotionDefinition motionDefinition = SkillMotionDef.SelectSkillMotionDefinition(targetFrame);
    return motionDefinition != null && motionDefinition.RootMotionCanStart(targetFrame);
  }

  public static bool IsStartFrame(this SkillMotionDefinition[] SkillMotionDef, int targetFrame)
  {
    SkillMotionDefinition motionDefinition = SkillMotionDef.SelectSkillMotionDefinition(targetFrame);
    return motionDefinition != null && motionDefinition.IsStartFrame(targetFrame);
  }

  public static void GetFrame(
    this SkillMotionDefinition[] SkillMotionDef,
    int targetFrame,
    out int startFrame,
    out int duration)
  {
    SkillMotionDefinition motionDefinition = SkillMotionDef.SelectSkillMotionDefinition(targetFrame);
    if (motionDefinition == null)
    {
      startFrame = 0;
      duration = 0;
    }
    else
      motionDefinition.GetFrame(out startFrame, out duration);
  }

  public static bool IsEndFrame(this SkillMotionDefinition[] SkillMotionDef, int targetFrame)
  {
    SkillMotionDefinition motionDefinition = SkillMotionDef.SelectSkillMotionDefinition(targetFrame);
    return motionDefinition != null && motionDefinition.IsEndFrame(targetFrame);
  }
}
