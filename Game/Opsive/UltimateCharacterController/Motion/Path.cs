// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Motion.Path
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Motion;

public class Path : MonoBehaviour
{
  [Tooltip("The points which represent the curve.")]
  [SerializeField]
  protected Vector3[] m_ControlPoints;
  private Path.CubicBezierCurve[] m_Curve;

  public Vector3[] ControlPoints
  {
    get => this.m_ControlPoints;
    set => this.m_ControlPoints = value;
  }

  private void Awake()
  {
    if (this.m_ControlPoints == null || this.m_ControlPoints.Length <= 1)
      return;
    this.m_Curve = new Path.CubicBezierCurve[this.m_ControlPoints.Length / 3];
    for (int index1 = 0; index1 < this.m_Curve.Length; ++index1)
    {
      int index2 = index1 * 3;
      this.m_Curve[index1] = new Path.CubicBezierCurve(this.transform.TransformPoint(this.m_ControlPoints[index2]), this.transform.TransformPoint(this.m_ControlPoints[index2 + 1]), this.transform.TransformPoint(this.m_ControlPoints[index2 + 2]), this.transform.TransformPoint(this.m_ControlPoints[index2 + 3]));
    }
  }

  public Vector3 GetTangent(Vector3 position, ref int index)
  {
    float time = this.m_Curve[index].GetTime(position);
    if ((double) time == 1.0 && index < this.m_Curve.Length - 1)
    {
      Vector3 vector3 = this.m_Curve[index].GetClosestPoint(position) - position;
      float sqrMagnitude = vector3.sqrMagnitude;
      vector3 = this.m_Curve[index + 1].GetClosestPoint(position) - position;
      if ((double) vector3.sqrMagnitude < (double) sqrMagnitude)
      {
        ++index;
        time = this.m_Curve[index].GetTime(position);
      }
    }
    else if ((double) time == 0.0 && index > 0)
    {
      Vector3 vector3 = this.m_Curve[index].GetClosestPoint(position) - position;
      float sqrMagnitude = vector3.sqrMagnitude;
      vector3 = this.m_Curve[index - 1].GetClosestPoint(position) - position;
      if ((double) vector3.sqrMagnitude < (double) sqrMagnitude)
      {
        --index;
        time = this.m_Curve[index].GetTime(position);
      }
    }
    return this.m_Curve[index].GetTangent(time);
  }

  public Vector3 GetClosestPoint(Vector3 position, ref int index)
  {
    float time = this.m_Curve[index].GetTime(position);
    if ((double) time == 1.0 && index < this.m_Curve.Length - 1)
    {
      Vector3 vector3 = this.m_Curve[index].GetClosestPoint(position) - position;
      float sqrMagnitude = vector3.sqrMagnitude;
      vector3 = this.m_Curve[index + 1].GetClosestPoint(position) - position;
      if ((double) vector3.sqrMagnitude < (double) sqrMagnitude)
        ++index;
    }
    else if ((double) time == 0.0 && index > 0)
    {
      Vector3 vector3 = this.m_Curve[index].GetClosestPoint(position) - position;
      float sqrMagnitude = vector3.sqrMagnitude;
      vector3 = this.m_Curve[index - 1].GetClosestPoint(position) - position;
      if ((double) vector3.sqrMagnitude < (double) sqrMagnitude)
        --index;
    }
    return this.m_Curve[index].GetClosestPoint(position);
  }

  public class CubicBezierCurve
  {
    private const int c_StepCount = 300;
    private Vector3 m_P0;
    private Vector3 m_P1;
    private Vector3 m_P2;
    private Vector3 m_P3;

    public CubicBezierCurve(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
      this.m_P0 = p0;
      this.m_P1 = p1;
      this.m_P2 = p2;
      this.m_P3 = p3;
    }

    public Vector3 GetPoint(float time)
    {
      return (((-this.m_P0 + 3f * (this.m_P1 - this.m_P2) + this.m_P3) * time + (3f * (this.m_P0 + this.m_P2) - 6f * this.m_P1)) * time + 3f * (this.m_P1 - this.m_P0)) * time + this.m_P0;
    }

    public Vector3 GetTangent(float time)
    {
      return ((float) (3.0 * (1.0 - (double) time) * (1.0 - (double) time)) * (this.m_P1 - this.m_P0) + (float) (6.0 * (1.0 - (double) time)) * time * (this.m_P2 - this.m_P1) + 3f * time * time * (this.m_P3 - this.m_P2)).normalized;
    }

    public float GetTime(Vector3 position) => this.GetTime(position, 0.0f, 1f);

    public float GetTime(Vector3 position, float minTime, float maxTime)
    {
      float time1 = 0.0f;
      float num1 = float.MaxValue;
      float num2 = (float) (((double) maxTime - (double) minTime) / 300.0);
      int num3 = 301;
      for (int index = 0; index < num3; ++index)
      {
        float time2 = minTime + num2 * (float) index;
        float sqrMagnitude = (this.GetPoint(time2) - position).sqrMagnitude;
        if ((double) sqrMagnitude < (double) num1)
        {
          num1 = sqrMagnitude;
          time1 = time2;
        }
      }
      return time1;
    }

    public Vector3 GetClosestPoint(Vector3 position) => this.GetPoint(this.GetTime(position));
  }
}
