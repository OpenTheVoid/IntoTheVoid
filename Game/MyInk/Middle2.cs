// Decompiled with JetBrains decompiler
// Type: MyInk.Middle2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using UI.ThreeDimensional;
using UnityEngine;

#nullable disable
namespace MyInk;

public class Middle2(UIObject3D uiObject3D) : Middle(uiObject3D)
{
  public override void LoadEnd()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RenderTexture>("COMIC_SetMiddle2SpriteRenderer", this._UIObject3D.renderTexture);
  }
}
