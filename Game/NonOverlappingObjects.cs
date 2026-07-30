// Decompiled with JetBrains decompiler
// Type: NonOverlappingObjects
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class NonOverlappingObjects
{
  public Dictionary<UIArrowGuid, Action> objects;
  public float repulsionForce = 10f;
  public float minDistance = 10f;
  public int iterations = 5;
  private CoroutineHandle _handle;

  public NonOverlappingObjects() => this.objects = new Dictionary<UIArrowGuid, Action>();

  public NonOverlappingObjects(float repulsionForce, float minDistance, int iterations)
    : this()
  {
    this.repulsionForce = repulsionForce;
    this.minDistance = minDistance;
    this.iterations = iterations;
  }

  private void Start()
  {
    this._handle = Timing.CallPeriodically(float.MaxValue, 0.02f, new Action(this.Tick), MEC.Segment.LateUpdate);
  }

  public void Stop() => Timing.KillCoroutines(this._handle);

  public void RegisterObj(UIArrowGuid obj, Action setpos)
  {
    this.objects[obj] = setpos;
    this.FilterNullObj();
    if (this.objects.Count != 1)
      return;
    this.Start();
  }

  private void FilterNullObj()
  {
    if (this.objects.Count == 0)
      return;
    List<UIArrowGuid> list = IPool<UIArrowGuid>.Get(this.objects.Count);
    foreach (UIArrowGuid key in this.objects.Keys)
    {
      if (!key.IsObjValid())
        list.Add(key);
    }
    if (list.Count > 0)
    {
      foreach (UIArrowGuid key in list)
        this.objects.Remove(key);
    }
    IPool<UIArrowGuid>.Release(list);
  }

  public void UnRegisterObj(UIArrowGuid obj)
  {
    this.objects.Remove(obj);
    this.FilterNullObj();
    if (this.objects.Count != 0)
      return;
    this.Stop();
  }

  private void Tick()
  {
    this.FilterNullObj();
    if (this.objects.Count == 0)
    {
      this.Stop();
    }
    else
    {
      this.CallPosSetters();
      this.SeparateObjects();
    }
  }

  private void CallPosSetters()
  {
    foreach (KeyValuePair<UIArrowGuid, Action> keyValuePair in this.objects)
    {
      UIArrowGuid uiArrowGuid;
      Action action;
      keyValuePair.Deconstruct(out uiArrowGuid, out action);
      action();
    }
  }

  private void SeparateObjects()
  {
    List<UIArrowGuid> list = IPool<UIArrowGuid>.Get(this.objects.Count);
    foreach (KeyValuePair<UIArrowGuid, Action> keyValuePair in this.objects)
    {
      if ((UnityEngine.Object) keyValuePair.Key.transform != (UnityEngine.Object) null)
        list.Add(keyValuePair.Key);
    }
    int count = list.Count;
    int num = Mathf.Min(this.iterations, Mathf.Max(1, 6 - count / 2));
    for (int index1 = 0; index1 < num; ++index1)
    {
      for (int index2 = 0; index2 < count; ++index2)
      {
        UIArrowGuid uiArrowGuid1 = list[index2];
        Vector3 zero = Vector3.zero;
        for (int index3 = 0; index3 < count; ++index3)
        {
          if (index2 != index3)
          {
            UIArrowGuid uiArrowGuid2 = list[index3];
            if (!((UnityEngine.Object) uiArrowGuid1.transform == (UnityEngine.Object) null) && !((UnityEngine.Object) uiArrowGuid2.transform == (UnityEngine.Object) null))
            {
              Vector3 vector3 = uiArrowGuid1.transform.localPosition - uiArrowGuid2.transform.localPosition;
              if (vector3 == Vector3.zero)
              {
                zero += new Vector3(0.1f, 0.1f, 0.1f);
              }
              else
              {
                float magnitude = vector3.magnitude;
                if ((double) magnitude < (double) this.minDistance)
                  zero += vector3.normalized * ((this.minDistance - magnitude) * this.repulsionForce);
              }
            }
          }
        }
        if (zero != Vector3.zero)
          uiArrowGuid1.transform.localPosition += zero;
      }
    }
    IPool<UIArrowGuid>.Release(list);
  }
}
