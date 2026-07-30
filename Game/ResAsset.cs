// Decompiled with JetBrains decompiler
// Type: ResAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
public class ResAsset : SerializedScriptableObject
{
  public int id;
  public bool bTrail;
  public bool LockPosX;
  public bool LockPosY;
  public bool LockPosZ;
  public Vector3 posOffset;
  public float PositionSmoothing = -1f;
  public float RotationSmoothing = -1f;
  public bool LockRotX;
  public bool LockRotY;
  public bool LockRotZ;
  public RotationType rotaitionType;
  public Vector3 rotationOffset;
  public ScaleType scaleType;
  public Vector3 scale;
  public bool isScreenEffect;
  public bool delayCreate;
  public int delayCreateTimer;
  public bool delayDestory;
  public int delayDestoryTimer;
  public bool disableEmission;
  public bool disableTrail;
  public ResAsset.AnimationEnum AnimationType;
  public EffectAnimation startAnimatin;
  public EffectAnimation endAnimatin;
  public ChildEffect onDestoryCreatPendant;
  public bool PlayStepAni;
  public Dictionary<float, string> AnimationStepData;

  public ResourceType type { get; set; }

  public string path { get; set; }

  public enum AnimationEnum
  {
    Normal,
    UIFadeOut,
    ParticleFadeOut,
    ScaleAni,
  }
}
