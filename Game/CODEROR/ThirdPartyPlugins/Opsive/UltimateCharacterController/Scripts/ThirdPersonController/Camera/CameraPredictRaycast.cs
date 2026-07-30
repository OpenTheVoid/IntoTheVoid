// Decompiled with JetBrains decompiler
// Type: CODEROR.ThirdPartyPlugins.Opsive.UltimateCharacterController.Scripts.ThirdPersonController.Camera.CameraPredictRaycast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
namespace CODEROR.ThirdPartyPlugins.Opsive.UltimateCharacterController.Scripts.ThirdPersonController.Camera;

public class CameraPredictRaycast
{
  private static List<(bool, CameraPredictRaycast.HitResult)> arr = new List<(bool, CameraPredictRaycast.HitResult)>();

  private static void CheckAndCast(
    int layer,
    Vector3 from,
    Vector3 to1,
    Vector3 to,
    Vector3 movedir,
    bool shouldCheck,
    bool isUp = false)
  {
    if (shouldCheck && (double) Vector3.Dot(to1 + from - to, movedir) <= 0.0)
      return;
    if (isUp)
      CameraPredictRaycast.arr.Add(CameraPredictRaycast.Cast(layer, from, from + to1, isUp));
    else
      CameraPredictRaycast.arr.Add(CameraPredictRaycast.Cast(layer, from, from + to1 * 1.1f, isUp));
  }

  public static (bool, CameraPredictRaycast.HitResult, bool) Cast4(
    UnityEngine.Camera cam,
    int layer,
    Vector3 from,
    Vector3 to,
    Vector3 movedir,
    bool shouldCheckMoveDir,
    int deg = 15)
  {
    CameraPredictRaycast.HitResult hitResult1 = new CameraPredictRaycast.HitResult();
    Vector3 vector3 = to - from;
    bool flag1 = false;
    Vector3 right = cam.transform.right;
    Vector3 to1_1 = Quaternion.AngleAxis((float) deg, Vector3.Cross(vector3, right)) * vector3;
    Vector3 to1_2 = Quaternion.AngleAxis((float) -deg, Vector3.Cross(vector3, right)) * vector3;
    Vector3 up = cam.transform.up;
    Vector3 to1_3 = Quaternion.AngleAxis((float) deg, Vector3.Cross(vector3, up)) * vector3;
    Vector3 to1_4 = Quaternion.AngleAxis((float) -deg, Vector3.Cross(vector3, up)) * vector3;
    Vector3 to1_5 = Quaternion.AngleAxis(45f, vector3) * to1_1;
    Vector3 to1_6 = Quaternion.AngleAxis(45f, vector3) * to1_2;
    Vector3 to1_7 = Quaternion.AngleAxis(45f, vector3) * to1_3;
    Vector3 to1_8 = Quaternion.AngleAxis(45f, vector3) * to1_4;
    CameraPredictRaycast.arr.Clear();
    CameraPredictRaycast.arr.Add(CameraPredictRaycast.Cast(layer, from, to));
    CameraPredictRaycast.CheckAndCast(layer, from, to1_1, to, movedir, shouldCheckMoveDir);
    CameraPredictRaycast.CheckAndCast(layer, from, to1_2, to, movedir, shouldCheckMoveDir);
    CameraPredictRaycast.CheckAndCast(layer, from, to1_3, to, movedir, shouldCheckMoveDir, true);
    CameraPredictRaycast.CheckAndCast(layer, from, to1_4, to, movedir, shouldCheckMoveDir);
    CameraPredictRaycast.CheckAndCast(layer, from, to1_5, to, movedir, shouldCheckMoveDir);
    CameraPredictRaycast.CheckAndCast(layer, from, to1_6, to, movedir, shouldCheckMoveDir);
    CameraPredictRaycast.CheckAndCast(layer, from, to1_7, to, movedir, shouldCheckMoveDir);
    CameraPredictRaycast.CheckAndCast(layer, from, to1_8, to, movedir, shouldCheckMoveDir);
    float num1 = 999999f;
    bool flag2 = false;
    foreach ((bool flag3, CameraPredictRaycast.HitResult hitResult2) in CameraPredictRaycast.arr)
    {
      if (flag3)
      {
        flag1 = true;
        float num2 = Vector3.Dot(movedir, hitResult2.HitPoint - to);
        if ((double) num2 >= 0.0 && (double) num2 < (double) num1)
        {
          flag2 = true;
          num1 = num2;
          hitResult1 = hitResult2;
        }
        if (hitResult2.IsUpRay)
          return (true, hitResult2, true);
      }
    }
    return (flag2, hitResult1, flag1);
  }

  private static (bool, CameraPredictRaycast.HitResult) Cast(
    int layer,
    Vector3 from,
    Vector3 to,
    bool isUpRay = false)
  {
    Vector3 normalized = (to - from).normalized;
    CameraPredictMoverUtils.TryDrawRay(from, normalized * (to - from).magnitude, Color.red);
    RaycastHit hitInfo;
    if (!Physics.Raycast(from, normalized, out hitInfo, (to - from).magnitude, CameraPredictMoverUtils.CollisionLayer))
      return (false, new CameraPredictRaycast.HitResult());
    return (true, new CameraPredictRaycast.HitResult()
    {
      HitPoint = hitInfo.point,
      ToPoint = to,
      HitNormal = hitInfo.normal,
      IsUpRay = isUpRay
    });
  }

  private static List<Vector3> GetCornerPosition(UnityEngine.Camera cam)
  {
    List<Vector3> cornerPosition = new List<Vector3>();
    Matrix4x4 projectionMatrix = cam.projectionMatrix;
    Matrix4x4 worldToCameraMatrix = cam.worldToCameraMatrix;
    for (int x = -1; x <= 1; x += 2)
    {
      for (int y = -1; y <= 1; y += 2)
      {
        Vector3 vector3_1 = new Vector3((float) x, (float) y, 1f);
        Vector4 vector4 = projectionMatrix.inverse * (Vector4) vector3_1;
        Vector4 point = vector4 / vector4.w;
        Vector3 vector3_2 = worldToCameraMatrix.inverse.MultiplyPoint((Vector3) point);
        cornerPosition.Add(vector3_2);
      }
    }
    return cornerPosition;
  }

  public struct HitResult
  {
    public Vector3 HitPoint;
    public Vector3 ToPoint;
    public Vector3 HitNormal;
    [FormerlySerializedAs("isUpRay")]
    public bool IsUpRay;
  }
}
