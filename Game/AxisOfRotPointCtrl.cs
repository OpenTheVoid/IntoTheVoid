// Decompiled with JetBrains decompiler
// Type: AxisOfRotPointCtrl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class AxisOfRotPointCtrl
{
  private Dictionary<TPSData.PointType, IAxisOfRotPoint> allPointData;
  private Dictionary<TPSData.PointType, CoroutineHandle> handleDict;
  private IAxisOfRotUnitPoint iUnitPoint;

  public AxisOfRotPointCtrl(IAxisOfRotUnitPoint pointUnit)
  {
    if (pointUnit == null)
      LogManager.LogError("PointUnit cant == Null");
    this.iUnitPoint = pointUnit;
    this.allPointData = new Dictionary<TPSData.PointType, IAxisOfRotPoint>();
    this.handleDict = new Dictionary<TPSData.PointType, CoroutineHandle>();
  }

  public Vector3 GetPointPos(TPSData.PointType pointType, ref int index, ref GameObject follow)
  {
    if (this.iUnitPoint == null)
    {
      LogManager.LogError("point 对应实体不存在 !!!!!");
      return Vector3.zero;
    }
    follow = this.GetAxisOfRotPointObj(pointType);
    IAxisOfRotPoint axisOfRotPoint;
    if (!this.allPointData.TryGetValue(pointType, out axisOfRotPoint))
    {
      float axisOfRotRider = this.iUnitPoint.GetAxisOfRotRider(pointType);
      axisOfRotPoint = (IAxisOfRotPoint) this.NewPointData(pointType, axisOfRotRider);
      this.allPointData[pointType] = axisOfRotPoint;
    }
    Vector3 pointPos = axisOfRotPoint.GetPointPos(out index);
    return follow.transform.TransformPoint(pointPos);
  }

  public void RegistrPointObj(TPSData.PointType pointType, int index, GameObject obj)
  {
    IAxisOfRotPoint axisOfRotPoint;
    if (!(bool) (UnityEngine.Object) obj || !this.allPointData.TryGetValue(pointType, out axisOfRotPoint))
      return;
    axisOfRotPoint.RegistrPointObj(index, obj);
  }

  public void RemovePointObj(TPSData.PointType pointType, int index, GameObject obj)
  {
    IAxisOfRotPoint axisOfRotPoint;
    if (!(bool) (UnityEngine.Object) obj || !this.allPointData.TryGetValue(pointType, out axisOfRotPoint))
      return;
    axisOfRotPoint.RemovePointObj(index, obj);
  }

  public void Dispose()
  {
    if (this.handleDict != null && this.handleDict.Count > 0)
    {
      foreach (KeyValuePair<TPSData.PointType, CoroutineHandle> keyValuePair in this.handleDict)
        Timing.KillCoroutines(keyValuePair.Value);
    }
    this.handleDict?.Clear();
  }

  private AxisOfRotPointData NewPointData(TPSData.PointType pointType, float rider)
  {
    return new AxisOfRotPointData(pointType, rider);
  }

  private GameObject GetAxisOfRotPointObj(TPSData.PointType pointType)
  {
    GameObject pointObj = this.iUnitPoint.GetPointObj(pointType);
    if (!(bool) (UnityEngine.Object) pointObj)
    {
      BeObject beObject = this.iUnitPoint.BeObject;
      string n = pointType == TPSData.PointType.buffPoint ? "BuffPoint" : "EntityPoint";
      pointObj = beObject.transform.Find(n)?.gameObject;
      if (!(bool) (UnityEngine.Object) pointObj)
      {
        GameObject gameObject1 = this.iUnitPoint.GetPointObj(TPSData.PointType.fixedChest);
        if (!(bool) (UnityEngine.Object) gameObject1)
          gameObject1 = this.iUnitPoint.BeObject.gameObject;
        GameObject gameObject2 = new GameObject();
        gameObject2.name = n;
        pointObj = gameObject2;
        pointObj.transform.SetParent(beObject.transform);
        pointObj.transform.position = gameObject1.transform.position;
        pointObj.transform.rotation = gameObject1.transform.rotation;
      }
      this.iUnitPoint.SetPointObj(pointType, pointObj);
    }
    this.RotPointBySpeed(pointType, pointObj);
    return pointObj;
  }

  private void RotPointBySpeed(TPSData.PointType pointType, GameObject pointObj)
  {
    float rotSpeed = this.iUnitPoint.GetAxisOfRotSpeed(pointType);
    if ((double) rotSpeed == 0.0)
      return;
    this.handleDict = this.handleDict ?? new Dictionary<TPSData.PointType, CoroutineHandle>();
    CoroutineHandle handle;
    if (this.handleDict.TryGetValue(pointType, out handle) && handle.IsValid)
      return;
    Quaternion rotation = Quaternion.identity;
    handle = Timing.CallContinuously((float) int.MaxValue, new Action(PointRotUpdate));
    this.handleDict[pointType] = handle;
    float timerSpeed;

    void PointRotUpdate()
    {
      if (!(bool) (UnityEngine.Object) pointObj)
      {
        Timing.KillCoroutines(handle);
      }
      else
      {
        timerSpeed = rotSpeed * Time.deltaTime;
        rotation.eulerAngles = new Vector3(0.0f, timerSpeed, 0.0f);
        pointObj.transform.rotation *= rotation;
      }
    }
  }
}
