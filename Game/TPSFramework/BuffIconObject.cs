// Decompiled with JetBrains decompiler
// Type: TPSFramework.BuffIconObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPSFramework;

public class BuffIconObject : IconObjectBase
{
  private int currentIconID = -1;

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    this.currentIconID = -1;
  }

  protected override void OnShowAfter(object userData)
  {
    base.OnShowAfter(userData);
    if (!(userData is BuffIconData buffIconData))
      return;
    this.UpdateBuffLayer(buffIconData.curLayer, true);
  }

  public void SetIcon(int iconID)
  {
    if ((UnityEngine.Object) this.icon == (UnityEngine.Object) null)
      return;
    this.currentIconID = iconID;
    this.icon.gameObject.CustomActive(false);
    this.icon.SetSprite(iconID, (Action) (() =>
    {
      if (!(bool) (UnityEngine.Object) this.icon)
        return;
      this.icon.gameObject.CustomActive(true);
    }));
  }
}
