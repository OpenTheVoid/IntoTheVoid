// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.TrackingIconObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSFramework;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime.Map;

public class TrackingIconObject : IconObject
{
  private int _resID;
  private Image image;

  public override void Clear()
  {
    base.Clear();
    if (!(bool) (UnityEngine.Object) this.image)
      return;
    this.image.ReleaseImgSprite();
  }

  protected override void CreateIcon(
    int resID,
    Transform parent,
    TPSFramework.CreateBeObjectSuccessCallback callBack)
  {
    callBack += new TPSFramework.CreateBeObjectSuccessCallback(this.ChangeIcon);
    base.CreateIcon(resID, parent, callBack);
  }

  private void ChangeIcon(CommonEntityObject beObject)
  {
    this.image = beObject.GetComponent<Image>();
    if (!(bool) (UnityEngine.Object) this.image)
      return;
    try
    {
      this.image.SetSpriteNeedThrow(this._resID);
    }
    catch (Exception ex)
    {
      LogManager.LogError($"[TrackingIconObject] {beObject.Id} ChangeIcon Error:{ex}");
    }
  }

  public override void ChangeIcon(int resID)
  {
    this._resID = resID;
    if (!(bool) (UnityEngine.Object) this.image)
      return;
    try
    {
      this.image.SetSpriteNeedThrow(resID);
    }
    catch (Exception ex)
    {
      if (this.iconData == null)
        return;
      LogManager.LogError($"[TrackingIconObject] {this.iconData.Id} ChangeIcon Error:{ex}");
    }
  }
}
