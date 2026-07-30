// Decompiled with JetBrains decompiler
// Type: TPSFramework.IconObjectBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TMPro;
using TPSData;
using UnityEngine.UI;

#nullable disable
namespace TPSFramework;

public abstract class IconObjectBase : CommonEntityObject
{
  protected Image icon;
  protected TextMeshProUGUI layertext;
  private bool oldActive;

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    this.icon = this.transform.Find("Image")?.GetComponent<Image>();
    this.layertext = this.transform.Find("BuffStack")?.GetComponent<TextMeshProUGUI>();
    if ((bool) (UnityEngine.Object) this.icon)
      this.icon.gameObject.CustomActive(false);
    this.oldActive = false;
  }

  protected internal override void OnPreLoad(object userData)
  {
    base.OnPreLoad(userData);
    EntityExtension.SetEntityInstanceLocked(this.Entity, true);
  }

  protected internal override void OnRecycle()
  {
    this.oldActive = false;
    if ((UnityEngine.Object) this.icon != (UnityEngine.Object) null)
      this.icon.ReleaseImgSprite();
    this.OnObjectRecycle();
  }

  public void SetSprite(int iconID)
  {
    if ((UnityEngine.Object) this.icon == (UnityEngine.Object) null)
      return;
    this.icon.SetSprite(iconID, (Action) (() =>
    {
      if (!(bool) (UnityEngine.Object) this.icon)
        return;
      this.icon.gameObject.CustomActive(true);
    }));
  }

  public void ElementTypeToSprite(ElementFlag elementFlag)
  {
    if ((UnityEngine.Object) this.icon == (UnityEngine.Object) null)
      return;
    this.icon.ElementTypeToSprite(elementFlag);
  }

  public void UpdateBuffLayer(int buffLayer, bool force = false)
  {
    bool isShow = buffLayer > 0;
    this.ShowHide(isShow, force);
    this.UpdateLayerText(isShow, buffLayer);
  }

  private void UpdateLayerText(bool isShow, int buffLayer)
  {
    if ((UnityEngine.Object) this.layertext == (UnityEngine.Object) null)
      return;
    bool bActive = isShow && buffLayer > 1;
    this.layertext.CustomActive(bActive);
    if (!bActive)
      return;
    this.layertext.text = buffLayer.ToString();
  }

  private void ShowHide(bool isShow, bool force = false)
  {
    if (this.oldActive == isShow && !force)
      return;
    this.gameObject.CustomActive(isShow);
    this.oldActive = isShow;
    if (!isShow)
      return;
    this.transform.SetAsLastSibling();
  }
}
