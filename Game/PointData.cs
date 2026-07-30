// Decompiled with JetBrains decompiler
// Type: PointData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
[Serializable]
public struct PointData
{
  public short PosXCompressed;
  public short PosYCompressed;
  public short PosZCompressed;
  public short TanXCompressed;
  public short TanYCompressed;
  public short TanZCompressed;
  public float DistanceFromStart;
  [NonSerialized]
  private static float _positionScale = 1000f;
  [NonSerialized]
  private static float _tangentScale = 1000f;

  public static void SetCompressionPrecision(int precision)
  {
    precision = Mathf.Clamp(precision, 1, 4);
    PointData._positionScale = Mathf.Pow(10f, (float) precision);
  }

  public Vector3 PositionLocal
  {
    get
    {
      return new Vector3((float) this.PosXCompressed / PointData._positionScale, (float) this.PosYCompressed / PointData._positionScale, (float) this.PosZCompressed / PointData._positionScale);
    }
    set
    {
      this.PosXCompressed = (short) Mathf.Clamp(value.x * PointData._positionScale, (float) short.MinValue, (float) short.MaxValue);
      this.PosYCompressed = (short) Mathf.Clamp(value.y * PointData._positionScale, (float) short.MinValue, (float) short.MaxValue);
      this.PosZCompressed = (short) Mathf.Clamp(value.z * PointData._positionScale, (float) short.MinValue, (float) short.MaxValue);
    }
  }

  public Vector3 Tangent
  {
    get
    {
      return new Vector3((float) this.TanXCompressed / PointData._tangentScale, (float) this.TanYCompressed / PointData._tangentScale, (float) this.TanZCompressed / PointData._tangentScale);
    }
    set
    {
      this.TanXCompressed = (short) Mathf.Clamp(value.x * PointData._tangentScale, (float) short.MinValue, (float) short.MaxValue);
      this.TanYCompressed = (short) Mathf.Clamp(value.y * PointData._tangentScale, (float) short.MinValue, (float) short.MaxValue);
      this.TanZCompressed = (short) Mathf.Clamp(value.z * PointData._tangentScale, (float) short.MinValue, (float) short.MaxValue);
    }
  }

  private bool CheckForOverflowRisk(Vector3 vector3, float positionScale)
  {
    if ((double) vector3.x * (double) positionScale <= (double) short.MaxValue && (double) vector3.x * (double) positionScale >= (double) short.MinValue && (double) vector3.y * (double) positionScale <= (double) short.MaxValue && (double) vector3.y * (double) positionScale >= (double) short.MinValue && (double) vector3.z * (double) positionScale <= (double) short.MaxValue && (double) vector3.z * (double) positionScale >= (double) short.MinValue)
      return false;
    Debug.LogWarning((object) $"位置数据溢出风险: ({vector3.x}, {vector3.y}, {vector3.z}) * {positionScale}");
    return true;
  }

  public PointData(Vector3 posLocal, Vector3 tangent, float distanceFromStart, Vector3 scale)
  {
    this.PosXCompressed = (short) Mathf.Clamp(posLocal.x * PointData._positionScale, (float) short.MinValue, (float) short.MaxValue);
    this.PosYCompressed = (short) Mathf.Clamp(posLocal.y * PointData._positionScale, (float) short.MinValue, (float) short.MaxValue);
    this.PosZCompressed = (short) Mathf.Clamp(posLocal.z * PointData._positionScale, (float) short.MinValue, (float) short.MaxValue);
    this.TanXCompressed = (short) Mathf.Clamp(tangent.x * PointData._tangentScale, (float) short.MinValue, (float) short.MaxValue);
    this.TanYCompressed = (short) Mathf.Clamp(tangent.y * PointData._tangentScale, (float) short.MinValue, (float) short.MaxValue);
    this.TanZCompressed = (short) Mathf.Clamp(tangent.z * PointData._tangentScale, (float) short.MinValue, (float) short.MaxValue);
    this.DistanceFromStart = distanceFromStart;
    if (this.CheckForOverflowRisk(posLocal, 1000f))
      Debug.LogError((object) "曲线 的数据在压缩时可能发生溢出，建议调整压缩精度或检查数据范围。");
    if (!this.CheckForOverflowRisk(tangent, 1000f))
      return;
    Debug.LogWarning((object) "曲线的数据在压缩时可能发生溢出，建议调整压缩精度或检查数据范围。");
  }

  public void UpdateValue(Vector3 positionLocal, Vector3 tangent, float distanceFromStart)
  {
    this.PositionLocal = positionLocal;
    this.Tangent = tangent;
    this.DistanceFromStart = distanceFromStart;
  }

  public PointData NewValue(Vector3 positionLocal, Vector3 tangent, float distanceFromStart)
  {
    return new PointData()
    {
      PositionLocal = positionLocal,
      Tangent = tangent,
      DistanceFromStart = distanceFromStart
    };
  }
}
