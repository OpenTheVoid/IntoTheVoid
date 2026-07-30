// Decompiled with JetBrains decompiler
// Type: CODEROR.ThirdPartyPlugins.Opsive.UltimateCharacterController.Scripts.ThirdPersonController.Camera.CameraPredictMoverUtils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace CODEROR.ThirdPartyPlugins.Opsive.UltimateCharacterController.Scripts.ThirdPersonController.Camera;

public static class CameraPredictMoverUtils
{
  private static bool debugMode = false;
  public static readonly int CollisionLayer = 1 << LayerMask.NameToLayer("Wall") | 1 << LayerMask.NameToLayer("MovingPlatform") | 1 << LayerMask.NameToLayer("Interaction") | 1 << LayerMask.NameToLayer("NeutralHostility");

  public static void Log(string info)
  {
    if (!CameraPredictMoverUtils.debugMode)
      return;
    Debug.Log((object) info);
  }

  public static void TryDrawRay(Vector3 start, Vector3 dir, Color color)
  {
    if (!CameraPredictMoverUtils.debugMode)
      return;
    Debug.DrawRay(start, dir, color);
  }
}
