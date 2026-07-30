// Decompiled with JetBrains decompiler
// Type: CODEROR.ThirdPartyPlugins.Opsive.UltimateCharacterController.Scripts.ThirdPersonController.Camera.CameraPosPredict
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace CODEROR.ThirdPartyPlugins.Opsive.UltimateCharacterController.Scripts.ThirdPersonController.Camera;

public class CameraPosPredict
{
  public Vector3 HeroLastPosition;
  public Vector3 HeroCurPosition;
  public Vector3 CameraLastPosition;
  public Vector3 CameraCurPosition;
  public Vector3 HeadLastPosition;
  public Vector3 HeadCurPosition;

  public void RecordPos(Vector3 hpos, Vector3 cpos, Vector3 headPos)
  {
    this.HeroLastPosition = this.HeroCurPosition;
    this.HeroCurPosition = hpos;
    this.CameraLastPosition = this.CameraCurPosition;
    this.CameraCurPosition = cpos;
    this.HeadLastPosition = this.HeadCurPosition;
    this.HeadCurPosition = headPos;
  }

  public (Vector3, Vector3, Vector3) CalPredictPos(int i)
  {
    Vector3 vector3_1 = this.HeroCurPosition + (this.HeroCurPosition - this.HeroLastPosition) * (float) i;
    Vector3 vector3_2 = this.HeadCurPosition - this.HeroCurPosition;
    Vector3 vector3_3 = vector3_1 + vector3_2;
    Vector3 lhs = this.CameraLastPosition - this.HeroLastPosition;
    Vector3 rhs = this.CameraCurPosition - this.HeroCurPosition;
    return (Quaternion.AngleAxis(math.acos(Vector3.Dot(lhs, rhs) / (lhs.magnitude * rhs.magnitude)) * 57.29578f * (float) i, Vector3.Cross(lhs, rhs)) * rhs + vector3_1, vector3_1, vector3_3);
  }
}
