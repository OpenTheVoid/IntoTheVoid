// Decompiled with JetBrains decompiler
// Type: UIMapRoot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
public class UIMapRoot : MonoBehaviour
{
  public List<MapCityItem> MapCityItems;
  private Transform _cityGroup;

  private void Start()
  {
    Exploder.Singleton<UIMapManager>.Instance.MapCamera = this.transform.Find("MapCamera").GetComponent<Camera>();
    this.MapCityItems = new List<MapCityItem>();
    this._cityGroup = this.transform.Find("MapBG/CityGroup");
    if ((UnityEngine.Object) this._cityGroup != (UnityEngine.Object) null)
    {
      for (int index = 0; index < this._cityGroup.childCount; ++index)
      {
        MapCityItem component = this._cityGroup.GetChild(index)?.GetComponent<MapCityItem>();
        this.MapCityItems.Insert(index, component);
      }
    }
    this.InitMapData();
  }

  public void InitMapData()
  {
    List<CitySht> list = TPS.RunTime.Singleton<ExcelDataLoader>.GetInstance().GetList<CitySht>();
    for (int index = 0; index < list.Count; ++index)
    {
      CitySht citySht = list[index];
      if (index <= this.MapCityItems.Count)
        this.MapCityItems[index].InitCityData(citySht);
    }
    Exploder.Singleton<UIMapManager>.Instance.MapCityItems = this.MapCityItems;
    Action mapLoadFinishCb = Exploder.Singleton<UIMapManager>.Instance.MapLoadFinishCB;
    if (mapLoadFinishCb != null)
      mapLoadFinishCb();
    Exploder.Singleton<UIMapManager>.Instance.MapLoadFinishCB = (Action) null;
  }
}
