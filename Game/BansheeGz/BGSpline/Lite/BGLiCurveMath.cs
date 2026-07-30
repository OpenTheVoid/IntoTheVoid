// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Lite.BGLiCurveMath
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace BansheeGz.BGSpline.Lite;

[Serializable]
public class BGLiCurveMath : BGLiCurveEvent
{
  private const int PartsMax = 100;
  private static readonly Vector3[] EmptyVertices = new Vector3[0];
  private BGLiCurve curve;
  private BGLiCurveBaseMath.Fields fields = BGLiCurveBaseMath.Fields.Position;
  private BGLiCurveMath.MathTypeEnum mathType;
  private int sectionParts = 30;
  private bool optimizeStraightLines;
  private float tolerance = 0.2f;
  private bool usePositionToCalculateTangents;
  private BGLiCurveMath.UpdateModeEnum updateMode;
  private Transform behaviourTransform;
  private Renderer rendererForUpdateCheck;
  private BGLiCurveMath.MathChangedEvent mathChangedEvent = new BGLiCurveMath.MathChangedEvent();
  private BGLiCurveBaseMath math;
  private BGLiCurveMath.VisibilityCheck visibilityCheck;
  private MeshFilter meshFilter;
  private readonly Vector3[] vertices = new Vector3[2];

  public BGLiCurveMath(BGLiCurve curve) => this.curve = curve;

  public event EventHandler ChangedMath;

  public BGLiCurve Curve => this.curve;

  public BGLiCurveMath.MathTypeEnum MathType
  {
    get => this.mathType;
    set => this.ParamChanged<BGLiCurveMath.MathTypeEnum>(ref this.mathType, value);
  }

  public int SectionParts
  {
    get => Mathf.Clamp(this.sectionParts, 1, 100);
    set => this.ParamChanged<int>(ref this.sectionParts, Mathf.Clamp(value, 1, 100));
  }

  public bool OptimizeStraightLines
  {
    get => this.optimizeStraightLines;
    set => this.ParamChanged<bool>(ref this.optimizeStraightLines, value);
  }

  public float Tolerance
  {
    get => this.tolerance;
    set => this.ParamChanged<float>(ref this.tolerance, value);
  }

  public BGLiCurveBaseMath.Fields Fields
  {
    get => this.fields;
    set => this.ParamChanged<BGLiCurveBaseMath.Fields>(ref this.fields, value);
  }

  public bool UsePositionToCalculateTangents
  {
    get => this.usePositionToCalculateTangents;
    set => this.ParamChanged<bool>(ref this.usePositionToCalculateTangents, value);
  }

  public BGLiCurveMath.UpdateModeEnum UpdateMode
  {
    get => this.updateMode;
    set => this.ParamChanged<BGLiCurveMath.UpdateModeEnum>(ref this.updateMode, value);
  }

  public Transform BehaviourTransform
  {
    get => this.behaviourTransform;
    set => this.ParamChanged<Transform>(ref this.behaviourTransform, value);
  }

  public Renderer RendererForUpdateCheck
  {
    get => this.rendererForUpdateCheck;
    set => this.ParamChanged<Renderer>(ref this.rendererForUpdateCheck, value);
  }

  public BGLiCurveBaseMath Math
  {
    get
    {
      if (this.math == null)
        this.InitMath((object) null, (EventArgs) null);
      return this.math;
    }
  }

  private bool NewMathRequired
  {
    get
    {
      if (this.math == null || this.mathType == BGLiCurveMath.MathTypeEnum.Base && this.math.GetType() != typeof (BGLiCurveBaseMath))
        return true;
      return this.mathType == BGLiCurveMath.MathTypeEnum.Adaptive && this.math.GetType() != typeof (BGLiCurveAdaptiveMath);
    }
  }

  public void Start()
  {
    this.Curve.Changed += new EventHandler<BGLiCurveChangedArgs>(this.SendEventsIfMathIsNotCreated);
  }

  public void OnDestroy()
  {
    if (this.math != null)
    {
      this.math.Changed -= new EventHandler(this.MathWasChanged);
      this.math.ChangeRequested -= new EventHandler(this.MathOnChangeRequested);
      this.math.Dispose();
    }
    this.ChangedParams -= new EventHandler(this.InitMath);
  }

  public void EnsureMathIsCreated()
  {
    BGLiCurveBaseMath math = this.Math;
  }

  public void Recalculate(bool force = false) => this.Math.Recalculate(force);

  public bool IsCalculated(BGLiCurveBaseMath.Field field)
  {
    BGLiCurveBaseMath math = this.Math;
    return math != null && math.IsCalculated(field);
  }

  public float ClampDistance(float distance)
  {
    BGLiCurveBaseMath math = this.Math;
    if ((double) distance < 0.0)
      return 0.0f;
    return (double) distance <= (double) math.GetDistance() ? distance : math.GetDistance();
  }

  public float GetDistance(int pointIndex = -1) => this.Math.GetDistance(pointIndex);

  public Vector3 CalcByDistanceRatio(BGLiCurveBaseMath.Field field, float ratio, bool useLocal = false)
  {
    return this.Math.CalcByDistanceRatio(field, ratio, useLocal);
  }

  public Vector3 CalcByDistanceRatio(float distanceRatio, out Vector3 tangent, bool useLocal = false)
  {
    return this.Math.CalcByDistanceRatio(distanceRatio, out tangent, useLocal);
  }

  public Vector3 CalcPositionByDistanceRatio(float ratio, bool useLocal = false)
  {
    return this.Math.CalcByDistanceRatio(BGLiCurveBaseMath.Field.Position, ratio, useLocal);
  }

  public Vector3 CalcTangentByDistanceRatio(float ratio, bool useLocal = false)
  {
    return this.Math.CalcByDistanceRatio(BGLiCurveBaseMath.Field.Tangent, ratio, useLocal);
  }

  public Vector3 CalcPositionAndTangentByDistanceRatio(
    float distanceRatio,
    out Vector3 tangent,
    bool useLocal = false)
  {
    return this.Math.CalcPositionAndTangentByDistanceRatio(distanceRatio, out tangent, useLocal);
  }

  public Vector3 CalcByDistance(BGLiCurveBaseMath.Field field, float distance, bool useLocal = false)
  {
    return this.Math.CalcByDistance(field, distance, useLocal);
  }

  public Vector3 CalcByDistance(float distance, out Vector3 tangent, bool useLocal = false)
  {
    return this.Math.CalcByDistance(distance, out tangent, useLocal);
  }

  public Vector3 CalcPositionByDistance(float distance, bool useLocal = false)
  {
    return this.Math.CalcByDistance(BGLiCurveBaseMath.Field.Position, distance, useLocal);
  }

  public Vector3 CalcTangentByDistance(float distance, bool useLocal = false)
  {
    return this.Math.CalcByDistance(BGLiCurveBaseMath.Field.Tangent, distance, useLocal);
  }

  public Vector3 CalcPositionAndTangentByDistance(
    float distance,
    out Vector3 tangent,
    bool useLocal = false)
  {
    return this.Math.CalcPositionAndTangentByDistance(distance, out tangent, useLocal);
  }

  public BGLiCurveBaseMath.SectionInfo this[int i] => this.Math[i];

  public Vector3 CalcPositionByClosestPoint(
    Vector3 point,
    out float distance,
    out Vector3 tangent,
    bool skipSectionsOptimization = false,
    bool skipPointsOptimization = false)
  {
    return this.Math.CalcPositionByClosestPoint(point, out distance, out tangent, skipSectionsOptimization, skipPointsOptimization);
  }

  public Vector3 CalcPositionByClosestPoint(
    Vector3 point,
    out float distance,
    bool skipSectionsOptimization = false,
    bool skipPointsOptimization = false)
  {
    return this.Math.CalcPositionByClosestPoint(point, out distance, skipSectionsOptimization, skipPointsOptimization);
  }

  public Vector3 CalcPositionByClosestPoint(
    Vector3 point,
    bool skipSectionsOptimization = false,
    bool skipPointsOptimization = false)
  {
    return this.Math.CalcPositionByClosestPoint(point, skipSectionsOptimization, skipPointsOptimization);
  }

  public int CalcSectionIndexByDistance(float distance)
  {
    return this.Math.CalcSectionIndexByDistance(distance);
  }

  public int CalcSectionIndexByDistanceRatio(float distanceRatio)
  {
    return this.Math.CalcSectionIndexByDistanceRatio(distanceRatio);
  }

  private void SendEventsIfMathIsNotCreated(object sender, BGLiCurveChangedArgs e)
  {
    if (this.math != null)
      this.Curve.Changed -= new EventHandler<BGLiCurveChangedArgs>(this.SendEventsIfMathIsNotCreated);
    else
      this.MathWasChanged(sender, (EventArgs) e);
  }

  private void InitMath(object sender, EventArgs e)
  {
    BGLiCurveBaseMath.Config config1;
    if (this.mathType != BGLiCurveMath.MathTypeEnum.Adaptive)
    {
      config1 = new BGLiCurveBaseMath.Config(this.fields)
      {
        Parts = this.sectionParts
      };
    }
    else
    {
      config1 = (BGLiCurveBaseMath.Config) new BGLiCurveAdaptiveMath.ConfigAdaptive(this.fields);
      ((BGLiCurveAdaptiveMath.ConfigAdaptive) config1).Tolerance = this.tolerance;
    }
    BGLiCurveBaseMath.Config config2 = config1;
    config2.UsePointPositionsToCalcTangents = this.usePositionToCalculateTangents;
    config2.OptimizeStraightLines = this.optimizeStraightLines;
    config2.Fields = this.fields;
    if (this.updateMode != BGLiCurveMath.UpdateModeEnum.Always && Application.isPlaying)
    {
      switch (this.updateMode)
      {
        case BGLiCurveMath.UpdateModeEnum.AabbVisible:
          this.InitAabbVisibleBefore(config2);
          break;
        case BGLiCurveMath.UpdateModeEnum.RendererVisible:
          this.InitRendererVisible(config2);
          break;
      }
    }
    if (this.NewMathRequired)
    {
      int num = this.math == null ? 1 : 0;
      if (num != 0)
      {
        this.ChangedParams += new EventHandler(this.InitMath);
      }
      else
      {
        this.math.ChangeRequested -= new EventHandler(this.MathOnChangeRequested);
        this.math.Changed -= new EventHandler(this.MathWasChanged);
        this.math.Dispose();
      }
      this.math = this.MathType != BGLiCurveMath.MathTypeEnum.Base ? (BGLiCurveBaseMath) new BGLiCurveAdaptiveMath(this.Curve, (BGLiCurveAdaptiveMath.ConfigAdaptive) config2) : new BGLiCurveBaseMath(this.Curve, config2);
      this.math.Changed += new EventHandler(this.MathWasChanged);
      if (num == 0)
        this.MathWasChanged((object) this, (EventArgs) null);
    }
    else
    {
      this.math.ChangeRequested -= new EventHandler(this.MathOnChangeRequested);
      this.math.Init(config2);
    }
    if (this.updateMode != BGLiCurveMath.UpdateModeEnum.AabbVisible)
      return;
    this.InitAabbVisibleAfter();
  }

  private void InitAabbVisibleBefore(BGLiCurveBaseMath.Config config)
  {
    if (!Application.isPlaying)
      return;
    if ((UnityEngine.Object) this.meshFilter != (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) this.meshFilter.gameObject);
    GameObject gameObject = new GameObject("AabbBox");
    gameObject.transform.parent = this.behaviourTransform;
    MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
    this.meshFilter = gameObject.AddComponent<MeshFilter>();
    this.meshFilter.mesh = new Mesh();
    this.InitVisibilityCheck(config, (Renderer) meshRenderer);
    this.MathOnChangeRequested((object) this, (EventArgs) null);
  }

  private void InitAabbVisibleAfter()
  {
    if (!Application.isPlaying)
      return;
    this.math.ChangeRequested += new EventHandler(this.MathOnChangeRequested);
  }

  private void MathOnChangeRequested(object sender, EventArgs eventArgs)
  {
    if (!Application.isPlaying || (UnityEngine.Object) this.visibilityCheck == (UnityEngine.Object) null || this.visibilityCheck.Visible)
      return;
    BGLiCurvePoint[] points = this.Curve.Points;
    Mesh sharedMesh = this.meshFilter.sharedMesh;
    switch (points.Length)
    {
      case 0:
        sharedMesh.vertices = BGLiCurveMath.EmptyVertices;
        break;
      case 1:
        this.vertices[0] = points[0].PositionWorld;
        this.vertices[1] = this.vertices[0];
        sharedMesh.vertices = this.vertices;
        break;
      default:
        Matrix4x4 curveMatrix = this.curve.CurveMatrix;
        Vector3 positionWorld = points[0].PositionWorld;
        int length = points.Length;
        int num = length - 1;
        bool closed = this.Curve.Closed;
        Vector3 vector3_1 = positionWorld;
        Vector3 vector3_2 = positionWorld;
        for (int index = 0; index < length; ++index)
        {
          BGLiCurvePoint bgLiCurvePoint = points[index];
          Vector3 positionLocal = bgLiCurvePoint.PositionLocal;
          Vector3 vector3_3 = curveMatrix.MultiplyPoint(positionLocal);
          if ((double) vector3_1.x > (double) vector3_3.x)
            vector3_1.x = vector3_3.x;
          if ((double) vector3_1.y > (double) vector3_3.y)
            vector3_1.y = vector3_3.y;
          if ((double) vector3_1.z > (double) vector3_3.z)
            vector3_1.z = vector3_3.z;
          if ((double) vector3_2.x < (double) vector3_3.x)
            vector3_2.x = vector3_3.x;
          if ((double) vector3_2.y < (double) vector3_3.y)
            vector3_2.y = vector3_3.y;
          if ((double) vector3_2.z < (double) vector3_3.z)
            vector3_2.z = vector3_3.z;
          if (bgLiCurvePoint.ControlType != BGCurvePoint.ControlTypeEnum.Absent)
          {
            if (closed || index != 0)
            {
              Vector3 vector3_4 = curveMatrix.MultiplyPoint(bgLiCurvePoint.ControlFirstLocal + positionLocal);
              if ((double) vector3_1.x > (double) vector3_4.x)
                vector3_1.x = vector3_4.x;
              if ((double) vector3_1.y > (double) vector3_4.y)
                vector3_1.y = vector3_4.y;
              if ((double) vector3_1.z > (double) vector3_4.z)
                vector3_1.z = vector3_4.z;
              if ((double) vector3_2.x < (double) vector3_4.x)
                vector3_2.x = vector3_4.x;
              if ((double) vector3_2.y < (double) vector3_4.y)
                vector3_2.y = vector3_4.y;
              if ((double) vector3_2.z < (double) vector3_4.z)
                vector3_2.z = vector3_4.z;
            }
            if (closed || index != num)
            {
              Vector3 vector3_5 = curveMatrix.MultiplyPoint(bgLiCurvePoint.ControlSecondLocal + positionLocal);
              if ((double) vector3_1.x > (double) vector3_5.x)
                vector3_1.x = vector3_5.x;
              if ((double) vector3_1.y > (double) vector3_5.y)
                vector3_1.y = vector3_5.y;
              if ((double) vector3_1.z > (double) vector3_5.z)
                vector3_1.z = vector3_5.z;
              if ((double) vector3_2.x < (double) vector3_5.x)
                vector3_2.x = vector3_5.x;
              if ((double) vector3_2.y < (double) vector3_5.y)
                vector3_2.y = vector3_5.y;
              if ((double) vector3_2.z < (double) vector3_5.z)
                vector3_2.z = vector3_5.z;
            }
          }
        }
        this.vertices[0] = vector3_1;
        this.vertices[1] = vector3_2;
        sharedMesh.vertices = this.vertices;
        break;
    }
  }

  private void InitRendererVisible(BGLiCurveBaseMath.Config config)
  {
    this.InitVisibilityCheck(config, this.RendererForUpdateCheck);
  }

  private void InitVisibilityCheck(BGLiCurveBaseMath.Config config, Renderer renderer)
  {
    if ((UnityEngine.Object) this.visibilityCheck != (UnityEngine.Object) null)
    {
      this.visibilityCheck.BecameVisible -= new EventHandler(this.BecameVisible);
      UnityEngine.Object.Destroy((UnityEngine.Object) this.visibilityCheck);
    }
    if ((UnityEngine.Object) renderer == (UnityEngine.Object) null)
      return;
    this.visibilityCheck = renderer.gameObject.AddComponent<BGLiCurveMath.VisibilityCheck>();
    this.visibilityCheck.BecameVisible += new EventHandler(this.BecameVisible);
    config.ShouldUpdate = (Func<bool>) (() => this.visibilityCheck.Visible);
  }

  private void BecameVisible(object sender, EventArgs e) => this.math.Configuration.FireUpdate();

  private void MathWasChanged(object sender, EventArgs e)
  {
    if (this.ChangedMath != null)
      this.ChangedMath((object) this, (EventArgs) null);
    if (this.mathChangedEvent.GetPersistentEventCount() <= 0)
      return;
    this.mathChangedEvent.Invoke();
  }

  public enum MathTypeEnum
  {
    Base,
    Adaptive,
  }

  public enum UpdateModeEnum
  {
    Always,
    AabbVisible,
    RendererVisible,
  }

  private sealed class VisibilityCheck : MonoBehaviour
  {
    public event EventHandler BecameVisible;

    public bool Visible { get; private set; }

    private void OnBecameVisible()
    {
      this.Visible = true;
      if (this.BecameVisible == null)
        return;
      this.BecameVisible((object) this, (EventArgs) null);
    }

    private void OnBecameInvisible() => this.Visible = false;
  }

  [Serializable]
  public class MathChangedEvent : UnityEvent
  {
  }
}
