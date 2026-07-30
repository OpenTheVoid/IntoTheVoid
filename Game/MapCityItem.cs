// Decompiled with JetBrains decompiler
// Type: MapCityItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using TPSData;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
public class MapCityItem : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
  private TextMeshPro cityName;

  private void Awake() => this.cityName = this.transform.Find("Name")?.GetComponent<TextMeshPro>();

  public void OnPointerClick(PointerEventData eventData)
  {
    GlobalEvent.DispatchEvent("BeginSelectMapCity", (object) this.transform.GetSiblingIndex());
    LuaWindowConfig.GetWindowNameByID(LuaWindowConfig.MapWindow, out string _);
  }

  public void InitCityData(CitySht citySht)
  {
    if (citySht == null)
      return;
    this.cityName.text = citySht.ShowName;
  }
}
