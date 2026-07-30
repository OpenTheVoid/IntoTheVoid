// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchButtonCDSprite
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace ControlFreak2;

public class TouchButtonCDSprite : TouchButtonCDSpriteBase
{
  protected override void SetInCd(bool inCd)
  {
    base.SetInCd(inCd);
    if (!(bool) (Object) this._cdImage)
      return;
    this._cdImage.gameObject.SetActive(inCd);
  }

  public override void SetDisable()
  {
    base.SetDisable();
    if (!(bool) (Object) this._cdImage)
      return;
    this._cdImage.gameObject.SetActive(false);
  }
}
