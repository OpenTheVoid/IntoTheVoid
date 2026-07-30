// Decompiled with JetBrains decompiler
// Type: RootMotionAnchorMono
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Components;
using BansheeGz.BGSpline.Curve;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class RootMotionAnchorMono : SerializedMonoBehaviour
{
  public Dictionary<int, DynamicFrameMotionData> dynamicFrameMotionData = new Dictionary<int, DynamicFrameMotionData>();
  public Dictionary<int, FrameMotionData> perFrameMotionData;
  public List<FrameMotionDataEditor> keyFrames = new List<FrameMotionDataEditor>();
  public List<MotionWindow> rootMotionWindow = new List<MotionWindow>();
  private BGCcCursor _BGCcCursor;
  private BGCcMath _BGCcMath;
  private BGCurve _BGCurve;
  private GameObject actor;
  private int lastFrame = -1;
  private Vector3[] PosArray;

  public BGCurve UpdatePath()
  {
    this.UpdateRootMotion();
    return this._BGCurve;
  }

  public void UpdateRootMotion()
  {
    this._BGCurve = ((Component) this).gameObject.SafeAddComponent<BGCurve>();
    this._BGCcCursor = ((Component) this).gameObject.SafeAddComponent<BGCcCursor>();
    this._BGCcMath = ((Component) this).gameObject.SafeAddComponent<BGCcMath>();
  }

  public void Preview()
  {
    this._BGCurve = ((Component) this).gameObject.SafeAddComponent<BGCurve>();
    this._BGCcCursor = ((Component) this).gameObject.SafeAddComponent<BGCcCursor>();
    this._BGCcMath = ((Component) this).gameObject.SafeAddComponent<BGCcMath>();
    foreach (MotionWindow motionWindow in this.rootMotionWindow)
    {
      BGCurvePoint[] points = new BGCurvePoint[motionWindow.TotalFrame + 1];
      for (int index = 0; index <= motionWindow.TotalFrame; ++index)
      {
        Vector3 position = this._BGCcMath.CalcByDistanceRatio(BGCurveBaseMath.Field.Position, (float) index / (float) motionWindow.TotalFrame, false);
        points[index] = new BGCurvePoint(this._BGCurve, position);
      }
      this._BGCurve.Clear();
      this._BGCurve.AddPoints(points);
    }
  }

  public Vector3[] CalPreFramePos(CurveType curveType, MotionWindow rootMotion)
  {
    Vector3[] vector3Array = new Vector3[rootMotion.TotalFrame];
    if (curveType == CurveType.Distance)
    {
      this.UpdateRootMotion();
      for (int index = 0; index < rootMotion.TotalFrame; ++index)
      {
        Vector3 vector3 = this._BGCcMath.CalcByDistanceRatio(BGCurveBaseMath.Field.Position, (float) (index + 1) / (float) rootMotion.TotalFrame, false);
        vector3Array[index] = vector3;
      }
    }
    else
    {
      for (int index = 0; index < rootMotion.TotalFrame; ++index)
        vector3Array[index] = Vector3.zero;
      KeyFrameBGCurvePoint frameBgCurvePoint = rootMotion.BgCurvePoints[0];
      for (int index1 = 0; index1 < rootMotion.BgCurvePoints.Length; ++index1)
      {
        KeyFrameBGCurvePoint bgCurvePoint = rootMotion.BgCurvePoints[index1];
        if (bgCurvePoint.Frame - rootMotion.StartFrame == index1)
        {
          Vector3 position = bgCurvePoint.Point.Position;
          vector3Array[index1] = position;
        }
        else
        {
          int frame1 = frameBgCurvePoint.Frame;
          int frame2 = bgCurvePoint.Frame;
          for (int index2 = frame1 - rootMotion.StartFrame; index2 < frame2 - rootMotion.StartFrame; ++index2)
          {
            Vector3 vector3 = (bgCurvePoint.Point.Position - frameBgCurvePoint.Point.Position) / (float) (frame2 - frame1);
            vector3Array[index2] = vector3;
          }
          frameBgCurvePoint = bgCurvePoint;
        }
      }
    }
    return vector3Array;
  }

  public void UpdatePosition(int frame)
  {
    if ((Object) this.actor == (Object) null)
    {
      this.actor = GameObject.Find(((Component) this).gameObject.name.Replace("_Anchor", ""));
      for (int index = 0; index < this.rootMotionWindow.Count; ++index)
        this.rootMotionWindow[index].ClearPos();
    }
    if ((Object) this._BGCurve == (Object) null)
      this.UpdateRootMotion();
    for (int index = 0; index < this.rootMotionWindow.Count; ++index)
    {
      MotionWindow vm = this.rootMotionWindow[index];
      if (frame >= vm.StartFrame && frame <= vm.EndFrame)
      {
        if (frame == vm.StartFrame)
          this.CalPosArray(vm);
        if (vm.PosArray == null)
          this.CalPosArray(vm);
        if (vm.PosArray != null)
        {
          if (frame == this.lastFrame)
            break;
          this.lastFrame = frame;
          Vector3 vector3;
          this.actor.gameObject.transform.position = !vm.PosArray.TryGetValue(frame, out vector3) ? Vector3.zero : vector3;
        }
      }
    }
  }

  private void CalPosArray(MotionWindow vm)
  {
    vm.ClearPos();
    vm.UpdateRootMotion(this._BGCurve);
    vm.CalPos();
  }

  public void SampleFrameMotionPosAndRot()
  {
    this.perFrameMotionData = new Dictionary<int, FrameMotionData>();
    int num1 = 0;
    Vector3 position = ((Component) this).transform.position;
    Quaternion rotation = ((Component) this).transform.rotation;
    foreach (FrameMotionDataEditor keyFrame in this.keyFrames)
    {
      int num2 = keyFrame.frame - num1;
      Vector3 pos = (keyFrame.position - position) / (float) num2;
      Quaternion rot = Quaternion.Euler((keyFrame.rotation.eulerAngles - rotation.eulerAngles) / (float) num2);
      for (int key = num1; key < num1 + num2; ++key)
        this.perFrameMotionData[key] = new FrameMotionData(pos, rot);
      num1 = keyFrame.frame;
      position = keyFrame.position;
      rotation = keyFrame.rotation;
    }
    if (this.rootMotionWindow == null)
      return;
    foreach (MotionWindow motionWindow in this.rootMotionWindow)
    {
      if (motionWindow.FramePosition != null)
      {
        if (motionWindow.DynamicPos.IsStatic())
        {
          Quaternion rot = Quaternion.Euler(motionWindow.mWindowRotation.eulerAngles / (float) motionWindow.TotalFrame);
          if (motionWindow.CurveType == CurveType.Distance)
          {
            Vector3 vector3_1 = motionWindow.FramePosition[0];
            for (int startFrame = motionWindow.StartFrame; startFrame < motionWindow.EndFrame; ++startFrame)
            {
              Vector3 vector3_2 = motionWindow.FramePosition[startFrame - motionWindow.StartFrame];
              this.perFrameMotionData[startFrame] = new FrameMotionData(vector3_2 - vector3_1, rot);
              vector3_1 = vector3_2;
            }
          }
          else
          {
            for (int startFrame = motionWindow.StartFrame; startFrame < motionWindow.EndFrame; ++startFrame)
            {
              Vector3 pos = motionWindow.FramePosition[startFrame - motionWindow.StartFrame];
              this.perFrameMotionData[startFrame] = new FrameMotionData(pos, rot);
            }
          }
        }
        else
          this.dynamicFrameMotionData[motionWindow.StartFrame] = new DynamicFrameMotionData(motionWindow.StartFrame, motionWindow.EndFrame - motionWindow.StartFrame, motionWindow.DynamicPos, motionWindow.FramePosition, motionWindow.CurveType, motionWindow.YScaleCurve);
      }
    }
  }
}
