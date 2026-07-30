// Decompiled with JetBrains decompiler
// Type: AimAreaBoxType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class AimAreaBoxType : IAimAreaType
{
  public Vector3 Extents;

  public int CameraCast(float distance, LayerMask layer, RaycastHit[] hitInfo)
  {
    return Utility.CameraBoxCastNonAlloc(distance, this.Extents / 2f / 80f * 2.5f, layer, hitInfo);
  }
}
