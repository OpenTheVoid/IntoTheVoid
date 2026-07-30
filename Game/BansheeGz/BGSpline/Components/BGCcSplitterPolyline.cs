// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Components.BGCcSplitterPolyline
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Components;

[UnityEngine.HelpURL("http://www.bansheegz.com/BGCurve/Cc/BGCcSplitterPolyline")]
[BGCc.CcDescriptor(Description = "Calculates points positions for polyline along the curve. It does not change or modify anything. Use Positions field to access points.", Name = "Splitter Polyline", Icon = "BGCcSplitterPolyline123")]
[AddComponentMenu("BansheeGz/BGCurve/Components/BGCcSplitterPolyline")]
public class BGCcSplitterPolyline : BGCcWithMath
{
  [SerializeField]
  [Tooltip("How to split the curve. TotalSections -total sections for whole curve;\r\n PartSections - each part (between 2 points) will use the same amount of splits;\r\nUseMathData -use data, precalculated by Math component. Note, you can tweak some params at Math as well.")]
  private BGCcSplitterPolyline.SplitModeEnum splitMode;
  [SerializeField]
  [Range(1f, 1000f)]
  [Tooltip("Total number of parts to split a curve to. The actual number of parts can be less than partsTotal due to optimization, but never more.")]
  private int partsTotal = 30;
  [SerializeField]
  [Range(1f, 150f)]
  [Tooltip("Every section of the curve will be split on even parts. The actual number of parts can be less than partsPerSection due to optimization, but never more.")]
  private int partsPerSection = 30;
  [SerializeField]
  [Tooltip("Split straight lines. Straight lines are optimized by default and are not split.")]
  private bool doNotOptimizeStraightLines;
  [SerializeField]
  [Tooltip("By default positions in world coordinates. Set this parameter to true to use local coordinates. Local coordinates are calculated slower.")]
  protected bool useLocal;
  protected readonly List<Vector3> positions = new List<Vector3>();
  protected readonly List<BGCcSplitterPolyline.PolylinePoint> points = new List<BGCcSplitterPolyline.PolylinePoint>();
  protected bool dataValid;
  private BGPolylineSplitter splitter;
  private BGPolylineSplitter.Config config;

  public event EventHandler ChangedPositions;

  public BGCcSplitterPolyline.SplitModeEnum SplitMode
  {
    get => this.splitMode;
    set => this.ParamChanged<BGCcSplitterPolyline.SplitModeEnum>(ref this.splitMode, value);
  }

  public int PartsTotal
  {
    get => Mathf.Clamp(this.partsTotal, 1, 1000);
    set => this.ParamChanged<int>(ref this.partsTotal, Mathf.Clamp(value, 1, 1000));
  }

  public int PartsPerSection
  {
    get => Mathf.Clamp(this.partsPerSection, 1, 150);
    set => this.ParamChanged<int>(ref this.partsPerSection, Mathf.Clamp(value, 1, 150));
  }

  public bool DoNotOptimizeStraightLines
  {
    get => this.doNotOptimizeStraightLines;
    set => this.ParamChanged<bool>(ref this.doNotOptimizeStraightLines, value);
  }

  public virtual bool UseLocal
  {
    get => this.useLocal;
    set => this.ParamChanged<bool>(ref this.useLocal, value);
  }

  public override string Warning
  {
    get
    {
      BGCcMath math = this.Math;
      string warning = "";
      if ((UnityEngine.Object) math == (UnityEngine.Object) null)
        return warning;
      switch (this.SplitMode)
      {
        case BGCcSplitterPolyline.SplitModeEnum.PartsTotal:
          int num1 = math.Math.SectionsCount - (this.DoNotOptimizeStraightLines ? 0 : BGPolylineSplitter.CountStraightLines(this.Math.Math, (bool[]) null));
          int num2 = num1 == 0 ? 0 : this.PartsTotal / num1;
          if (num2 > math.SectionParts)
          {
            warning = $"Math use less parts per section ({math.SectionParts.ToString()}). You now use {num2.ToString()} parts for curved section. You need to increase Math's 'SectionParts' field accordingly to increase polyline precision.";
            break;
          }
          break;
        case BGCcSplitterPolyline.SplitModeEnum.PartsPerSection:
          if (this.PartsPerSection > math.SectionParts)
          {
            warning = $"Math use less parts per section ({math.SectionParts.ToString()}). You need to increase Math's 'SectionParts' field accordingly to increase polyline precision.";
            break;
          }
          break;
      }
      return warning;
    }
  }

  public override string Info => $"Polyline has {this.PointsCount.ToString()} points";

  public override bool SupportHandles => true;

  public override bool SupportHandlesSettings => true;

  public int PointsCount
  {
    get
    {
      if (!this.dataValid)
        this.UpdateData();
      return this.positions != null ? this.positions.Count : 0;
    }
  }

  public List<Vector3> Positions
  {
    get
    {
      if (!this.dataValid)
        this.UpdateData();
      return this.positions;
    }
  }

  public List<BGCcSplitterPolyline.PolylinePoint> Points
  {
    get
    {
      if (!this.dataValid)
        this.UpdateData();
      return this.points;
    }
  }

  public override void Start() => this.AddListeners();

  public override void OnDestroy() => this.RemoveListeners();

  public void AddListeners()
  {
    this.Math.ChangedMath -= new EventHandler(this.UpdateRequested);
    this.Math.ChangedMath += new EventHandler(this.UpdateRequested);
    this.ChangedParams -= new EventHandler(this.UpdateRequested);
    this.ChangedParams += new EventHandler(this.UpdateRequested);
  }

  public void InvalidateData()
  {
    this.dataValid = false;
    if (this.ChangedPositions == null)
      return;
    this.ChangedPositions((object) this, (EventArgs) null);
  }

  public void RemoveListeners()
  {
    try
    {
      this.Math.ChangedMath -= new EventHandler(this.UpdateRequested);
      this.ChangedParams -= new EventHandler(this.UpdateRequested);
    }
    catch (MissingReferenceException ex)
    {
    }
  }

  private void UpdateData()
  {
    this.dataValid = true;
    Transform transform;
    try
    {
      transform = this.transform;
    }
    catch (MissingReferenceException ex)
    {
      this.RemoveListeners();
      return;
    }
    bool flag = true;
    try
    {
      flag = (UnityEngine.Object) this.Math == (UnityEngine.Object) null || this.Math.Math == null || this.Math.Math.SectionsCount == 0;
    }
    catch (MissingReferenceException ex)
    {
    }
    this.positions.Clear();
    this.points.Clear();
    if (flag)
      return;
    if (this.splitter == null)
      this.splitter = new BGPolylineSplitter();
    if (this.config == null)
      this.config = new BGPolylineSplitter.Config();
    this.config.DoNotOptimizeStraightLines = this.doNotOptimizeStraightLines;
    this.config.SplitMode = this.splitMode;
    this.config.PartsTotal = this.partsTotal;
    this.config.PartsPerSection = this.partsPerSection;
    this.config.UseLocal = this.UseLocal;
    this.config.Transform = transform;
    this.splitter.Bind(this.positions, this.Math, this.config, this.points);
  }

  protected virtual void UpdateRequested(object sender, EventArgs e) => this.InvalidateData();

  public enum SplitModeEnum
  {
    UseMathData,
    PartsTotal,
    PartsPerSection,
  }

  public struct PolylinePoint
  {
    public Vector3 Position;
    public float Distance;
    public Vector3 Tangent;

    public PolylinePoint(Vector3 position, float distance)
      : this()
    {
      this.Position = position;
      this.Distance = distance;
    }

    public PolylinePoint(Vector3 position, float distance, Vector3 tangent)
      : this(position, distance)
    {
      this.Tangent = tangent;
    }

    public override string ToString()
    {
      return $"Pos={this.Position.ToString()}; Distance={this.Distance.ToString()}";
    }
  }
}
