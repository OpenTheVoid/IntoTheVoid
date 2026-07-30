// Decompiled with JetBrains decompiler
// Type: AimAreaCircleType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class AimAreaCircleType : IAimAreaType
{
  public float radius;

  public int CameraCast(float distance, LayerMask layer, RaycastHit[] hitInfo)
  {
    return Utility.CameraSphereCastNonAlloc(distance, (float) ((double) this.radius / 80.0 * 2.5), layer, hitInfo);
  }
}
