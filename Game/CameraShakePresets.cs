// Decompiled with JetBrains decompiler
// Type: CameraShakePresets
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
public static class CameraShakePresets
{
  public static CameraShakeInstance Bump
  {
    get
    {
      CameraShakeInstance bump = ReferencePool.Acquire<CameraShakeInstance>();
      bump.Init(2.5f, 4f, 0.1f, 0.75f);
      bump.PositionInfluence = Vector3.one * 0.15f;
      bump.RotationInfluence = Vector3.one;
      return bump;
    }
  }

  public static CameraShakeInstance Explosion
  {
    get
    {
      CameraShakeInstance explosion = ReferencePool.Acquire<CameraShakeInstance>();
      explosion.Init(5f, 10f, 0.0f, 1.5f);
      explosion.PositionInfluence = Vector3.one * 0.25f;
      explosion.RotationInfluence = new Vector3(4f, 1f, 1f);
      return explosion;
    }
  }

  public static CameraShakeInstance Earthquake
  {
    get
    {
      CameraShakeInstance earthquake = ReferencePool.Acquire<CameraShakeInstance>();
      earthquake.Init(0.6f, 3.5f, 2f, 10f);
      earthquake.PositionInfluence = Vector3.one * 0.25f;
      earthquake.RotationInfluence = new Vector3(1f, 1f, 4f);
      return earthquake;
    }
  }

  public static CameraShakeInstance BadTrip
  {
    get
    {
      CameraShakeInstance badTrip = ReferencePool.Acquire<CameraShakeInstance>();
      badTrip.Init(10f, 0.15f, 5f, 10f);
      badTrip.PositionInfluence = new Vector3(0.0f, 0.0f, 0.15f);
      badTrip.RotationInfluence = new Vector3(2f, 1f, 4f);
      return badTrip;
    }
  }

  public static CameraShakeInstance HandheldCamera
  {
    get
    {
      CameraShakeInstance handheldCamera = ReferencePool.Acquire<CameraShakeInstance>();
      handheldCamera.Init(1f, 0.25f, 5f, 10f);
      handheldCamera.PositionInfluence = Vector3.zero;
      handheldCamera.RotationInfluence = new Vector3(1f, 0.5f, 0.5f);
      return handheldCamera;
    }
  }

  public static CameraShakeInstance Vibration
  {
    get
    {
      CameraShakeInstance vibration = ReferencePool.Acquire<CameraShakeInstance>();
      vibration.Init(0.4f, 20f, 2f, 2f);
      vibration.PositionInfluence = new Vector3(0.0f, 0.15f, 0.0f);
      vibration.RotationInfluence = new Vector3(1.25f, 0.0f, 4f);
      return vibration;
    }
  }

  public static CameraShakeInstance RoughDriving
  {
    get
    {
      CameraShakeInstance roughDriving = ReferencePool.Acquire<CameraShakeInstance>();
      roughDriving.Init(1f, 2f, 1f, 1f);
      roughDriving.PositionInfluence = Vector3.zero;
      roughDriving.RotationInfluence = Vector3.one;
      return roughDriving;
    }
  }
}
