// Decompiled with JetBrains decompiler
// Type: MyInk.Middle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using UI.ThreeDimensional;
using UnityEngine;

#nullable disable
namespace MyInk;

public class Middle(UIObject3D uiObject3D) : DirUIObject(uiObject3D)
{
  private static readonly Vector3 _offset = new Vector3(0.0f, 0.15f, 0.0f);

  public override void LoadEnd()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RenderTexture>("COMIC_SetMiddleSpriteRenderer", this._UIObject3D.renderTexture);
  }

  protected override void OnSetLookAt()
  {
    this._UIObject3D.targetCamera.transform.position = this.cameraDefaultPos + Middle._offset;
  }
}
