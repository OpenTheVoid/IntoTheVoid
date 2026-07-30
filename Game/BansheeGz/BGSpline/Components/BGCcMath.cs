// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Components.BGCcMath
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace BansheeGz.BGSpline.Components;

[UnityEngine.HelpURL("http://www.bansheegz.com/BGCurve/Cc/BGCcMath")]
[DisallowMultipleComponent]
[BGCc.CcDescriptor(Description = "Math solver for the curve (position, tangent, total distance, position by closest point). With this component you can use math functions.", Name = "Math", Icon = "BGCcMath123")]
[AddComponentMenu("BansheeGz/BGCurve/Components/BGCcMath")]
public class BGCcMath : BGCc, BGCurveMathI
{
  private const int PartsMax = 100;
  private static readonly Vector3[] EmptyVertices = new Vector3[0];
  [SerializeField]
  [Tooltip("Which fields you want to use.")]
  private BGCurveBaseMath.Fields fields = BGCurveBaseMath.Fields.Position;
  [SerializeField]
  [Tooltip("Math type to use.\r\nBase - uses uniformely split sections;\r\n Adaptive - uses non-uniformely split sections, based on the curvature. Expiremental.")]
  private BGCcMath.MathTypeEnum mathType;
  [SerializeField]
  [Tooltip("The number of equal parts for each section, used by Base math.")]
  [Range(1f, 100f)]
  private int sectionParts = 30;
  [SerializeField]
  [Tooltip("Use only 2 points for straight lines. Tangents may be calculated slightly different. Used by Base math.")]
  private bool optimizeStraightLines;
  [SerializeField]
  [Tooltip("Tolerance, used by Adaptive Math. The bigger the tolerance- the lesser splits. Note: The final tolerance used by Math is based on this value but different.")]
  [Range(0.1f, 0.999975f)]
  private float tolerance = 0.2f;
  [SerializeField]
  [Tooltip("Points position will be used for tangent calculation. This can gain some performance")]
  private bool usePositionToCalculateTangents;
  [SerializeField]
  [Tooltip("Updating math takes some resources. You can fine-tune in which cases math is updated.\r\n1) Always- always update\r\n2) AabbVisible- update only if AABB (Axis Aligned Bounding Box) around points and controls is visible\r\n3) RendererVisible- update only if some renderer is visible")]
  private BGCcMath.UpdateModeEnum updateMode;
  [SerializeField]
  [Tooltip("Renderer to check for updating math. Math will be updated only if renderer is visible")]
  private Renderer rendererForUpdateCheck;
  [SerializeField]
  [Tooltip("Event is fired, then math is recalculated")]
  private BGCcMath.MathChangedEvent mathChangedEvent = new BGCcMath.MathChangedEvent();
  private BGCurveBaseMath math;
  private BGCcMath.VisibilityCheck visibilityCheck;
  private MeshFilter meshFilter;
  private readonly Vector3[] vertices = new Vector3[2];

  public event EventHandler ChangedMath;

  public BGCcMath.MathTypeEnum MathType
  {
    get => this.mathType;
    set => this.ParamChanged<BGCcMath.MathTypeEnum>(ref this.mathType, value);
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

  public BGCurveBaseMath.Fields Fields
  {
    get => this.fields;
    set => this.ParamChanged<BGCurveBaseMath.Fields>(ref this.fields, value);
  }

  public bool UsePositionToCalculateTangents
  {
    get => this.usePositionToCalculateTangents;
    set => this.ParamChanged<bool>(ref this.usePositionToCalculateTangents, value);
  }

  public BGCcMath.UpdateModeEnum UpdateMode
  {
    get => this.updateMode;
    set => this.ParamChanged<BGCcMath.UpdateModeEnum>(ref this.updateMode, value);
  }

  public Renderer RendererForUpdateCheck
  {
    get => this.rendererForUpdateCheck;
    set => this.ParamChanged<Renderer>(ref this.rendererForUpdateCheck, value);
  }

  public override string Error
  {
    get
    {
      return this.updateMode != BGCcMath.UpdateModeEnum.RendererVisible || !((UnityEngine.Object) this.RendererForUpdateCheck == (UnityEngine.Object) null) ? (string) null : $"Update mode is set to {this.updateMode.ToString()}, however the RendererForUpdateCheck is null";
    }
  }

  public override string Warning
  {
    get
    {
      return this.Curve.SnapType == BGCurve.SnapTypeEnum.Curve && this.Fields == BGCurveBaseMath.Fields.PositionAndTangent && !this.UsePositionToCalculateTangents ? "Your curve's snap mode is Curve, and you are calculating tangents. However you use formula for tangents, instead of points positions.This may result in wrong tangents. Set UsePositionToCalculateTangents to true." : (string) null;
    }
  }

  public override string Info
  {
    get
    {
      return this.Math != null ? $"Math uses {this.Math.PointsCount.ToString()} points" : (string) null;
    }
  }

  public override bool SupportHandles => true;

  public override bool SupportHandlesSettings => true;

  public BGCurveBaseMath Math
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
      if (this.math == null || this.mathType == BGCcMath.MathTypeEnum.Base && this.math.GetType() != typeof (BGCurveBaseMath))
        return true;
      return this.mathType == BGCcMath.MathTypeEnum.Adaptive && this.math.GetType() != typeof (BGCurveAdaptiveMath);
    }
  }

  public override void Start()
  {
    this.Curve.Changed += new EventHandler<BGCurveChangedArgs>(this.SendEventsIfMathIsNotCreated);
  }

  public override void OnDestroy()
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
    BGCurveBaseMath math = this.Math;
  }

  public void Recalculate(bool force = false) => this.Math.Recalculate(force);

  public bool IsCalculated(BGCurveBaseMath.Field field)
  {
    BGCurveBaseMath math = this.Math;
    return math != null && math.IsCalculated(field);
  }

  public float ClampDistance(float distance)
  {
    BGCurveBaseMath math = this.Math;
    if ((double) distance < 0.0)
      return 0.0f;
    return (double) distance <= (double) math.GetDistance(-1) ? distance : math.GetDistance(-1);
  }

  public float GetDistance(int pointIndex = -1) => this.Math.GetDistance(pointIndex);

  public Vector3 CalcByDistanceRatio(BGCurveBaseMath.Field field, float ratio, bool useLocal = false)
  {
    return this.Math.CalcByDistanceRatio(field, ratio, useLocal);
  }

  public Vector3 CalcByDistanceRatio(float distanceRatio, out Vector3 tangent, bool useLocal = false)
  {
    return this.Math.CalcByDistanceRatio(distanceRatio, out tangent, useLocal);
  }

  public Vector3 CalcPositionByDistanceRatio(float ratio, bool useLocal = false)
  {
    return this.Math.CalcByDistanceRatio(BGCurveBaseMath.Field.Position, ratio, useLocal);
  }

  public Vector3 CalcTangentByDistanceRatio(float ratio, bool useLocal = false)
  {
    return this.Math.CalcByDistanceRatio(BGCurveBaseMath.Field.Tangent, ratio, useLocal);
  }

  public Vector3 CalcPositionAndTangentByDistanceRatio(
    float distanceRatio,
    out Vector3 tangent,
    bool useLocal = false)
  {
    return this.Math.CalcPositionAndTangentByDistanceRatio(distanceRatio, out tangent, useLocal);
  }

  public Vector3 CalcByDistance(BGCurveBaseMath.Field field, float distance, bool useLocal = false)
  {
    return this.Math.CalcByDistance(field, distance, useLocal);
  }

  public Vector3 CalcByDistance(float distance, out Vector3 tangent, bool useLocal = false)
  {
    return this.Math.CalcByDistance(distance, out tangent, useLocal);
  }

  public Vector3 CalcPositionByDistance(float distance, bool useLocal = false)
  {
    return this.Math.CalcByDistance(BGCurveBaseMath.Field.Position, distance, useLocal);
  }

  public Vector3 CalcTangentByDistance(float distance, bool useLocal = false)
  {
    return this.Math.CalcByDistance(BGCurveBaseMath.Field.Tangent, distance, useLocal);
  }

  public Vector3 CalcPositionAndTangentByDistance(
    float distance,
    out Vector3 tangent,
    bool useLocal = false)
  {
    return this.Math.CalcPositionAndTangentByDistance(distance, out tangent, useLocal);
  }

  public BGCurveBaseMath.SectionInfo this[int i] => this.Math[i];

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

  private void SendEventsIfMathIsNotCreated(object sender, BGCurveChangedArgs e)
  {
    if (this.math != null)
      this.Curve.Changed -= new EventHandler<BGCurveChangedArgs>(this.SendEventsIfMathIsNotCreated);
    else
      this.MathWasChanged(sender, (EventArgs) e);
  }

  private void InitMath(object sender, EventArgs e)
  {
    BGCurveBaseMath.Config config1;
    if (this.mathType != BGCcMath.MathTypeEnum.Adaptive)
    {
      config1 = new BGCurveBaseMath.Config(this.fields)
      {
        Parts = this.sectionParts
      };
    }
    else
    {
      config1 = (BGCurveBaseMath.Config) new BGCurveAdaptiveMath.ConfigAdaptive(this.fields);
      ((BGCurveAdaptiveMath.ConfigAdaptive) config1).Tolerance = this.tolerance;
    }
    BGCurveBaseMath.Config config2 = config1;
    config2.UsePointPositionsToCalcTangents = this.usePositionToCalculateTangents;
    config2.OptimizeStraightLines = this.optimizeStraightLines;
    config2.Fields = this.fields;
    if (this.updateMode != BGCcMath.UpdateModeEnum.Always && Application.isPlaying)
    {
      switch (this.updateMode)
      {
        case BGCcMath.UpdateModeEnum.AabbVisible:
          this.InitAabbVisibleBefore(config2);
          break;
        case BGCcMath.UpdateModeEnum.RendererVisible:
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
      this.math = this.MathType != BGCcMath.MathTypeEnum.Base ? (BGCurveBaseMath) new BGCurveAdaptiveMath(this.Curve, (BGCurveAdaptiveMath.ConfigAdaptive) config2) : new BGCurveBaseMath(this.Curve, config2);
      this.math.Changed += new EventHandler(this.MathWasChanged);
      if (num == 0)
        this.MathWasChanged((object) this, (EventArgs) null);
    }
    else
    {
      this.math.ChangeRequested -= new EventHandler(this.MathOnChangeRequested);
      this.math.Init(config2);
    }
    if (this.updateMode != BGCcMath.UpdateModeEnum.AabbVisible)
      return;
    this.InitAabbVisibleAfter();
  }

  private void InitAabbVisibleBefore(BGCurveBaseMath.Config config)
  {
    if (!Application.isPlaying)
      return;
    if ((UnityEngine.Object) this.meshFilter != (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) this.meshFilter.gameObject);
    GameObject gameObject = new GameObject("AabbBox");
    gameObject.transform.parent = this.transform;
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
    BGCurvePointI[] points = this.Curve.Points;
    Mesh sharedMesh = this.meshFilter.sharedMesh;
    switch (points.Length)
    {
      case 0:
        sharedMesh.vertices = BGCcMath.EmptyVertices;
        break;
      case 1:
        this.vertices[0] = points[0].PositionWorld;
        this.vertices[1] = this.vertices[0];
        sharedMesh.vertices = this.vertices;
        break;
      default:
        Matrix4x4 localToWorldMatrix = this.transform.localToWorldMatrix;
        Vector3 positionWorld = points[0].PositionWorld;
        int length = points.Length;
        int num = length - 1;
        bool closed = this.Curve.Closed;
        Vector3 vector3_1 = positionWorld;
        Vector3 vector3_2 = positionWorld;
        for (int index = 0; index < length; ++index)
        {
          BGCurvePointI bgCurvePointI = points[index];
          Vector3 positionLocal = bgCurvePointI.PositionLocal;
          Vector3 vector3_3 = localToWorldMatrix.MultiplyPoint(positionLocal);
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
          if (bgCurvePointI.ControlType != BGCurvePoint.ControlTypeEnum.Absent)
          {
            if (closed || index != 0)
            {
              Vector3 vector3_4 = localToWorldMatrix.MultiplyPoint(bgCurvePointI.ControlFirstLocal + positionLocal);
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
              Vector3 vector3_5 = localToWorldMatrix.MultiplyPoint(bgCurvePointI.ControlSecondLocal + positionLocal);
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

  private void InitRendererVisible(BGCurveBaseMath.Config config)
  {
    this.InitVisibilityCheck(config, this.RendererForUpdateCheck);
  }

  private void InitVisibilityCheck(BGCurveBaseMath.Config config, Renderer renderer)
  {
    if ((UnityEngine.Object) this.visibilityCheck != (UnityEngine.Object) null)
    {
      this.visibilityCheck.BecameVisible -= new EventHandler(this.BecameVisible);
      UnityEngine.Object.Destroy((UnityEngine.Object) this.visibilityCheck);
    }
    if ((UnityEngine.Object) renderer == (UnityEngine.Object) null)
      return;
    this.visibilityCheck = renderer.gameObject.AddComponent<BGCcMath.VisibilityCheck>();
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
