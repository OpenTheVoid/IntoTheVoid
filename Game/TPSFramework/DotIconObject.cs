// Decompiled with JetBrains decompiler
// Type: TPSFramework.DotIconObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class DotIconObject : IconObjectBase
{
  public ElementFlag ElementFlag { get; private set; }

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    this.ElementFlag = ElementFlag.Null;
  }

  protected override void OnShowAfter(object userData)
  {
    base.OnShowAfter(userData);
    if (!(userData is DotIconData dotIconData))
      return;
    this.UpdateBuffLayer(dotIconData.curLayer, true);
  }

  public void SetElementFlag(ElementFlag elementFlag)
  {
    if ((Object) this.icon == (Object) null)
      return;
    this.ElementFlag = elementFlag;
    this.icon.ElementTypeToSprite(elementFlag);
  }
}
