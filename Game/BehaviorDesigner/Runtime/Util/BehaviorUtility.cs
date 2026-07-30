// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Util.BehaviorUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Pathfinding;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Util;

public static class BehaviorUtility
{
  public static bool LineCastObstacle(
    Vector3 sourceWorldPos,
    Vector3 targetWorldPos,
    int checkLayerMask)
  {
    RaycastHit hitInfo;
    return Physics.Linecast(sourceWorldPos, targetWorldPos, out hitInfo, checkLayerMask, QueryTriggerInteraction.Ignore) && !(hitInfo.transform.position == targetWorldPos) && (double) hitInfo.distance < (double) (targetWorldPos - sourceWorldPos).magnitude;
  }

  public static void SetAstarAIRotation(
    IAstarAI agent,
    bool enableRotation,
    bool slowWhenNotFacing,
    float rotationSpeed,
    float slowDownTime = 0.0f)
  {
    RichAI richAi = agent as RichAI;
    richAi.enableRotation = enableRotation;
    richAi.slowWhenNotFacingTarget = slowWhenNotFacing;
    richAi.rotationSpeed = rotationSpeed;
    richAi.slowdownTime = slowDownTime;
  }

  public static void CancelAstarAIRotation(IAstarAI agent, bool flag)
  {
    RichAI richAi = agent as RichAI;
    richAi.enableRotation = !flag;
    richAi.slowWhenNotFacingTarget = !flag;
  }
}
