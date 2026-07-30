// Decompiled with JetBrains decompiler
// Type: Frame.Render.TimePeriodLightMapData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

using Utility = GameFramework.Utility;

#nullable disable
namespace Frame.Render;

public class TimePeriodLightMapData : PrefabLightmapData
{
  public int minTime;
  public int maxTime;
  public GameObject ctrlObj;
  [Range(0.0f, 1f)]
  public float rainProb;
  public GameObject rainObj;
  public Material rainSkyBox;
  private bool isRain;
  private static readonly List<TimePeriodLightMapData> s_instances = new List<TimePeriodLightMapData>();

  private void Awake()
  {
    if (TimePeriodLightMapData.s_instances.Contains(this))
      return;
    TimePeriodLightMapData.s_instances.Add(this);
  }

  public override void Init()
  {
    if (!this.isInit)
      this.isRain = GameFramework.Utility.Random.GetRandomDouble() <= (double) this.rainProb;
    base.Init();
  }

  public override bool CanBeActiveMapData()
  {
    int num = this.IsInTimePeriod(this.GetCurrentHour()) ? 1 : 0;
    if (num != 0)
      return num != 0;
    this.SetObjectsActive(false);
    return num != 0;
  }

  protected override void InitSkyBox()
  {
    this.UpdateObjectsVisibility();
    this.UpdateSkybox();
  }

  protected override void Dispose()
  {
    if (TimePeriodLightMapData.s_instances.Contains(this))
      TimePeriodLightMapData.s_instances.Remove(this);
    base.Dispose();
  }

  private bool IsCurrentTimeActive() => this.IsInTimePeriod(this.GetCurrentHour());

  private bool IsObjectSharedAndActive(GameObject obj)
  {
    if ((UnityEngine.Object) obj == (UnityEngine.Object) null)
      return false;
    foreach (TimePeriodLightMapData instance in TimePeriodLightMapData.s_instances)
    {
      if (!((UnityEngine.Object) instance == (UnityEngine.Object) this) && !((UnityEngine.Object) instance == (UnityEngine.Object) null) && ((UnityEngine.Object) instance.ctrlObj == (UnityEngine.Object) obj ? 1 : ((UnityEngine.Object) instance.rainObj == (UnityEngine.Object) obj ? 1 : 0)) != 0 && instance.IsCurrentTimeActive())
        return true;
    }
    return false;
  }

  private int GetCurrentHour() => DateTime.Now.Hour;

  private bool IsInTimePeriod(int hour)
  {
    if (this.maxTime > 24)
    {
      int num = this.maxTime % 24;
      return hour >= this.minTime || hour < num;
    }
    return hour >= this.minTime && hour < this.maxTime;
  }

  private void SetObjectsActive(bool active)
  {
    this.SmartSetObjectActive(this.ctrlObj, active);
    this.SmartSetObjectActive(this.rainObj, active);
  }

  private void SmartSetObjectActive(GameObject obj, bool active)
  {
    if ((UnityEngine.Object) obj == (UnityEngine.Object) null)
      return;
    if (active)
    {
      obj.CustomActive(true);
    }
    else
    {
      if (this.IsObjectSharedAndActive(obj))
        return;
      obj.CustomActive(false);
    }
  }

  private void UpdateObjectsVisibility()
  {
    bool flag = (UnityEngine.Object) this.rainObj != (UnityEngine.Object) null && (UnityEngine.Object) this.rainObj.gameObject != (UnityEngine.Object) null;
    if (flag)
      this.rainObj.gameObject.CustomActive(this.isRain);
    if (!(bool) (UnityEngine.Object) this.ctrlObj || !((UnityEngine.Object) this.ctrlObj.gameObject != (UnityEngine.Object) null))
      return;
    this.ctrlObj.gameObject.CustomActive(!this.isRain || !flag);
  }

  private void UpdateSkybox()
  {
    if (this.isRain && (bool) (UnityEngine.Object) this.rainSkyBox)
      Singleton<CutSceneManager>.GetInstance().SetSkyBox(this.rainSkyBox);
    else
      Singleton<CutSceneManager>.GetInstance().SetSkyBox(this.skyBox);
  }
}
