// Decompiled with JetBrains decompiler
// Type: FocusCameraWeaponData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class FocusCameraWeaponData
{
  public float OpticalMagnification;
  public int FireIndex;
  public CameraInfo FireInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 70f
  };
  public int FireJumpIndex;
  public CameraInfo FireJumpInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 70f
  };
  public int FireFallIndex;
  public CameraInfo FireFallInfo = new CameraInfo()
  {
    forwardAxis = new Vector3(0.0f, 0.0f, 1f),
    lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
    anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
    fov = 70f
  };
}
