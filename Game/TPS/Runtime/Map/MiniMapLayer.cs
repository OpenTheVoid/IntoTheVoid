// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.MiniMapLayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime.Map;

public class MiniMapLayer
{
  private MiniMapSht _miniMapSht;
  private CommonEntityData _mapObject;
  private RectTransform _mapRoot;
  private Image _mapIcon;

  public void Init(Transform parent, MiniMapSht miniMapSht)
  {
    this._miniMapSht = miniMapSht;
    this.LoadPrefab(parent);
  }

  public void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OnCanvasRootRecycle", new Action(this.UnInit));
    this._mapObject = (CommonEntityData) null;
    if ((bool) (UnityEngine.Object) this._mapRoot)
      this._mapRoot.localScale = Vector3.one;
    if ((bool) (UnityEngine.Object) this._mapIcon)
      this._mapIcon.ReleaseImgSprite();
    if (this._mapObject == null)
      return;
    EntityExtension.HideEntityWithLoading(this._mapObject.Id);
    this._mapObject = (CommonEntityData) null;
  }

  public void Update()
  {
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    if ((UnityEngine.Object) characterObj == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) this._mapObject?.BeObject != (UnityEngine.Object) null)
    {
      Vector3 position = characterObj.transform.position;
      this._mapObject.BeObject.transform.localPosition = new Vector3(-position.x, -position.z, 0.0f) * (185f / 32f);
    }
    if (!(bool) (UnityEngine.Object) this._mapRoot)
      return;
    this._mapRoot.gameObject.CustomActive(this.IsIn());
  }

  private void LoadPrefab(Transform parent)
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent("OnCanvasRootRecycle", new Action(this.UnInit));
    this._mapObject = EntityExtension.ShowCommonEntity(61266111, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.SetParent(parent);
      entity.transform.localPosition = Vector3.zero;
      entity.transform.localScale = Vector3.one;
      this.Find(entity.transform);
    }));
  }

  private void Find(Transform mapItem)
  {
    this._mapRoot = mapItem.Find("Root").gameObject.GetComponent<RectTransform>();
    this._mapIcon = this._mapRoot.Find("mapIcon").gameObject.GetComponent<Image>();
    this._mapRoot.anchoredPosition = this._miniMapSht.MapOffset;
    this._mapRoot.localScale = Vector3.one * ((double) this._miniMapSht.MapScale > 0.0 ? this._miniMapSht.MapScale : 1f);
    this._mapIcon.enabled = true;
    if (this._miniMapSht.MiniMapRes == 0)
      return;
    this._mapIcon.SetSprite(this._miniMapSht.MiniMapRes);
  }

  public bool IsIn()
  {
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    return !((UnityEngine.Object) characterObj == (UnityEngine.Object) null) && (double) characterObj.transform.position.y >= (double) this._miniMapSht.MapLevel.x && (double) characterObj.transform.position.y < (double) this._miniMapSht.MapLevel.y;
  }

  public Vector2 GetRange() => this._miniMapSht.MapLevel;
}
