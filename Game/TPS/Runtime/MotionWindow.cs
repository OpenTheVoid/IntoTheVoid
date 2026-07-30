// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.MotionWindow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class MotionWindow
{
  [SerializeField]
  private int id;
  [SerializeField]
  private int startFrame;
  [SerializeField]
  private int totalFrame;
  public bool UseAstarPath;
  public Vector3 mWindowMovement = Vector3.zero;
  public Quaternion mWindowRotation = Quaternion.identity;
  public AnimationCurve YScaleCurve;
  public KeyFrameBGCurvePoint[] BgCurvePoints;
  public Vector3[] FramePosition;
  public CurveType CurveType;
  [SerializeField]
  public RayCastCheck CheckCond;
  public bool Preview;
  public DynamicVector3 DynamicPos = DynamicVector3.Default();
  private RootMotionAnchorMono _RootMotionAnchorMono;

  public MotionWindow()
  {
    this.BgCurvePoints = new KeyFrameBGCurvePoint[2]
    {
      new KeyFrameBGCurvePoint(this.StartFrame, Vector3.zero),
      new KeyFrameBGCurvePoint(this.EndFrame, this.mWindowMovement)
    };
  }

  public MotionWindow(int startFrame, int totalFrame)
  {
    this.startFrame = startFrame;
    this.totalFrame = totalFrame;
  }

  public int StartFrame => this.startFrame;

  public int TotalFrame => this.totalFrame;

  public int EndFrame => this.startFrame + this.totalFrame;

  private Dictionary<int, Vector3> posArray { get; set; }

  public Dictionary<int, Vector3> PosArray => this.posArray;

  private void UpdateScene()
  {
    if ((UnityEngine.Object) this._RootMotionAnchorMono == (UnityEngine.Object) null)
      this._RootMotionAnchorMono = UnityEngine.Object.FindObjectOfType<RootMotionAnchorMono>();
    this.UpdateRootMotion(this._RootMotionAnchorMono.UpdatePath());
  }

  public void UpdateRootMotion(BGCurve bgCurve)
  {
    if (this.BgCurvePoints == null || this.BgCurvePoints.Length == 0)
      return;
    bgCurve.Clear();
    foreach (KeyFrameBGCurvePoint bgCurvePoint in this.BgCurvePoints)
    {
      BGCurvePoint point = new BGCurvePoint(bgCurve, bgCurvePoint.Point.Position);
      bgCurve.AddPoint(point);
    }
  }

  private void PreviewFunc()
  {
    if ((UnityEngine.Object) this._RootMotionAnchorMono == (UnityEngine.Object) null)
      this._RootMotionAnchorMono = UnityEngine.Object.FindObjectOfType<RootMotionAnchorMono>();
    if (this.Preview)
      this._RootMotionAnchorMono.Preview();
    else
      this._RootMotionAnchorMono.UpdateRootMotion();
  }

  private void SaveFrameData()
  {
    if ((UnityEngine.Object) this._RootMotionAnchorMono == (UnityEngine.Object) null)
      this._RootMotionAnchorMono = UnityEngine.Object.FindObjectOfType<RootMotionAnchorMono>();
    if (this.BgCurvePoints == null || this.BgCurvePoints.Length == 0)
      Debug.Log((object) "保存帧数据失败 bgCurvePoints 失效");
    else
      this.FramePosition = this._RootMotionAnchorMono.CalPreFramePos(this.CurveType, this);
  }

  public Vector3 GetPosition(int excelID, int uid)
  {
    return !this.DynamicPos.IsStatic() ? this.DynamicPos.GetValue(excelID, uid) : this.mWindowMovement;
  }

  public void ClearPos() => this.posArray?.Clear();

  public void CalPos()
  {
    if (this.posArray == null)
      this.posArray = new Dictionary<int, Vector3>();
    this.posArray[this.startFrame] = Vector3.zero;
    Vector3 vector3 = this.FramePosition[0];
    for (int key = this.StartFrame + 1; key < this.EndFrame; ++key)
    {
      this.posArray[key] = vector3;
      vector3 += this.FramePosition[key - this.StartFrame];
    }
    this.posArray[this.EndFrame] = vector3;
  }

  public void Save(int startFrame, int totalFrame)
  {
    this.startFrame = startFrame;
    this.totalFrame = totalFrame;
  }

  public void SaveStartFrame(int startFrame) => this.startFrame = startFrame;

  public void SaveEndFrame(int totalFrame) => this.totalFrame = totalFrame;
}
