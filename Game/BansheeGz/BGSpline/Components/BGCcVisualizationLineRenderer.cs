// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Components.BGCcVisualizationLineRenderer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Components;

[UnityEngine.HelpURL("http://www.bansheegz.com/BGCurve/Cc/BGCcVisualizationLineRenderer")]
[RequireComponent(typeof (LineRenderer))]
[DisallowMultipleComponent]
[BGCc.CcDescriptor(Description = "Visualize curve with standard LineRenderer Unity component.", Name = "Cc Line Renderer", Icon = "BGCcVisualizationLineRenderer123")]
[AddComponentMenu("BansheeGz/BGCurve/Components/BGCcLineRenderer")]
public class BGCcVisualizationLineRenderer : BGCcSplitterPolyline
{
  [SerializeField]
  [Tooltip("Update LineRenderer at Start method.")]
  private bool updateAtStart;
  private LineRenderer lineRenderer;

  public event EventHandler ChangedVisualization;

  public bool UpdateAtStart
  {
    get => this.updateAtStart;
    set => this.updateAtStart = value;
  }

  public override string Error
  {
    get
    {
      return this.ChoseMessage(base.Error, (Func<string>) (() => !((UnityEngine.Object) this.LineRenderer == (UnityEngine.Object) null) ? (string) null : "LineRenderer is null"));
    }
  }

  public override string Warning
  {
    get
    {
      string warning = base.Warning;
      LineRenderer lineRenderer = this.LineRenderer;
      if ((UnityEngine.Object) lineRenderer == (UnityEngine.Object) null)
        return warning;
      if (!lineRenderer.useWorldSpace)
        warning += "\r\nLineRenderer uses local space (LineRenderer.useWorldSpace=false)! This is not optimal, especially if you plan to update a curve at runtime. Try to set LineRenderer.useWorldSpace to true";
      return warning.Length != 0 ? warning : (string) null;
    }
  }

  public override string Info
  {
    get
    {
      return !((UnityEngine.Object) this.lineRenderer != (UnityEngine.Object) null) ? "LineRenderer is null" : $"LineRenderer uses {this.PointsCount.ToString()} points";
    }
  }

  public override bool SupportHandles => false;

  public LineRenderer LineRenderer
  {
    get
    {
      if ((UnityEngine.Object) this.lineRenderer == (UnityEngine.Object) null)
        this.lineRenderer = this.GetComponent<LineRenderer>();
      return this.lineRenderer;
    }
  }

  public override void Start()
  {
    base.Start();
    if (this.updateAtStart)
      this.UpdateUI();
    else
      this.Math.EnsureMathIsCreated();
  }

  public override void AddedInEditor() => this.UpdateUI();

  public void UpdateUI()
  {
    try
    {
      if ((UnityEngine.Object) this.Math == (UnityEngine.Object) null)
        return;
    }
    catch (MissingReferenceException ex)
    {
      return;
    }
    BGCurveBaseMath math = this.Math.Math;
    if (math == null)
      return;
    LineRenderer lineRenderer;
    try
    {
      lineRenderer = this.LineRenderer;
    }
    catch (MissingReferenceException ex)
    {
      return;
    }
    if ((UnityEngine.Object) lineRenderer == (UnityEngine.Object) null || (UnityEngine.Object) this.Curve == (UnityEngine.Object) null)
      return;
    if (math.SectionsCount == 0)
    {
      lineRenderer.positionCount = 0;
      if (this.positions != null && this.positions.Count > 0 && this.ChangedVisualization != null)
        this.ChangedVisualization((object) this, (EventArgs) null);
      this.positions.Clear();
    }
    else
    {
      this.useLocal = !lineRenderer.useWorldSpace;
      List<Vector3> positions = this.Positions;
      int count = positions.Count;
      if (count > 0)
      {
        lineRenderer.positionCount = count;
        for (int index = 0; index < count; ++index)
          lineRenderer.SetPosition(index, positions[index]);
      }
      else
        lineRenderer.positionCount = 0;
      if (this.ChangedVisualization == null)
        return;
      this.ChangedVisualization((object) this, (EventArgs) null);
    }
  }

  protected override void UpdateRequested(object sender, EventArgs e)
  {
    base.UpdateRequested(sender, e);
    this.UpdateUI();
  }
}
