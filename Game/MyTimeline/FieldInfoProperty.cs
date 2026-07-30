// Decompiled with JetBrains decompiler
// Type: MyTimeline.FieldInfoProperty
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using OccaSoftware.LSPP.Runtime;
using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace MyTimeline;

[Serializable]
public class FieldInfoProperty
{
  public string Type;
  public string BaseType;
  public string Name;
  public int IntValue;
  public bool BoolValue;
  public float FloatValue;
  public Color ColorValue;
  public Vector2 Vector2Value;
  public Vector3 Vector3Value;
  public Vector4 Vector4Value;
  public Texture TextureValue;
  public TextureCurve TextureCurveValue;
  public FalloffBasis FalloffBasis;
  public MotionBlurMode MotionBlurMode;
  public FilmGrainLookup FilmGrainLookup;
  public TonemappingMode TonemappingMode;
  public DepthOfFieldMode DepthOfFieldMode;
  public HalfTone.PostTypes HalfTonePostType;
  public MotionBlurQuality MotionBlurQuality;
  [HideInInspector]
  public int OriginInt;
  [HideInInspector]
  public bool OriginBool;
  [HideInInspector]
  public float OriginFloat;
  [HideInInspector]
  public Color OriginColor;
  [HideInInspector]
  public Vector2 OriginVector2;
  [HideInInspector]
  public Vector3 OriginVector3;
  [HideInInspector]
  public Vector4 OriginVector4;
  [HideInInspector]
  public Texture OriginTexture;
  [HideInInspector]
  public TextureCurve OriginTextureCurve;
  [HideInInspector]
  public FalloffBasis OriginFalloffBasis;
  [HideInInspector]
  public MotionBlurMode OriginMotionBlurMode;
  [HideInInspector]
  public FilmGrainLookup OriginFilmGrainLookup;
  [HideInInspector]
  public TonemappingMode OriginTonemappingMode;
  [HideInInspector]
  public DepthOfFieldMode OriginDepthOfFieldMode;
  [HideInInspector]
  public HalfTone.PostTypes OriginPostTypes;
  [HideInInspector]
  public MotionBlurQuality OriginMotionBlurQuality;
}
