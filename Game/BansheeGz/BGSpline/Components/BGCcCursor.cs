// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Components.BGCcCursor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Components;

[UnityEngine.HelpURL("http://www.bansheegz.com/BGCurve/Cc/BGCcCursor")]
[BGCc.CcDescriptor(Description = "Identify location on the curve by distance.", Name = "Cursor", Icon = "BGCcCursor123")]
[AddComponentMenu("BansheeGz/BGCurve/Components/BGCcCursor")]
public class BGCcCursor : BGCcWithMath
{
  [SerializeField]
  [Tooltip("Distance from start of the curve.")]
  protected float distance;
  [Range(0.5f, 1.5f)]
  [SerializeField]
  private float handlesScale = 1f;
  [SerializeField]
  private Color handlesColor = Color.white;

  public float Distance
  {
    get => this.distance;
    set
    {
      this.distance = this.Math.ClampDistance(value);
      this.FireChangedParams();
    }
  }

  public float DistanceRatio
  {
    get
    {
      float distance = this.Math.GetDistance(-1);
      return (double) distance != 0.0 ? Mathf.Clamp01(this.distance / distance) : 0.0f;
    }
    set
    {
      this.distance = this.Math.GetDistance(-1) * Mathf.Clamp01(value);
      this.FireChangedParams();
    }
  }

  public override bool SupportHandles => true;

  public override bool SupportHandlesSettings => true;

  public float HandlesScale
  {
    get => this.handlesScale;
    set => this.handlesScale = value;
  }

  public Color HandlesColor
  {
    get => this.handlesColor;
    set => this.handlesColor = value;
  }

  public Vector3 CalculateTangent()
  {
    return this.Math.CalcByDistance(BGCurveBaseMath.Field.Tangent, this.distance, false);
  }

  public Vector3 CalculatePosition()
  {
    return this.Math.CalcByDistance(BGCurveBaseMath.Field.Position, this.distance, false);
  }

  public int CalculateSectionIndex() => this.Math.CalcSectionIndexByDistance(this.distance);

  public TR Lerp<T, TR>(string fieldName, Func<T, T, float, TR> lerpFunction)
  {
    if (this.Curve.PointsCount == 0)
      return lerpFunction(default (T), default (T), 0.0f);
    T fromValue;
    T toValue;
    float adjacentFieldValues = this.GetAdjacentFieldValues<T>(fieldName, out fromValue, out toValue);
    return lerpFunction(fromValue, toValue, adjacentFieldValues);
  }

  public Quaternion LerpQuaternion(
    string fieldName,
    Func<Quaternion, Quaternion, float, Quaternion> customLerp = null)
  {
    if (this.Curve.PointsCount == 0)
      return Quaternion.identity;
    Quaternion fromValue;
    Quaternion toValue;
    float adjacentFieldValues = this.GetAdjacentFieldValues(fieldName, out fromValue, out toValue);
    if ((double) fromValue.x == 0.0 && (double) fromValue.y == 0.0 && (double) fromValue.z == 0.0 && (double) fromValue.w == 0.0)
      fromValue = Quaternion.identity;
    if ((double) toValue.x == 0.0 && (double) toValue.y == 0.0 && (double) toValue.z == 0.0 && (double) toValue.w == 0.0)
      toValue = Quaternion.identity;
    Quaternion quaternion = customLerp == null ? Quaternion.Lerp(fromValue, toValue, adjacentFieldValues) : customLerp(fromValue, toValue, adjacentFieldValues);
    return !float.IsNaN(quaternion.x) && !float.IsNaN(quaternion.y) && !float.IsNaN(quaternion.z) && !float.IsNaN(quaternion.w) ? quaternion : Quaternion.identity;
  }

  public Vector3 LerpVector(string fieldName, Func<Vector3, Vector3, float, Vector3> customLerp = null)
  {
    if (this.Curve.PointsCount == 0)
      return Vector3.zero;
    Vector3 fromValue;
    Vector3 toValue;
    float adjacentFieldValues = this.GetAdjacentFieldValues(fieldName, out fromValue, out toValue);
    return customLerp != null ? customLerp(fromValue, toValue, adjacentFieldValues) : Vector3.Lerp(fromValue, toValue, adjacentFieldValues);
  }

  public float LerpFloat(string fieldName, Func<float, float, float, float> customLerp = null)
  {
    if (this.Curve.PointsCount == 0)
      return 0.0f;
    float fromValue;
    float toValue;
    float adjacentFieldValues = this.GetAdjacentFieldValues(fieldName, out fromValue, out toValue);
    return customLerp != null ? customLerp(fromValue, toValue, adjacentFieldValues) : Mathf.Lerp(fromValue, toValue, adjacentFieldValues);
  }

  public Color LerpColor(string fieldName, Func<Color, Color, float, Color> customLerp = null)
  {
    if (this.Curve.PointsCount == 0)
      return Color.clear;
    Color fromValue;
    Color toValue;
    float adjacentFieldValues = this.GetAdjacentFieldValues(fieldName, out fromValue, out toValue);
    return customLerp != null ? customLerp(fromValue, toValue, adjacentFieldValues) : Color.Lerp(fromValue, toValue, adjacentFieldValues);
  }

  public float GetAdjacentFieldValues<T>(string fieldName, out T fromValue, out T toValue)
  {
    int indexFrom;
    int indexTo;
    double tforLerp = (double) this.GetTForLerp(out indexFrom, out indexTo);
    fromValue = this.Curve[indexFrom].GetField<T>(fieldName);
    toValue = this.Curve[indexTo].GetField<T>(fieldName);
    return (float) tforLerp;
  }

  public float GetAdjacentFieldValues(string fieldName, out float fromValue, out float toValue)
  {
    int indexFrom;
    int indexTo;
    double tforLerp = (double) this.GetTForLerp(out indexFrom, out indexTo);
    fromValue = this.Curve[indexFrom].GetFloat(fieldName);
    toValue = this.Curve[indexTo].GetFloat(fieldName);
    return (float) tforLerp;
  }

  public float GetAdjacentFieldValues(string fieldName, out int fromValue, out int toValue)
  {
    int indexFrom;
    int indexTo;
    double tforLerp = (double) this.GetTForLerp(out indexFrom, out indexTo);
    fromValue = this.Curve[indexFrom].GetInt(fieldName);
    toValue = this.Curve[indexTo].GetInt(fieldName);
    return (float) tforLerp;
  }

  public float GetAdjacentFieldValues(string fieldName, out bool fromValue, out bool toValue)
  {
    int indexFrom;
    int indexTo;
    double tforLerp = (double) this.GetTForLerp(out indexFrom, out indexTo);
    fromValue = this.Curve[indexFrom].GetBool(fieldName);
    toValue = this.Curve[indexTo].GetBool(fieldName);
    return (float) tforLerp;
  }

  public float GetAdjacentFieldValues(string fieldName, out Bounds fromValue, out Bounds toValue)
  {
    int indexFrom;
    int indexTo;
    double tforLerp = (double) this.GetTForLerp(out indexFrom, out indexTo);
    fromValue = this.Curve[indexFrom].GetBounds(fieldName);
    toValue = this.Curve[indexTo].GetBounds(fieldName);
    return (float) tforLerp;
  }

  public float GetAdjacentFieldValues(string fieldName, out Color fromValue, out Color toValue)
  {
    int indexFrom;
    int indexTo;
    double tforLerp = (double) this.GetTForLerp(out indexFrom, out indexTo);
    fromValue = this.Curve[indexFrom].GetColor(fieldName);
    toValue = this.Curve[indexTo].GetColor(fieldName);
    return (float) tforLerp;
  }

  public float GetAdjacentFieldValues(
    string fieldName,
    out Quaternion fromValue,
    out Quaternion toValue)
  {
    int indexFrom;
    int indexTo;
    double tforLerp = (double) this.GetTForLerp(out indexFrom, out indexTo);
    fromValue = this.Curve[indexFrom].GetQuaternion(fieldName);
    toValue = this.Curve[indexTo].GetQuaternion(fieldName);
    return (float) tforLerp;
  }

  public float GetAdjacentFieldValues(string fieldName, out Vector3 fromValue, out Vector3 toValue)
  {
    int indexFrom;
    int indexTo;
    double tforLerp = (double) this.GetTForLerp(out indexFrom, out indexTo);
    fromValue = this.Curve[indexFrom].GetVector3(fieldName);
    toValue = this.Curve[indexTo].GetVector3(fieldName);
    return (float) tforLerp;
  }

  public float GetTForLerp(out int indexFrom, out int indexTo)
  {
    this.GetAdjacentPointIndexes(out indexFrom, out indexTo);
    BGCurveBaseMath.SectionInfo sectionInfo = this.Math[indexFrom];
    return (this.distance - sectionInfo.DistanceFromStartToOrigin) / sectionInfo.Distance;
  }

  public void GetAdjacentPointIndexes(out int indexFrom, out int indexTo)
  {
    indexFrom = this.CalculateSectionIndex();
    indexTo = indexFrom == this.Curve.PointsCount - 1 ? 0 : indexFrom + 1;
  }

  public override void Start() => this.Distance = this.distance;
}
